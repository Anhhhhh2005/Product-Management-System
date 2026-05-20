namespace MvcSolidDemo.Services
{
    // Giảm giá xả kho 20%
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
        {
            return originalPrice * 0.8;
        }
    }
}
