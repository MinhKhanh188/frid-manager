using System;
using Abp.Dependency;
using Abp.EntityFrameworkCore.Configuration;
using Abp.IdentityServer4vNext;
using Abp.Modules;
using Abp.Reflection.Extensions;
using Abp.Zero.EntityFrameworkCore;
using MEFOBASE.Configuration;
using MEFOBASE.Migrations.Seed;

namespace MEFOBASE.EntityFrameworkCore
{
	[DependsOn(
		typeof(AbpZeroCoreEntityFrameworkCoreModule),
		typeof(MEFOBASECoreModule),
		typeof(AbpZeroCoreIdentityServervNextEntityFrameworkCoreModule)
		)]
	public class MEFOBASEEntityFrameworkCoreModule : AbpModule
	{
		/* Used it tests to skip DbContext registration, in order to use in-memory database of EF Core */
		public bool SkipDbContextRegistration { get; set; }

		public bool SkipDbSeed { get; set; }

		public override void PreInitialize()
		{
			if (!SkipDbContextRegistration)
			{
				Configuration.Modules.AbpEfCore().AddDbContext<MEFOBASEDbContext>(options =>
				{
					AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
					if (options.ExistingConnection != null)
					{
						MEFOBASEDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
					}
					else
					{
						MEFOBASEDbContextConfigurer.Configure(options.DbContextOptions, options.ConnectionString);
					}
				});

				// Secondary context: CSDL_RFID database (rfid_owner schema)
				// Connection string key: "Data" in appsettings.json ConnectionStrings block
				Configuration.Modules.AbpEfCore().AddDbContext<RfidDbContext>(options =>
				{
					AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
					if (options.ExistingConnection != null)
					{
						RfidDbContextConfigurer.Configure(options.DbContextOptions, options.ExistingConnection);
					}
					else
					{
						// IocManager.Resolve<IAppConfigurationAccessor>() is the ABP-idiomatic way
						// to read IConfiguration inside a module — mirrors the PostInitialize pattern.
						var configAccessor = IocManager.Resolve<IAppConfigurationAccessor>();
						var dataConnectionString = configAccessor.Configuration["ConnectionStrings:Data"];
						RfidDbContextConfigurer.Configure(options.DbContextOptions, dataConnectionString);
					}
				});


			}

			// Set this setting to true for enabling entity history.
			Configuration.EntityHistory.IsEnabled = false;

			// Uncomment below line to write change logs for the entities below:
			// Configuration.EntityHistory.Selectors.Add("MEFOBASEEntities", EntityHistoryHelper.TrackedTypes);
			// Configuration.CustomConfigProviders.Add(new EntityHistoryConfigProvider(Configuration));
		}

		public override void Initialize()
		{
			IocManager.RegisterAssemblyByConvention(typeof(MEFOBASEEntityFrameworkCoreModule).GetAssembly());

			// Explicitly register the secondary DbContext class type for standard resolution
			IocManager.IocContainer.Register(
				Castle.MicroKernel.Registration.Component.For<MEFOBASE.EntityFrameworkCore.RfidDbContext>()
					.LifestyleTransient()
			);

			// Register custom open-generic repositories for the secondary RfidDbContext context
			IocManager.IocContainer.Register(
				Castle.MicroKernel.Registration.Component.For(typeof(MEFOBASE.Infrastructure.Repositories.IRfidRepositoryBase<,>))
					.ImplementedBy(typeof(MEFOBASE.EntityFrameworkCore.Repositories.RfidRepositoryBase<,>))
					.LifestyleTransient()
			);

			IocManager.IocContainer.Register(
				Castle.MicroKernel.Registration.Component.For(typeof(MEFOBASE.Infrastructure.Repositories.IRfidRepositoryBase<>))
					.ImplementedBy(typeof(MEFOBASE.EntityFrameworkCore.Repositories.RfidRepositoryBase<>))
					.LifestyleTransient()
			);
		}

		public override void PostInitialize()
		{
			var configurationAccessor = IocManager.Resolve<IAppConfigurationAccessor>();

			using (var scope = IocManager.CreateScope())
			{
				if (!SkipDbSeed && scope.Resolve<DatabaseCheckHelper>().Exist(configurationAccessor.Configuration["ConnectionStrings:Default"]))
				{
					SeedHelper.SeedHostDb(IocManager);
				}
			}
		}
	}
}
