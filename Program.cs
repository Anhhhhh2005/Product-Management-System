using MvcSolidDemo.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


// Đăng ký chiến lược giảm giá

// Không giảm giá
// builder.Services.AddTransient<IDiscountStrategy, DefaultDiscount>();

// Giảm giá xả kho 20%
builder.Services.AddTransient<IDiscountStrategy, ClearanceDiscount>();


// Đăng ký ProductService
builder.Services.AddScoped<IProductService, ProductService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


// Route mặc định
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.Run();
