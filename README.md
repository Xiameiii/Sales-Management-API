# Sales Management API - .NET 8 Backend

Dự án này là một hệ thống Backend API mô phỏng quản lý bán hàng và tồn kho, được xây dựng bằng công nghệ .NET 8 mới nhất.

## 🚀 Tính năng chính
- **Quản lý sản phẩm:** Xem danh sách toàn bộ sản phẩm và thông tin chi tiết.
- **Kiểm tra tồn kho:** Hệ thống tự động kiểm tra số lượng hàng trước khi bán.
- **Xử lý đơn hàng:** Cập nhật số lượng tồn kho ngay khi phát sinh giao dịch thành công.

## 🛠 Công nghệ sử dụng
- **C# & .NET 8:** Ngôn ngữ và nền tảng chính.
- **Minimal API:** Thiết kế cổng kết nối gọn nhẹ, hiệu năng cao.
- **LINQ:** Xử lý và tìm kiếm dữ liệu trong danh sách một cách tối ưu.

## 📁 Cấu trúc thư mục
- `src/Product.cs`: Định nghĩa cấu trúc dữ liệu sản phẩm.
- `src/Program.cs`: Nơi xử lý logic nghiệp vụ và định nghĩa các endpoint API.
- `src/SalesApi.csproj`: File cấu hình dự án Web.

## 📖 Hướng dẫn sử dụng
Sau khi chạy dự án, bạn có thể truy cập các đường dẫn sau:
- `GET /api/products`: Xem toàn bộ kho hàng.
- `GET /api/products/{id}`: Xem chi tiết một sản phẩm.
- `POST /api/sales`: Thực hiện giao dịch bán hàng.