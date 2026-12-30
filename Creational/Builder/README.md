# Builder

## 1. Definition

Builder là creational design pattern xây dựng một object phức tạp theo từng bước, cho phép chỉ định các phần tùy chọn mà không cần constructor dài với nhiều tham số.

## 2. Intent

Tạo đơn hàng với thông tin bắt buộc và tùy chọn rõ nghĩa: khách hàng, sản phẩm, địa chỉ giao hàng, giảm giá, gói quà và thông tin thanh toán.

## 3. Problem

Constructor trực tiếp với nhiều tham số dễ gây nhầm vị trí, đặc biệt khi có nhiều giá trị cùng kiểu. Khi các thuộc tính tùy chọn tăng, overload constructor và validation trở nên khó theo dõi.

## 4. Solution

`OrderBuilder` cung cấp method có tên theo ý nghĩa nghiệp vụ. Client thêm các tùy chọn cần thiết rồi gọi `Build`, nơi kiểm tra invariant trước khi tạo `Order` immutable.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `Order` | Sản phẩm cuối cùng, biểu diễn bằng record bất biến. |
| `OrderBuilder` | Giữ dữ liệu trong lúc tạo, cung cấp bước cấu hình và xác thực ở `Build`. |
| `Program` | Khởi tạo builder, cấu hình đơn hàng và yêu cầu sản phẩm cuối. |

Client gọi builder theo chuỗi. Builder chỉ tạo `Order` khi dữ liệu bắt buộc hợp lệ. Không cần Director riêng vì trình tự dựng trong ví dụ ngắn và chỉ có một quy trình.

```mermaid
classDiagram
    class OrderBuilder {
        -string _customerId
        -string _productName
        -int _quantity
        +ForCustomer(customerId) OrderBuilder
        +WithProduct(name, quantity) OrderBuilder
        +ShipTo(address) OrderBuilder
        +WithDiscount(discount) OrderBuilder
        +GiftWrapped() OrderBuilder
        +PayWith(paymentInformation) OrderBuilder
        +Build() Order
    }
    class Order {
        +string CustomerId
        +string ProductName
        +int Quantity
        +string ShippingAddress
        +decimal Discount
        +bool GiftWrapped
        +string PaymentInformation
    }
    OrderBuilder ..> Order : builds
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` gọi một constructor positional với bảy tham số. Cách này vẫn có thể chấp nhận với object nhỏ, ít thay đổi. Ở đây, lời gọi kém tự mô tả: cần nhớ thứ tự `shippingAddress`, `discount`, `giftWrapped`, `paymentInformation`; constructor cũng khó biểu diễn rõ tùy chọn nào không được cung cấp.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` dùng fluent methods. Thông tin bắt buộc được xác thực trong `Build`; thông tin tùy chọn chỉ được đặt khi cần. `Order` không có setter nên trạng thái sau khi tạo không bị thay đổi qua builder.

**Khác biệt chính:** phiên bản đầu truyền mọi giá trị cùng lúc theo vị trí; phiên bản sau diễn tả từng lựa chọn theo tên và gom validation vào điểm tạo.

## 8. Execution Flow

1. Tạo `OrderBuilder`.
2. Đặt khách hàng và sản phẩm.
3. Thêm địa chỉ, giảm giá, gói quà và payment information.
4. Gọi `Build`; builder kiểm tra khách hàng, sản phẩm, số lượng và giảm giá.
5. Builder trả về `Order` đã hoàn chỉnh.

Chạy:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Kết quả dự kiến:

```text
Order for CUST-42: 1 x Mechanical Keyboard
Ship to: 42 Nguyen Trai Street, Ho Chi Minh City; discount: USD 10.00; gift wrap: True
Payment: Visa ending in 4242
```

## 9. Advantages and Disadvantages

**Ưu điểm:** lời gọi dễ đọc; biểu diễn tùy chọn rõ; validation tập trung; object cuối có thể bất biến.

**Đánh đổi:** thêm builder cho object đơn giản; builder mutable không nên chia sẻ giữa threads hoặc tái sử dụng đồng thời. Có thể tạo builder mới cho mỗi sản phẩm.

## 10. When to Use

Dùng khi object có nhiều tham số tùy chọn, quy trình tạo có validation, hoặc cần một API tạo object dễ đọc và khó cấu hình sai.

## 11. When Not to Use

Không cần Builder cho object nhỏ có vài thuộc tính bắt buộc và constructor/record constructor đã rõ. Builder không nên trở thành lớp trung gian cho mọi DTO đơn giản.

## 12. Related Patterns

| Pattern | Khác biệt |
| --- | --- |
| Abstract Factory | Chọn và tạo product thuộc family; Builder điều khiển từng bước tạo một object phức tạp. |
| Factory Method | Ủy quyền loại concrete product cho subclass; Builder diễn tả các phần và tùy chọn của object. |
| Prototype | Clone object đã tồn tại; Builder tạo object mới từ các bước cấu hình. |

Builder là design pattern, không phải architectural pattern hay architectural style.

## 13. Interview Questions

**Builder giải quyết vấn đề gì?**  
Nó làm rõ việc tạo object nhiều phần hoặc nhiều tùy chọn, đồng thời tập trung validation.

**Vì sao `Build` hữu ích?**  
Đây là điểm kiểm tra invariant và trả object chỉ khi cấu hình hợp lệ.

**Builder có cần Director không?**  
Không luôn cần. Director hữu ích khi có quy trình dựng chuẩn được tái sử dụng; ví dụ đơn giản có thể gọi builder trực tiếp.

**Có thể dùng immutable product không?**  
Có. Builder mutable trong lúc cấu hình, sau đó tạo product immutable để sử dụng an toàn hơn.
