BÀI TẬP: XÂY DỰNG HỆ THỐNG QUẢN LÝ SẢN PHẨM KHUYẾN MÃI (PRODUCT MANAGEMENT SYSTEM)
1. Mục tiêu bài tập
Sinh viên hiểu và phân định rõ vai trò của M-V-C (Model chứa dữ liệu/nghiệp vụ, View hiển thị giao diện, Controller điều hướng).
Áp dụng nguyên lý DIP (Dependency Inversion): Controller không tự new Service.
Sử dụng thành thạo DI Container của ASP.NET Core để đăng ký dịch vụ (builder.Services.AddTransient, AddScoped).
2. Mô tả bài toán
Xây dựng một trang web nội bộ cho quản lý cửa hàng:
1.Trang danh sách sản phẩm: Hiển thị tên, giá gốc, giá sau khi giảm và số lượng tồn kho.
2.Hệ thống có 2 loại chính sách giảm giá: Giảm giá mặc định (không giảm) và Giảm giá xả kho (giảm 20% cho tất cả sản phẩm).
3.Thiết kế hệ thống sao cho việc thay đổi hoặc thêm chính sách giảm giá mới không làm ảnh hưởng đến Controller (áp dụng OCP và DIP).

3. Hướng dẫn cấu trúc Code mẫu (Giao cho sinh viên triển khai)
Cấu trúc thư mục và các Interface cốt lõi phía dưới, sinh viên tự hoàn thiện phần thân hàm (Logic) và giao diện (View).
Cây thư mục như sau: 
Dự án MvcSolidDemo
│
├── Controllers/
│   └── ProductController.cs
│
├── Models/
│   └── Product.cs             <-- Chỉ chứa thuộc tính dữ liệu của Sản phẩm
│
├── Services/                  <-- NƠI VIẾT CÁC PHƯƠNG THỨC GIẢM GIÁ
│   ├── IDiscountStrategy.cs   <-- File chứa Interface
│   ├── DefaultDiscount.cs     <-- File chứa class không giảm giá
│   ├── ClearanceDiscount.cs   <-- File chứa class giảm giá xả kho 20%
│   └── IProductService.cs     <-- File chứa logic lấy danh sách sản phẩm
│
├── Views/
│   └── Product/
│       └── Index.cshtml
│
└── Program.cs                 <-- Nơi đăng ký DI (AddTransient, AddScoped)
Bước 1: Định nghĩa Model (M trong MVC)
Sinh viên tạo file Product.cs trong thư mục Models:
namespace MvcSolidDemo.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
    }
}
Bước 2: Tạo các Interface và Service xử lý nghiệp vụ (Áp dụng SOLID)
Tạo thư mục Services. Để tránh Controller phụ thuộc trực tiếp vào Class cụ thể, sinh viên phải định nghĩa Interface:
using MvcSolidDemo.Models;
namespace MvcSolidDemo.Services
{
    // Interface cho chiến lược giảm giá (Nguyên lý OCP)
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double originalPrice);
    }
    // Chiến lược 1: Không giảm giá
    public class DefaultDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice;
    }
    // Chiến lược 2: Giảm giá xả kho 20%
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice * 0.8;
    }

    // Interface quản lý Sản phẩm (Nguyên lý DIP)
    public interface IProductService
    {
        List<Product> GetAllProducts();
    }
    public class ProductService : IProductService
    {
        private readonly IDiscountStrategy _discountStrategy;
        // Ép buộc Inject chiến lược giảm giá qua Constructor
        public ProductService(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }
        public List<Product> GetAllProducts()
        {
            // Giả lập dữ liệu (Sinh viên có thể tự hardcode hoặc kết nối DB nếu muốn nâng cao)
            var list = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop ASUS TUF", Price = 20000000, Stock = 10 },
                new Product { Id = 2, Name = "Chuột Logitech G102", Price = 400000, Stock = 50 },
                new Product { Id = 3, Name = "Bàn phím Akko K316", Price = 1500000, Stock = 5 }
            };
            // Tính lại giá dựa trên chiến lược được cấu hình
            foreach (var prod in list)
            {
                prod.Price = _discountStrategy.ApplyDiscount(prod.Price);
            }
            return list;
        }
    }
}
Bước 3: Cấu hình DI(Dependency Injection) Container trong Program.cs
Sinh viên phải vào file Program.cs để đăng ký các dịch vụ với DI Container của ASP.NET Core:
using MvcSolidDemo.Services;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
// --- SINH VIÊN PHẢI CẤU HÌNH ĐOẠN NÀY ---
// Đăng ký chiến lược giảm giá muốn sử dụng (ví dụ: muốn xả kho thì chọn ClearanceDiscount hoặc chọn DefaultDiscount)
builder.Services.AddTransient<IDiscountStrategy, ClearanceDiscount>();
// Đăng ký ProductService
builder.Services.AddScoped<IProductService, ProductService>();
var app = builder.Build();
// ... (các cấu hình Middleware mặc định của ASP.NET Core)
app.MapControllerRoute(name: "default", pattern: "{controller=Product}/{action=Index}/{id?}");
app.Run();
Bước 4: Tạo Controller (C trong MVC)
Sinh viên viết ProductController.cs. Tuyệt đối không dùng new ProductService().
using Microsoft.AspNetCore.Mvc;
using MvcSolidDemo.Services;

namespace MvcSolidDemo.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        // DI Container sẽ tự động tìm kiếm và truyền ProductService vào đây
        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();
            return View(products); // Truyền Model sang View
        }
    }
}
Bước 5: Tạo View hiển thị (V trong MVC)
Sinh viên tạo file Index.cshtml trong thư mục Views/Product/ để hiển thị danh sách dạng bảng (Table HTML phối hợp Bootstrap cơ bản):
@model List<MvcSolidDemo.Models.Product>

<div class="container mt-4">
    <h2>Danh sách sản phẩm đang áp dụng khuyến mãi</h2>
    <table class="table table-striped table-bordered mt-3">
        <thead class="table-dark">
            <tr>
                <th>ID</th>
                <th>Tên sản phẩm</th>
                <th>Giá sau khuyến mãi</th>
                <th>Số lượng kho</th>
            </tr>
        </thead>
        <tbody>
            @foreach (var item in Model)
            {
                <tr>
                    <td>@item.Id</td>
                    <td>@item.Name</td>
                    <td>@item.Price.ToString("N0") VNĐ</td>
                    <td>@item.Stock</td>
                </tr>
            }
        </tbody>
    </table>
</div>


