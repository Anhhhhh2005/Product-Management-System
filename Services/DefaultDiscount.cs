namespace MvcSolidDemo.Services
{
    // Không giảm giá
    public class DefaultDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
        {
            return originalPrice;
        }
    }
}
