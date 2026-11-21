using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FluentBootstrapCore.Test.Rendering
{
    /// <summary>
    /// Web application factory shared by the rendering tests.
    /// Sets an https port so HttpsRedirectionMiddleware does not log "Failed to determine the https port for redirect".
    /// </summary>
    internal sealed class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("https_port", "443");
            base.ConfigureWebHost(builder);
        }
    }
}
