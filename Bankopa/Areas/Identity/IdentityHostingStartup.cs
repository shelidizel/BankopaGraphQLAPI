using Bankopa.Areas.Identity;

[assembly: HostingStartup(typeof(IdentityHostingStartup))]
namespace Bankopa.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) =>
            {
            });
        }
    }
}