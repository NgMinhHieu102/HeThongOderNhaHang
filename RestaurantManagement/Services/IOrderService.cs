using RestaurantManagement.Models;
using RestaurantManagement.ViewModels;

namespace RestaurantManagement.Services
{
    public interface IOrderService
    {
        // Order/Invoice CRUD Operations
        Task<IEnumerable<HoaDon>> GetAllOrdersAsync();
        Task<HoaDon?> GetOrderByIdAsync(int id);
        Task<bool> CreateOrderAsync(CreateOrderViewModel model);
        Task<bool> UpdateOrderAsync(int id, UpdateOrderViewModel model);
        Task<bool> DeleteOrderAsync(int id);

        // Order Items Management
        Task<bool> AddOrderItemAsync(int orderId, AddOrderItemViewModel model);
        Task<bool> UpdateOrderItemAsync(int itemId, UpdateOrderItemViewModel model);
        Task<bool> RemoveOrderItemAsync(int itemId);
        Task<IEnumerable<ChiTietHoaDon>> GetOrderItemsAsync(int orderId);

        // Order Status Management
        Task<bool> UpdateOrderStatusAsync(int id, string status);
        Task<bool> CompleteOrderAsync(int id);
        Task<bool> CancelOrderAsync(int id);
        Task<bool> ProcessPaymentAsync(int id);

        // Order Calculations
        Task<decimal> CalculateOrderTotalAsync(int orderId);
        Task<OrderSummaryViewModel?> GetOrderSummaryAsync(int orderId);
        Task<bool> RecalculateOrderTotalAsync(int orderId);

        // Order Search and Filtering
        Task<IEnumerable<HoaDon>> GetOrdersByStatusAsync(string status);
        Task<IEnumerable<HoaDon>> GetOrdersByDateAsync(DateTime date);
        Task<IEnumerable<HoaDon>> GetOrdersByTableAsync(int tableId);
        Task<IEnumerable<HoaDon>> GetOrdersByEmployeeAsync(int employeeId);
        Task<IEnumerable<HoaDon>> GetOrdersByCustomerAsync(int customerId);

        // Order Management Views
        Task<IEnumerable<OrderListViewModel>> GetOrdersForListAsync();
        Task<OrderDetailsViewModel?> GetOrderDetailsAsync(int id);
        Task<OrderStatsViewModel> GetOrderStatsAsync();
        Task<IEnumerable<OrderListViewModel>> GetTodayOrdersAsync();
        Task<IEnumerable<OrderListViewModel>> GetActiveOrdersAsync();

        // Table Integration
        Task<HoaDon?> GetActiveOrderForTableAsync(int tableId);
        Task<bool> AssignOrderToTableAsync(int orderId, int tableId);
        Task<bool> ReleaseTableFromOrderAsync(int orderId);

        // Employee Integration
        Task<bool> AssignOrderToEmployeeAsync(int orderId, int employeeId);
        Task<IEnumerable<HoaDon>> GetEmployeeOrdersAsync(int employeeId, DateTime? date = null);

        // Payment Processing
        Task<bool> CanProcessPaymentAsync(int orderId);
        Task<PaymentSummaryViewModel?> GetPaymentSummaryAsync(int orderId);
        Task<bool> ValidateOrderForPaymentAsync(int orderId);
    }
}