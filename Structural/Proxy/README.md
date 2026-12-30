# Proxy

## 1. Definition

Proxy là structural design pattern cung cấp object đại diện có cùng interface với object thật để kiểm soát cách truy cập object đó.

## 2. Intent

Không tải ảnh sản phẩm từ remote storage cho tới khi giao diện thật sự cần hiển thị, sau đó giữ instance để tái sử dụng.

## 3. Problem

Ảnh remote tốn I/O và thời gian. Nếu tạo/tải ảnh cho mọi product listing ngay lập tức, danh sách lớn chậm dù người dùng chưa mở mọi ảnh.

## 4. Solution

`ProductImageProxy` triển khai `IProductImage` như real subject. Proxy tạo `RemoteProductImage` lần đầu `Display` được gọi và giữ object đã tạo cho các lần tiếp theo.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `IProductImage` | Subject interface chung. |
| `RemoteProductImage` | RealSubject mô phỏng resource tải remote đắt. |
| `ProductImageProxy` | Proxy trì hoãn khởi tạo và cache real subject. |
| `Program` | Client chỉ giữ interface và gọi `Display`. |

Client không cần biết có proxy. Proxy tạo/ủy quyền cho real subject khi cần.

```mermaid
classDiagram
    class IProductImage {
        <<interface>>
        +Display()
    }
    class RemoteProductImage
    class ProductImageProxy {
        -IProductImage _realImage
        +Display()
    }
    class Program
    IProductImage <|.. RemoteProductImage
    IProductImage <|.. ProductImageProxy
    ProductImageProxy --> RemoteProductImage : creates lazily
    Program --> IProductImage : uses
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` tạo remote image khi product listing được tạo. Constructor mô phỏng tải resource ngay, kể cả trước khi client gọi `Display`.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` tạo `ProductImageProxy` nhẹ. Lần `Display` đầu tạo real image; lần tiếp theo dùng cùng object. Đây là virtual proxy tập trung vào lazy initialization.

**Khác biệt:** client vẫn gọi cùng operation, nhưng resource đắt chỉ xuất hiện khi có demand.

## 8. Execution Flow

1. Client tạo proxy; real image chưa tồn tại.
2. Lần `Display` đầu, proxy gọi factory và giữ real subject.
3. Proxy ủy quyền display.
4. Lần gọi tiếp theo dùng object đã giữ, không tạo/tải lại resource.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output dùng pattern:

```text
Listing created; remote image is not loaded yet.
Downloading image from https://storage.example/products/keyboard.jpg...
Product image displayed.
Product image displayed.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** lazy initialization, giảm công việc không cần thiết, proxy có thể thêm access control hoặc cache mà client không đổi.

**Đánh đổi:** thêm indirection; lần truy cập đầu có thể chậm; cache/lifecycle và lỗi remote cần được xử lý trong hệ thống thật. Ví dụ không thực hiện network I/O thật.

## 10. When to Use

Dùng khi cần kiểm soát access, lazy-load resource, cache kết quả hoặc bảo vệ tài nguyên đắt mà vẫn giữ interface client ổn định.

## 11. When Not to Use

Không dùng nếu object nhẹ và luôn cần ngay, hoặc proxy chỉ chuyển tiếp mà không có trách nhiệm access/lifecycle rõ ràng.

## 12. Related Patterns

| So sánh | Khác biệt |
| --- | --- |
| Proxy vs Decorator | Cùng interface và wrapping. Proxy kiểm soát access/lifecycle tới subject; Decorator bổ sung behavior/responsibility cho component. Chọn Proxy cho lazy ảnh; Decorator cho thêm warranty. |
| Proxy vs Adapter | Proxy giữ cùng interface; Adapter chuyển interface để client tương thích. |
| Proxy vs Facade | Proxy đại diện cho một subject và thường giữ cùng interface; Facade đơn giản hóa interaction với nhiều subsystem. |

Proxy là design pattern, không phải service architecture.

## 13. Interview Questions

**Proxy và RealSubject có phải cùng interface?**  
Thông thường có, để client có thể dùng proxy thay real subject.

**Virtual proxy là gì?**  
Proxy trì hoãn tạo resource đắt cho tới khi operation cần nó.

**Proxy khác Decorator ở intent nào?**  
Proxy kiểm soát truy cập/lifecycle; Decorator mở rộng hành vi. Cấu trúc có thể tương tự nhưng mục tiêu khác.
