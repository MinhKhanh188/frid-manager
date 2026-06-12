using System;
using System.IO;
using System.Text;
using Abp.AspNetCore;
using Abp.AspNetCore.Configuration;
using Abp.AspNetCore.SignalR;
using Abp.AspNetZeroCore.Web;
using Abp.Configuration.Startup;
using Abp.Dependency;
using Abp.Hangfire;
using Abp.Hangfire.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Runtime.Caching.Redis;
using Abp.Zero.Configuration;
using Castle.MicroKernel.Registration;
using MEFOBASE.Authentication.TwoFactor;
using MEFOBASE.ConfigModel;
using MEFOBASE.Configuration;
using MEFOBASE.EntityFrameworkCore;
using MEFOBASE.RabbitMQ;
using MEFOBASE.Startup;
using MEFOBASE.Web.Authentication.JwtBearer;
using MEFOBASE.Web.Common;
using MEFOBASE.Web.Configuration;
using MEFOBASE.Web.RabbitMQ;
using MEFOBASE.Web.RabbitMQ.Dto;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RabbitMQ.Client;

namespace MEFOBASE.Web
{
	[DependsOn(
		typeof(MEFOBASEApplicationModule),
		typeof(MEFOBASEEntityFrameworkCoreModule),
		typeof(AbpAspNetZeroCoreWebModule),
		typeof(AbpAspNetCoreSignalRModule),
		typeof(MEFOBASEGraphQLModule),
		typeof(AbpRedisCacheModule), //AbpRedisCacheModule dependency (and Abp.RedisCache nuget package) can be removed if not using Redis cache
		typeof(AbpHangfireAspNetCoreModule) //AbpHangfireModule dependency (and Abp.Hangfire.AspNetCore nuget package) can be removed if not using Hangfire
	)]
	public class MEFOBASEWebCoreModule : AbpModule
	{
		private readonly IWebHostEnvironment _env;
		private readonly IConfigurationRoot _appConfiguration;

		public MEFOBASEWebCoreModule(IWebHostEnvironment env)
		{
			_env = env;
			_appConfiguration = env.GetAppConfiguration();
		}

		public override void PreInitialize()
		{
			//Set default connection string
			Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
				MEFOBASEConsts.ConnectionStringName
			);

			//Use database for language management
			Configuration.Modules.Zero().LanguageManagement.EnableDbLocalization();

			Configuration.Modules.AbpAspNetCore()
				.CreateControllersForAppServices(
					typeof(MEFOBASEApplicationModule).GetAssembly()
				);

			Configuration.Caching.Configure(TwoFactorCodeCacheItem.CacheName,
				cache => { cache.DefaultSlidingExpireTime = TwoFactorCodeCacheItem.DefaultSlidingExpireTime; });

			if (_appConfiguration["Authentication:JwtBearer:IsEnabled"] != null &&
				bool.Parse(_appConfiguration["Authentication:JwtBearer:IsEnabled"]))
			{
				ConfigureTokenAuth();
			}

			Configuration.ReplaceService<IAppConfigurationAccessor, AppConfigurationAccessor>();

			Configuration.ReplaceService<IAppConfigurationWriter, AppConfigurationWriter>();

			if (WebConsts.HangfireDashboardEnabled)
			{
				Configuration.BackgroundJobs.UseHangfire();
			}
			var ConfigOfSmartParking = _appConfiguration.GetSection("ConfigOfSmartParking").Get<ConfigOfSmartParking>();
			IocManager.IocContainer.Register(Component.For<ConfigOfSmartParking>().Instance(ConfigOfSmartParking));
			//Uncomment this line to use Redis cache instead of in-memory cache.
			//See app.config for Redis configuration and connection string
			//Configuration.Caching.UseRedis(options =>
			//{
			//    options.ConnectionString = _appConfiguration["Abp:RedisCache:ConnectionString"];
			//    options.DatabaseId = _appConfiguration.GetValue<int>("Abp:RedisCache:DatabaseId");
			//});

			/// RabbitMQ
			IocManager.Register<ConnectionFactory>(DependencyLifeStyle.Singleton);
			var connectionFactory = IocManager.Resolve<ConnectionFactory>();
			var rabbitMQConfig = _appConfiguration.GetSection("RabbitMQ").Get<RabbitMQConfig>();
			IocManager.IocContainer.Register(Component.For<RabbitMQConfig>().Instance(rabbitMQConfig));

			var rabbitQueue = _appConfiguration.GetSection("RabbitMQQueue").Get<RabbitQueue>();
			IocManager.IocContainer.Register(Component.For<RabbitQueue>().Instance(rabbitQueue));

			try
			{
				connectionFactory = new ConnectionFactory
				{
					HostName = rabbitMQConfig.Host,
					Port = rabbitMQConfig.Port,
					UserName = rabbitMQConfig.UserName,
					Password = rabbitMQConfig.Password,
					//DispatchConsumersAsync= true,
				};
				var connection = connectionFactory.CreateConnection();
				IocManager.IocContainer.Register(Component.For<IConnection>().Instance(connection));
				var connectionIC = IocManager.Resolve<IConnection>();
				connectionIC = connection;
				IocManager.Register<IRabbitConsumer, RabbitConsumer>();
				IocManager.Register<IRabbitProducer, RabbitProducer>();
				Logger.Info("RabbitMQ connected successfully.");
			}
			catch (Exception ex)
			{
				Logger.Warn($"RabbitMQ unavailable — skipping consumer/producer registration. Reason: {ex.Message}");
			}
		}

		private void ConfigureTokenAuth()
		{
			IocManager.Register<TokenAuthConfiguration>();
			var tokenAuthConfig = IocManager.Resolve<TokenAuthConfiguration>();

			tokenAuthConfig.SecurityKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(_appConfiguration["Authentication:JwtBearer:SecurityKey"])
			);

			tokenAuthConfig.Issuer = _appConfiguration["Authentication:JwtBearer:Issuer"];
			tokenAuthConfig.Audience = _appConfiguration["Authentication:JwtBearer:Audience"];
			tokenAuthConfig.SigningCredentials =
				new SigningCredentials(tokenAuthConfig.SecurityKey, SecurityAlgorithms.HmacSha256);
			tokenAuthConfig.AccessTokenExpiration = AppConsts.AccessTokenExpiration;
			tokenAuthConfig.RefreshTokenExpiration = AppConsts.RefreshTokenExpiration;
		}

		public override void Initialize()
		{
			IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEWebCoreModule).GetAssembly());
		}

		public override void PostInitialize()
		{
			SetAppFolders();
			try
			{
				var backgroundsJob = IocManager.Resolve<IRabbitConsumer>();
				//backgroundsJob.ReadMessagesAsync().Wait();
			}
			catch (Exception ex)
			{
				Logger.Warn($"RabbitMQ consumer unavailable — skipping. Reason: {ex.Message}");
			}

			IocManager.Resolve<ApplicationPartManager>()
				.AddApplicationPartsIfNotAddedBefore(typeof(MEFOBASEWebCoreModule).Assembly);
		}

		private void SetAppFolders()
		{
			var appFolders = IocManager.Resolve<AppFolders>();

			appFolders.SampleProfileImagesFolder = Path.Combine(_env.WebRootPath,
				$"Common{Path.DirectorySeparatorChar}Images{Path.DirectorySeparatorChar}SampleProfilePics");
			appFolders.WebLogsFolder = Path.Combine(_env.ContentRootPath, $"App_Data{Path.DirectorySeparatorChar}Logs");
		}
	}
}