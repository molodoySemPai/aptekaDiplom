using Microsoft.EntityFrameworkCore;
using aptekaDiplom.Data;
using aptekaDiplom.Models;

namespace aptekaDiplom.Services;

public class CartService
{
    private readonly IDbContextFactory<ApplicationDbContext> _dbContextFactory;

    public CartService(IDbContextFactory<ApplicationDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<Cart> GetOrCreateCartAsync(string userId)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        var cart = await context.Carts
            .Include(c => c.CartItems)
            .ThenInclude(ci => ci.Medicine)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            context.Carts.Add(cart);
            await context.SaveChangesAsync();
        }

        return cart;
    }

    public async Task AddToCartAsync(string userId, int medicineId, int quantity = 1)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        var cart = await GetOrCreateCartAsync(userId);

        var cartItem = await context.CartItems
            .FirstOrDefaultAsync(ci => ci.CartId == cart.Id && ci.MedicineId == medicineId);

        if (cartItem != null)
        {
            cartItem.Quantity += quantity;
        }
        else
        {
            cartItem = new CartItem
            {
                CartId = cart.Id,
                MedicineId = medicineId,
                Quantity = quantity
            };
            context.CartItems.Add(cartItem);
        }

        cart.UpdatedAt = DateTime.Now;
        await context.SaveChangesAsync();
    }

    public async Task UpdateQuantityAsync(string userId, int cartItemId, int newQuantity)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        var cartItem = await context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

        if (cartItem != null)
        {
            if (newQuantity <= 0)
            {
                context.CartItems.Remove(cartItem);
            }
            else
            {
                cartItem.Quantity = newQuantity;
            }

            cartItem.Cart.UpdatedAt = DateTime.Now;
            await context.SaveChangesAsync();
        }
    }

    public async Task RemoveFromCartAsync(string userId, int cartItemId)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        var cartItem = await context.CartItems
            .Include(ci => ci.Cart)
            .FirstOrDefaultAsync(ci => ci.Id == cartItemId && ci.Cart.UserId == userId);

        if (cartItem != null)
        {
            context.CartItems.Remove(cartItem);
            cartItem.Cart.UpdatedAt = DateTime.Now;
            await context.SaveChangesAsync();
        }
    }

    public async Task<int> GetCartItemsCountAsync(string userId)
    {
        using var context = await _dbContextFactory.CreateDbContextAsync();

        var cart = await context.Carts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId);

        return cart?.CartItems?.Sum(ci => ci.Quantity) ?? 0;
    }
}