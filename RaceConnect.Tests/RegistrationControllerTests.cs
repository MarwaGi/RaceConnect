using System.Security.Claims;
using System.Threading.Tasks;
using metiers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using RaceConnect.Controllers;
using RaceConnect.Repositories;

namespace RaceConnect.Tests
{
    [TestClass]
    public class RegistrationControllerTests
    {
        private const string Owner = "participant-b";

        private static RegistrationController ControllerFor(string userId, string role)
        {
            var registrations = new Mock<IRegistrationRepository>();
            registrations.Setup(r => r.GetRegistrationById(1)).ReturnsAsync(new Registration
            {
                Id = 1,
                UserId = Owner,
                Event = new Event { Title = "Course" }
            });

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId),
                new Claim(ClaimTypes.Role, role)
            }, "test");

            return new RegistrationController(registrations.Object, new Mock<IEventRepository>().Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
                }
            };
        }

        [TestMethod]
        public async Task GetRegistration_AutreParticipant_Interdit()
        {
            var result = await ControllerFor("participant-a", "Participant").GetRegistration(1);

            Assert.IsInstanceOfType(result, typeof(ForbidResult));
        }

        [TestMethod]
        public async Task GetRegistration_Proprietaire_Autorise()
        {
            var result = await ControllerFor(Owner, "Participant").GetRegistration(1);

            Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        }

        [TestMethod]
        public async Task GetRegistration_Admin_Autorise()
        {
            var result = await ControllerFor("admin", "Admin").GetRegistration(1);

            Assert.IsInstanceOfType(result, typeof(OkObjectResult));
        }
    }
}
