
using BPCalculator;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace BPCalculator.UnitTests
{
    [TestClass]
    public class StartupTests
    {
        private static async Task<IHost> CreateHostAsync(string environment)
        {
            return await new HostBuilder()
                .ConfigureWebHost(webHost =>
                {
                    webHost.UseTestServer();
                    webHost.UseEnvironment(environment);
                    webHost.UseStartup<Startup>();
                })
                .StartAsync();
        }

        [TestMethod]
        public async Task SecurityHeaders_AreAddedToResponse()
        {
            using var host = await CreateHostAsync("Development");
            using var client = host.GetTestClient();

            var response = await client.GetAsync("/");

            Assert.IsTrue(response.Headers.Contains("Content-Security-Policy"));
            Assert.AreEqual(
                "DENY",
                response.Headers.GetValues("X-Frame-Options").First());

            var csp = response.Headers.GetValues("Content-Security-Policy").First();

            Assert.Contains("default-src 'self'", csp);
            Assert.Contains("frame-ancestors 'none'", csp);
        }

        [TestMethod]
        public async Task ProductionEnvironment_EnablesHsts()
        {
            using var host = await CreateHostAsync("Production");
            using var client = host.GetTestClient();

            var response = await client.GetAsync("https://example.com/");

            Assert.IsTrue(
                response.Headers.Contains("Strict-Transport-Security"));
        }

        [TestMethod]
        public async Task AntiforgeryCookie_UsesSecureAndStrictSettings()
        {
            using var host = await CreateHostAsync("Development");

            var options = host.Services
                .GetRequiredService<IOptions<AntiforgeryOptions>>()
                .Value;

            Assert.AreEqual(
                CookieSecurePolicy.SameAsRequest,
                options.Cookie.SecurePolicy);

            Assert.AreEqual(
                SameSiteMode.Strict,
                options.Cookie.SameSite);
        }
    }
}
