namespace MvcSolidDemo.Services
{
    // Interface chiến lược giảm giá
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double originalPrice);
    }
}
