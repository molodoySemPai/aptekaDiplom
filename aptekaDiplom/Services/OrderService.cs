using Microsoft.EntityFrameworkCore;
using aptekaDiplom.Data;
using aptekaDiplom.Models;

namespace aptekaDiplom.Services;

public class OrderService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;
    private readonly CartService _cartService;

    public OrderService(IDbContextFactory<ApplicationDbContext> dbContextFactory, CartService cartService)
    {
        _dbContextFactory = dbContextFactory;
        _cartService = cartService;
    }

    public async Task<Order> CreateOrderAsync(string userId, DateTime? pickupTime, string deliveryAddress, string comment)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        var cart = await _cartService.GetOrCreateCartAsync(userId);

        if (cart.CartItems == null || !cart.CartItems.Any())
        {
            throw new Exception("Корзина пуста");
        }

        // Проверка наличия на складе
        foreach (var item in cart.CartItems)
        {
            var medicine = await context.Medicines.FindAsync(item.MedicineId);
            if (medicine.StockQuantity < item.Quantity)
            {
                throw new Exception($"Препарат {medicine.Name} в наличии в количестве {medicine.StockQuantity}, вы заказали {item.Quantity}");
            }
        }

        // Создание заказа
        var order = new Order
        {
            UserId = userId,
            OrderDate = DateTime.Now,
            PickupTime = pickupTime,
            DeliveryAddress = deliveryAddress,
            Status = "Новый",
            TotalPrice = cart.CartItems.Sum(ci => ci.Quantity * ci.Medicine.Price),
            Comment = comment
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        // Создание элементов заказа и списание со склада
        foreach (var item in cart.CartItems)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                MedicineId = item.MedicineId,
                MedicineName = item.Medicine.Name,
                PriceAtTime = item.Medicine.Price,
                Quantity = item.Quantity,
                TotalPrice = item.Quantity * item.Medicine.Price
            };
            context.OrderItems.Add(orderItem);

            // Списание со склада
            var medicine = await context.Medicines.FindAsync(item.MedicineId);
            medicine.StockQuantity -= item.Quantity;
        }

        // Очистка корзины
        context.CartItems.RemoveRange(cart.CartItems);

        await context.SaveChangesAsync();

        return order;
    }

    public async Task<List<Order>> GetUserOrdersAsync(string userId)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Medicine)
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order> GetOrderByIdAsync(int orderId)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        return await context.Orders
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.Medicine)
            .FirstOrDefaultAsync(o => o.Id == orderId);
    }
}