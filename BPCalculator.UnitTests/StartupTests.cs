
using BPCalculator;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Antiforgery;

namespace BPCalculator.UnitTests
{
    [TestClass]
    public class StartupTests
    {
        [TestMethod]
        public async Task SecurityHeaders_AreAddedToResponse()
        {
            using var server = new TestServer(
                new WebHostBuilder()
                    .UseEnvironment("Development")
                    .UseStartup<Startup>());

            using var client = server.CreateClient();

            var response = await client.GetAsync("/");

            Assert.IsTrue(response.Headers.Contains("Content-Security-Policy"));
            Assert.AreEqual("DENY",
                response.Headers.GetValues("X-Frame-Options").First());

            var csp = response.Headers.GetValues("Content-Security-Policy").First();

            StringAssert.Contains(csp, "default-src 'self'");
            StringAssert.Contains(csp, "frame-ancestors 'none'");
        }

        [TestMethod]
        public async Task ProductionEnvironment_EnablesHsts()
        {
            using var server = new TestServer(
                new WebHostBuilder()
                    .UseEnvironment("Production")
                    .UseStartup<Startup>());

            using var client = server.CreateClient();

            var response = await client.GetAsync("https://example.com/");

            Assert.IsTrue(
                response.Headers.Contains("Strict-Transport-Security"));
        }

        [TestMethod]
        public void AntiforgeryCookie_UsesSecureAndStrictSettings()
        {
            using var server = new TestServer(
                new WebHostBuilder()
                    .UseEnvironment("Development")
                    .UseStartup<Startup>());

            var options = server.Services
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
