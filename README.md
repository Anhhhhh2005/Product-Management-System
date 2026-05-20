# Product Management System - MVC & SOLID Demo

## 📌 Giới thiệu

Đây là bài tập xây dựng hệ thống quản lý sản phẩm khuyến mãi bằng **ASP.NET Core MVC** nhằm giúp sinh viên:

- Hiểu rõ mô hình **MVC (Model - View - Controller)**
- Áp dụng các nguyên lý **SOLID**
- Sử dụng **Dependency Injection (DI)** trong ASP.NET Core
- Thiết kế hệ thống dễ mở rộng theo nguyên lý **OCP** và **DIP**

---

# 🎯 Mục tiêu bài tập

- Phân biệt rõ vai trò của:
  - **Model** → chứa dữ liệu/nghiệp vụ
  - **View** → hiển thị giao diện
  - **Controller** → điều hướng request

- Áp dụng:
  - **DIP (Dependency Inversion Principle)**
  - **OCP (Open/Closed Principle)**

- Sử dụng DI Container:
  - `AddTransient`
  - `AddScoped`

---

# 📝 Mô tả bài toán

Xây dựng website quản lý sản phẩm nội bộ cho cửa hàng.

## Chức năng chính

### 1. Danh sách sản phẩm

Hiển thị:

- Tên sản phẩm
- Giá gốc
- Giá sau giảm giá
- Số lượng tồn kho

---

### 2. Chính sách giảm giá

Hệ thống có 2 chiến lược giảm giá:

| Chính sách | Mô tả |
|---|---|
| DefaultDiscount | Không giảm giá |
| ClearanceDiscount | Giảm 20% toàn bộ sản phẩm |

---

### 3. Yêu cầu thiết kế

Hệ thống phải đảm bảo:

- Có thể thêm chính sách giảm giá mới
- Không sửa Controller khi thay đổi logic giảm giá
- Tuân thủ SOLID

---

# 🏗️ Cấu trúc thư mục

```bash
MvcSolidDemo
│
├── Controllers/
│   └── ProductController.cs
│
├── Models/
│   └── Product.cs
│
├── Services/
│   ├── IDiscountStrategy.cs
│   ├── DefaultDiscount.cs
│   ├── ClearanceDiscount.cs
│   ├── IProductService.cs
│   └── ProductService.cs
│
├── Views/
│   └── Product/
│       └── Index.cshtml
│
└── Program.cs
```

---

# ⚙️ Công nghệ sử dụng

- ASP.NET Core MVC
- C#
- Bootstrap 5
- Dependency Injection

---

# 📦 Model

## Product.cs

```csharp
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
```

---

# 🧩 Service & SOLID

## Interface chiến lược giảm giá

```csharp
using MvcSolidDemo.Models;

namespace MvcSolidDemo.Services
{
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double originalPrice);
    }
}
```

---

## DefaultDiscount.cs

```csharp
namespace MvcSolidDemo.Services
{
    public class DefaultDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
            => originalPrice;
    }
}
```

---

## ClearanceDiscount.cs

```csharp
namespace MvcSolidDemo.Services
{
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice)
            => originalPrice * 0.8;
    }
}
```

---

# 🛒 Product Service

## IProductService.cs

```csharp
using MvcSolidDemo.Models;

namespace MvcSolidDemo.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
    }
}
```

---

## ProductService.cs

```csharp
using MvcSolidDemo.Models;

namespace MvcSolidDemo.Services
{
    public class ProductService : IProductService
    {
        private readonly IDiscountStrategy _discountStrategy;

        public ProductService(IDiscountStrategy discountStrategy)
        {
            _discountStrategy = discountStrategy;
        }

        public List<Product> GetAllProducts()
        {
            var list = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Laptop ASUS TUF",
                    Price = 20000000,
                    Stock = 10
                },

                new Product
                {
                    Id = 2,
                    Name = "Chuột Logitech G102",
                    Price = 400000,
                    Stock = 50
                },

                new Product
                {
                    Id = 3,
                    Name = "Bàn phím Akko K316",
                    Price = 1500000,
                    Stock = 5
                }
            };

            foreach (var prod in list)
            {
                prod.Price = _discountStrategy.ApplyDiscount(prod.Price);
            }

            return list;
        }
    }
}
```

---

# 🔌 Dependency Injection

## Program.cs

```csharp
using MvcSolidDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();


// Đăng ký chiến lược giảm giá
builder.Services.AddTransient<IDiscountStrategy, ClearanceDiscount>();

// Đăng ký ProductService
builder.Services.AddScoped<IProductService, ProductService>();


var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}"
);

app.Run();
```

---

# 🎮 Controller

## ProductController.cs

```csharp
using Microsoft.AspNetCore.Mvc;
using MvcSolidDemo.Services;

namespace MvcSolidDemo.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();

            return View(products);
        }
    }
}
```

---

# 🖥️ View

## Index.cshtml

```html
@model List<MvcSolidDemo.Models.Product>

<div class="container mt-4">

    <h2>Danh sách sản phẩm khuyến mãi</h2>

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
```

---

# 🚀 Cách chạy project

## 1. Clone project

```bash
git clone <repository-url>
```

---

## 2. Mở project

Mở bằng:

- Visual Studio
- VS Code
- Rider

---

## 3. Chạy ứng dụng

```bash
dotnet run
```

---

## 4. Truy cập trình duyệt

```text
https://localhost:xxxx/Product
```

---

# 🧠 Nguyên lý SOLID áp dụng

| Nguyên lý | Áp dụng |
|---|---|
| SRP | Tách Model, Service, Controller |
| OCP | Dễ thêm Discount Strategy mới |
| DIP | Controller phụ thuộc Interface |
| DI | Inject Service qua Constructor |

---

# 📌 Kết quả đạt được

- Áp dụng thành công MVC
- Hiểu Dependency Injection
- Tách biệt nghiệp vụ rõ ràng
- Dễ mở rộng hệ thống

---

# 📚 Kiến thức học được

- ASP.NET Core MVC
- SOLID Principles
- Dependency Injection
- Service Layer Pattern
- Strategy Pattern

---

# 👨‍💻 Tác giả

- Nguyễn Đức Anh
- MSV: 1771020050
- ASP.NET Core Practice Project
