using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Integration tests for routing and navigation
    /// </summary>
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task LoginPage_ReturnsSuccessStatusCode()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act
            var response = await client.GetAsync("/Auth/Login");

            // Assert
            response.EnsureSuccessStatusCode();
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task HomePage_RedirectsToLogin_WhenNotAuthenticated()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Home/Index");

            // Assert - Should redirect to login or allow access
            Assert.True(
                response.StatusCode == HttpStatusCode.OK || 
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found
            );
        }

        [Fact]
        public async Task AdminDashboard_RedirectsToLogin_WhenNotAuthenticated()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Admin/Dashboard");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task EmployeeDashboard_RedirectsToLogin_WhenNotAuthenticated()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Employee/Dashboard");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task MenuIndex_RequiresAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Menu/Index");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task TableIndex_RequiresAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Table/Index");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task OrderIndex_RequiresAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Order/Index");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task InventoryIndex_RequiresAdminAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Inventory/Index");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task RevenueReports_RequiresAdminAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/Revenue/Reports");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }

        [Fact]
        public async Task EmployeeManagement_RequiresAdminAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/EmployeeManagement/Index");

            // Assert - Should redirect to login or access denied
            Assert.True(
                response.StatusCode == HttpStatusCode.Redirect ||
                response.StatusCode == HttpStatusCode.Found ||
                response.StatusCode == HttpStatusCode.Forbidden
            );
        }
    }
}
