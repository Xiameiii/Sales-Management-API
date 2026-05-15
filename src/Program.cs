using SalesApi;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Giả lập cơ sở dữ liệu trong bộ nhớ
var inventory = new List<Product> {
    new Product { Id = 1, Name = "Laptop Dell XPS", Price = 1500, Stock = 5 },
    new Product { Id = 2, Name = "Chuột Logitech", Price = 50, Stock = 20 },
    new Product { Id = 3, Name = "Bàn phím cơ", Price = 120, Stock = 15 }
};

// API 1: Lấy toàn bộ danh sách sản phẩm
app.MapGet("/api/products", () => inventory);

// API 2: Tìm sản phẩm theo ID
app.MapGet("/api/products/{id}", (int id) => 
    inventory.FirstOrDefault(p => p.Id == id) is Product p 
    ? Results.Ok(p) 
    : Results.NotFound("Không tìm thấy sản phẩm này!"));

// API 3: Xử lý bán hàng (Giảm số lượng tồn kho)
app.MapPost("/api/sales", (int productId, int quantity) => {
    var product = inventory.FirstOrDefault(p => p.Id == productId);
    if (product == null) return Results.NotFound();
    if (product.Stock < quantity) return Results.BadRequest("Hàng trong kho không đủ!");

    product.UpdateStock(quantity);
    return Results.Ok($"Đã bán {quantity} {product.Name}. Còn lại: {product.Stock}");
});

app.Run();