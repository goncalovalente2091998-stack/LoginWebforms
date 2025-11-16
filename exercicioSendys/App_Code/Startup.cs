using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(exercicioSendys.Startup))]
namespace exercicioSendys
{
    public partial class Startup {
        public void Configuration(IAppBuilder app) {
            ConfigureAuth(app);
        }
    }
}
