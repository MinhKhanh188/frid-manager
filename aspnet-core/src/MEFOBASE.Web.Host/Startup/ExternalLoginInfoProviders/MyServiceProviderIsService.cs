using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

public class MyServiceProviderIsService : IServiceProviderIsService
{
    private readonly IServiceCollection _services;

    public MyServiceProviderIsService(IServiceCollection services)
    {
        _services = services;
    }

    public bool IsService(Type serviceType)
    {
        // Trả về true nếu serviceType đã được đăng ký trong IServiceCollection
        return _services.Any(d => d.ServiceType == serviceType);
    }
}