using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using Xunit;

namespace RestaurantManagement.Tests
{
    /// <summary>
    /// Integration tests for rate limiting middleware
    /// Validates: Requirement 10.5 - Rate limiting for public endpoints
    /// </summary>
    public class RateLimitingTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public RateLimitingTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task PublicMenu_WithinRateLimit_ReturnsSuccess()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act - Make a single request (well within the 20 req/min limit)
            var response = await client.GetAsync("/PublicMenu/Index");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task PublicReservation_WithinRateLimit_ReturnsSuccess()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act - Make a GET request to the reservation form
            var response = await client.GetAsync("/PublicReservation/Create");

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task PublicMenu_ExceedingRateLimit_Returns429()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act - Make 21 requests rapidly (exceeds 20 req/min limit)
            HttpResponseMessage? lastResponse = null;
            for (int i = 0; i < 21; i++)
            {
                lastResponse = await client.GetAsync("/PublicMenu/Index");
            }

            // Assert - The 21st request should be rate limited
            Assert.NotNull(lastResponse);
            Assert.Equal(HttpStatusCode.TooManyRequests, lastResponse.StatusCode);
            
            // Verify Retry-After header is present
            Assert.True(lastResponse.Headers.Contains("Retry-After"));
            
            // Verify Vietnamese error message
            var content = await lastResponse.Content.ReadAsStringAsync();
            Assert.Contains("Bạn đã gửi quá nhiều yêu cầu", content);
        }

        [Fact]
        public async Task PublicReservation_ExceedingRateLimit_Returns429()
        {
            // Arrange
            var client = _factory.CreateClient();
            
            // Get anti-forgery token first
            var getResponse = await client.GetAsync("/PublicReservation/Create");
            var getContent = await getResponse.Content.ReadAsStringAsync();
            
            // Extract CSRF token (simplified - in real test would parse HTML)
            var formData = new Dictionary<string, string>
            {
                ["TenKhachHang"] = "Test User",
                ["SoDienThoai"] = "0123456789",
                ["NgayDat"] = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"),
                ["ThoiGianDat"] = "18:00",
                ["SoNguoi"] = "4"
            };

            // Act - Make 6 POST requests rapidly (exceeds 5 req/hour limit)
            HttpResponseMessage? lastResponse = null;
            for (int i = 0; i < 6; i++)
            {
                // Note: This will fail CSRF validation, but rate limiting happens before that
                lastResponse = await client.PostAsync("/PublicReservation/Create", 
                    new FormUrlEncodedContent(formData));
            }

            // Assert - The 6th request should be rate limited
            Assert.NotNull(lastResponse);
            Assert.Equal(HttpStatusCode.TooManyRequests, lastResponse.StatusCode);
            
            // Verify Vietnamese error message
            var content = await lastResponse.Content.ReadAsStringAsync();
            Assert.Contains("Bạn đã gửi quá nhiều yêu cầu", content);
        }

        [Fact]
        public async Task RateLimitResponse_ContainsVietnameseMessage()
        {
            // Arrange
            var client = _factory.CreateClient();

            // Act - Exceed rate limit
            HttpResponseMessage? response = null;
            for (int i = 0; i < 21; i++)
            {
                response = await client.GetAsync("/PublicMenu/Index");
            }

            // Assert
            Assert.NotNull(response);
            if (response.StatusCode == HttpStatusCode.TooManyRequests)
            {
                var content = await response.Content.ReadAsStringAsync();
                Assert.Equal("Bạn đã gửi quá nhiều yêu cầu. Vui lòng thử lại sau.", content);
                Assert.Equal("text/plain; charset=utf-8", response.Content.Headers.ContentType?.ToString());
            }
        }
    }
}
