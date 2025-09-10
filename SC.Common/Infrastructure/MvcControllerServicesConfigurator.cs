using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;

namespace SC.Common.Infrastructure
{
    public class MvcControllerServicesConfigurator : IServicesConfigurator
    {
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddMvcControllers("SC.Feature*");
            serviceCollection.AddMvcControllers("CRA.Web.Controllers");
            serviceCollection.AddClassesWithServiceAttribute("SC.Feature*");
            
        }
    }
}