using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface IRevenueService
    {
        // Daily Revenue Reports
        Task<DailyRevenueViewModel> GetDailyRevenueAsync(DateTime date);
        Task<IEnumerable<DailyRevenueViewModel>> GetDailyRevenueRangeAsync(DateTime fromDate, DateTime toDate);
        
        // Monthly Revenue Reports
        Task<MonthlyRevenueViewModel> GetMonthlyRevenueAsync(int year, int month);
        Task<IEnumerable<MonthlyRevenueViewModel>> GetMonthlyRevenueRangeAsync(DateTime fromDate, DateTime toDate);
        
        // Revenue Summary and Analytics
        Task<RevenueSummaryViewModel> GetRevenueSummaryAsync(DateTime fromDate, DateTime toDate);
        Task<RevenueAnalyticsViewModel> GetRevenueAnalyticsAsync(DateTime fromDate, DateTime toDate);
        
        // Top Performing Items and Categories
        Task<IEnumerable<TopSellingItemViewModel>> GetTopSellingItemsAsync(DateTime fromDate, DateTime toDate, int topCount = 10);
        Task<IEnumerable<CategoryRevenueViewModel>> GetCategoryRevenueAsync(DateTime fromDate, DateTime toDate);
        
        // Employee Revenue Performance
        Task<IEnumerable<EmployeeRevenueViewModel>> GetEmployeeRevenueAsync(DateTime fromDate, DateTime toDate);
        
        // Revenue Trends and Comparisons
        Task<RevenueTrendViewModel> GetRevenueTrendAsync(DateTime fromDate, DateTime toDate);
        Task<RevenueComparisonViewModel> GetRevenueComparisonAsync(DateTime currentFromDate, DateTime currentToDate, DateTime previousFromDate, DateTime previousToDate);
        
        // Payment Method Analysis
        Task<IEnumerable<PaymentMethodRevenueViewModel>> GetPaymentMethodRevenueAsync(DateTime fromDate, DateTime toDate);
        
        // Time-based Revenue Analysis
        Task<IEnumerable<HourlyRevenueViewModel>> GetHourlyRevenueAsync(DateTime date);
        Task<IEnumerable<WeeklyRevenueViewModel>> GetWeeklyRevenueAsync(int year);
        
        // Revenue Forecasting (Basic)
        Task<RevenueForecastViewModel> GetRevenueForecastAsync(DateTime fromDate, int forecastDays = 30);
        
        // Export and Reporting
        Task<RevenueReportViewModel> GenerateRevenueReportAsync(DateTime fromDate, DateTime toDate, string reportType = "summary");
        Task<bool> ExportRevenueDataAsync(DateTime fromDate, DateTime toDate, string format = "excel");
        
        // Dashboard Statistics
        Task<RevenueDashboardViewModel> GetRevenueDashboardAsync();
        Task<IEnumerable<RevenueKPIViewModel>> GetRevenueKPIsAsync(DateTime fromDate, DateTime toDate);
        
        // Revenue Validation and Audit
        Task<bool> ValidateRevenueDataAsync(DateTime fromDate, DateTime toDate);
        Task<IEnumerable<RevenueAuditViewModel>> GetRevenueAuditTrailAsync(DateTime fromDate, DateTime toDate);
    }
}