using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Dope_App.Startup))]
namespace Dope_App
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
