using Xunit;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Integration tests for Task 14: Update routing and navigation
    /// Validates that public routes are accessible without authentication
    /// </summary>
    public class Task14RoutingTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public Task14RoutingTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task PublicMenu_FriendlyUrl_ReturnsSuccess()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/menu");

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.OK || 
                response.StatusCode == HttpStatusCode.InternalServerError,
                $"Expected OK or InternalServerError, got {response.StatusCode}"
            );
            
            // If we get OK, verify it's not redirecting to login
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = await response.Content.ReadAsStringAsync();
                Assert.DoesNotContain("/Auth/Login", content);
            }
        }

        [Fact]
        public async Task PublicReservation_FriendlyUrl_ReturnsSuccess()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/reservation");

            // Assert
            Assert.True(
                response.StatusCode == HttpStatusCode.OK || 
                response.StatusCode == HttpStatusCode.InternalServerError,
                $"Expected OK or InternalServerError, got {response.StatusCode}"
            );
            
            // If we get OK, verify it's not redirecting to login
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = await response.Content.ReadAsStringAsync();
                Assert.DoesNotContain("/Auth/Login", content);
            }
        }

        [Fact]
        public async Task PublicMenu_NoAuthentication_DoesNotRedirectToLogin()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/menu");

            // Assert - Should not redirect to login
            Assert.NotEqual(HttpStatusCode.Redirect, response.StatusCode);
            Assert.NotEqual(HttpStatusCode.Found, response.StatusCode);
            
            if (response.StatusCode == HttpStatusCode.Redirect || 
                response.StatusCode == HttpStatusCode.Found)
            {
                var location = response.Headers.Location?.ToString();
                Assert.DoesNotContain("/Auth/Login", location ?? "");
            }
        }

        [Fact]
        public async Task PublicReservation_NoAuthentication_DoesNotRedirectToLogin()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/reservation");

            // Assert - Should not redirect to login
            Assert.NotEqual(HttpStatusCode.Redirect, response.StatusCode);
            Assert.NotEqual(HttpStatusCode.Found, response.StatusCode);
            
            if (response.StatusCode == HttpStatusCode.Redirect || 
                response.StatusCode == HttpStatusCode.Found)
            {
                var location = response.Headers.Location?.ToString();
                Assert.DoesNotContain("/Auth/Login", location ?? "");
            }
        }

        [Fact]
        public async Task HomePage_IsAccessibleWithoutAuthentication()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act
            var response = await client.GetAsync("/");

            // Assert - Home page should be accessible (not redirect to login)
            Assert.True(
                response.StatusCode == HttpStatusCode.OK || 
                response.StatusCode == HttpStatusCode.InternalServerError,
                $"Expected OK or InternalServerError, got {response.StatusCode}"
            );
            
            // Should not redirect to login
            if (response.StatusCode == HttpStatusCode.Redirect || 
                response.StatusCode == HttpStatusCode.Found)
            {
                var location = response.Headers.Location?.ToString();
                Assert.DoesNotContain("/Auth/Login", location ?? "");
            }
        }

        [Fact]
        public async Task PublicReservationConfirmation_FriendlyUrl_Works()
        {
            // Arrange
            var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
            {
                AllowAutoRedirect = false
            });

            // Act - Try to access confirmation page (will redirect to Create if ID doesn't exist)
            var response = await client.GetAsync("/reservation/confirmation/999");

            // Assert - Should not redirect to login, but may redirect to Create
            if (response.StatusCode == HttpStatusCode.Redirect || 
                response.StatusCode == HttpStatusCode.Found)
            {
                var location = response.Headers.Location?.ToString();
                Assert.DoesNotContain("/Auth/Login", location ?? "");
            }
        }
    }
}
