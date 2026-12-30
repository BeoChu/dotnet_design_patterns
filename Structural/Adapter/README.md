# Adapter

## 1. Definition

Adapter là structural design pattern chuyển đổi interface của một class thành interface mà client đang mong đợi.

## 2. Intent

Cho phép checkout dùng một hợp đồng thanh toán thống nhất dù SDK của nhà cung cấp có method và kiểu dữ liệu khác nhau.

## 3. Problem

Ứng dụng gọi `Pay`, nhưng SDK PayPal cung cấp `MakePayment` và nhận số tiền theo cents. Nếu checkout trực tiếp gọi mỗi SDK, logic nghiệp vụ phải biết chi tiết từng nhà cung cấp.

## 4. Solution

Định nghĩa `IPaymentGateway`. `PayPalGatewayAdapter` giữ `PayPalSdk` bằng composition và chuyển đổi request sang lời gọi `MakePayment`. Đây là Object Adapter. Adapter thẻ cũng triển khai cùng interface.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `Payment` | Dữ liệu thanh toán của ứng dụng. |
| `IPaymentGateway` | Target interface mà checkout hiểu. |
| `PayPalSdk`, `CardGateway` | Adaptee APIs có interface sẵn có khác nhau. |
| `PayPalGatewayAdapter`, `CardGatewayAdapter` | Adapter dùng composition để chuyển đổi lời gọi/dữ liệu. |
| `CheckoutService` | Client chỉ gọi `IPaymentGateway.Pay`. |

Client phụ thuộc Target; Adapter giữ Adaptee. Composition giúp thay SDK hoặc adapter mà không sửa checkout.

```mermaid
classDiagram
    class IPaymentGateway {
        <<interface>>
        +Pay(payment)
    }
    class CheckoutService
    class PayPalGatewayAdapter
    class CardGatewayAdapter
    class PayPalSdk {
        +MakePayment(invoice, amountInCents)
    }
    class CardGateway {
        +Charge(orderId, amount)
    }
    IPaymentGateway <|.. PayPalGatewayAdapter
    IPaymentGateway <|.. CardGatewayAdapter
    CheckoutService --> IPaymentGateway
    PayPalGatewayAdapter *--> PayPalSdk : wraps
    CardGatewayAdapter *--> CardGateway : wraps
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` có method `PayByCard` và `PayByPayPal` riêng trong checkout. Đây có thể hợp lý với hai tích hợp nhỏ, nhưng client phải biết khác biệt API và việc thêm provider làm checkout tăng thêm method/nhánh.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` chuẩn hóa thành `IPaymentGateway`. Adapter PayPal chuyển `49.99 USD` thành `4999` cents. Checkout không phụ thuộc SDK. Composition root chọn adapter.

**Khác biệt:** Adapter thay đổi interface mà client nhìn thấy; SDK vẫn giữ interface nguyên bản.

## 8. Execution Flow

1. `Program` tạo `PayPalSdk` rồi bọc bằng `PayPalGatewayAdapter`.
2. Adapter được truyền vào `CheckoutService` qua `IPaymentGateway`.
3. Checkout gọi `Pay` với `Payment` chuẩn của ứng dụng.
4. Adapter đổi amount sang cents và gọi SDK.

Chạy hai project:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của cả hai:

```text
PayPal paid 4999 cents for ORD-3001.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** cô lập API ngoài, chuyển đổi dữ liệu tại biên, client phụ thuộc abstraction (DIP), provider mới có thể thêm mà không sửa checkout (OCP).

**Đánh đổi:** thêm lớp adapter; mapping có thể phức tạp nếu semantics của API khác nhau; adapter không làm API vốn không tương thích về nghiệp vụ trở nên tự động tương thích.

## 10. When to Use

Dùng khi tích hợp legacy code, thư viện bên thứ ba hoặc service có interface không khớp với interface nội bộ.

## 11. When Not to Use

Không cần Adapter nếu interface đã phù hợp hoặc chỉ tạo một lớp chuyển tiếp không có mapping hay ranh giới rõ ràng.

## 12. Related Patterns

| So sánh | Ý định, cấu trúc và lựa chọn |
| --- | --- |
| Adapter vs Bridge | Adapter sửa interface của thành phần có sẵn để client dùng được. Bridge được thiết kế từ đầu để tách abstraction và implementation thành hai chiều phát triển độc lập. Chọn Adapter cho API lệch interface; Bridge khi chủ động tách hai trục như loại thông báo và kênh gửi. |
| Adapter vs Facade | Adapter cung cấp interface tương thích thường cho một adaptee; Facade đưa ra API đơn giản hơn để điều phối nhiều subsystem. Chọn Adapter khi interface không khớp; Facade khi workflow phía sau phức tạp. |
| Adapter vs Decorator | Adapter đổi interface; Decorator giữ cùng interface và thêm trách nhiệm. Ví dụ: đổi `MakePayment` sang `Pay` là Adapter; thêm warranty vào order là Decorator. |

Adapter là design pattern, không phải architectural pattern hay architectural style.

## 13. Interview Questions

**Object Adapter và Class Adapter khác gì?**  
Object Adapter dùng composition; Class Adapter dùng inheritance và bị giới hạn bởi ngôn ngữ/quan hệ kế thừa. Ví dụ này dùng Object Adapter.

**Adapter có sửa SDK không?**  
Không. Nó bọc SDK và chuyển đổi giữa hai hợp đồng.

**SOLID nào được hỗ trợ?**  
DIP qua `IPaymentGateway`; OCP khi thêm adapter provider mà không sửa checkout.
