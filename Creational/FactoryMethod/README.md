# Factory Method

## 1. Definition

Factory Method là creational design pattern định nghĩa một phương thức tạo đối tượng trong creator, còn lớp con quyết định concrete product nào sẽ được tạo.

## 2. Intent

Tách quy trình xử lý thanh toán khỏi việc chọn gateway cụ thể. Client làm việc với `PaymentProcessor`; mỗi processor chuyên biệt tạo gateway thanh toán tương ứng.

## 3. Problem

Checkout thương mại điện tử cần hỗ trợ thẻ tín dụng, PayPal và chuyển khoản. Nếu một service dùng `switch` để chọn gateway, mỗi phương thức mới làm service trung tâm lớn hơn và phải sửa lại.

## 4. Solution

`PaymentProcessor` cung cấp luồng `ProcessPayment` và khai báo `CreateGateway`. Các lớp con override factory method để tạo gateway phù hợp. Phần checkout có thể nhận `PaymentProcessor` abstraction; composition root chọn processor thích hợp.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `PaymentRequest` | Chứa số tiền và mã tham chiếu đơn hàng. |
| `IPaymentGateway` | Hợp đồng chung để authorize thanh toán. |
| `CreditCardGateway`, `PayPalGateway`, `BankTransferGateway` | Concrete products thực hiện authorize theo phương thức. |
| `PaymentProcessor` | Creator chứa quy trình xử lý chung và factory method `CreateGateway`. |
| `CreditCardPaymentProcessor`, `PayPalPaymentProcessor`, `BankTransferPaymentProcessor` | Concrete creators chọn gateway tương ứng. |
| `CheckoutApplication` | Client nghiệp vụ nhận `PaymentProcessor` abstraction và gọi luồng thanh toán. |
| `Program` | Composition root chọn processor và inject vào client. |

Concrete creator kế thừa creator. Creator trả về `IPaymentGateway`, vì vậy quy trình chung không phụ thuộc vào concrete gateway.

```mermaid
classDiagram
    class PaymentProcessor {
        +ProcessPayment(request)
        #CreateGateway()* IPaymentGateway
    }
    class CreditCardPaymentProcessor
    class PayPalPaymentProcessor
    class BankTransferPaymentProcessor
    class IPaymentGateway {
        <<interface>>
        +Authorize(request) string
    }
    class CreditCardGateway
    class PayPalGateway
    class BankTransferGateway
    class PaymentRequest
    class CheckoutApplication

    PaymentProcessor <|-- CreditCardPaymentProcessor
    PaymentProcessor <|-- PayPalPaymentProcessor
    PaymentProcessor <|-- BankTransferPaymentProcessor
    IPaymentGateway <|.. CreditCardGateway
    IPaymentGateway <|.. PayPalGateway
    IPaymentGateway <|.. BankTransferGateway
    PaymentProcessor ..> IPaymentGateway : creates and uses
    IPaymentGateway ..> PaymentRequest
    CheckoutApplication --> PaymentProcessor : uses abstraction
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` dùng `CheckoutService` và `switch` trên `PaymentMethod`. Cách này hợp lý khi số lựa chọn ít và ổn định. Khi số gateway tăng, service phải biết và gọi từng nhánh cụ thể, khiến thay đổi phương thức thanh toán phải sửa lớp điều phối.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` đưa xử lý chung vào `PaymentProcessor.ProcessPayment`. Mỗi concrete processor tạo một gateway và trả về qua `IPaymentGateway`. Chọn PayPal chỉ yêu cầu composition root dùng `PayPalPaymentProcessor`; logic xử lý không đổi.

**Khác biệt chính:** phiên bản đầu chọn gateway bằng điều kiện trong checkout; phiên bản sau đóng gói quyết định tạo product vào concrete creator. Thêm processor không buộc sửa luồng xử lý chung.

## 8. Execution Flow

1. `Program` chọn `PayPalPaymentProcessor`.
2. Gọi `ProcessPayment` với mã `ORD-2001` và số tiền `129.99`.
3. Creator gọi `CreateGateway` và nhận `PayPalGateway` dưới dạng `IPaymentGateway`.
4. Gateway authorize request và trả kết quả.

Chạy:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Kết quả dự kiến của phiên bản có pattern:

```text
Processing payment for ORD-2001.
PayPal gateway authorized USD 129.99.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** tách quy trình khỏi concrete product; dễ mở rộng processor; hỗ trợ OCP và DIP trong luồng xử lý.

**Đánh đổi:** thêm lớp creator cho mỗi product family; nếu chỉ có một lựa chọn ổn định, cấu trúc kế thừa này có thể dư thừa. Quyết định chọn concrete creator vẫn cần nằm ở composition root hoặc cấu hình ứng dụng.

## 10. When to Use

Dùng khi lớp cơ sở biết quy trình chung nhưng các biến thể cần tạo product khác nhau, như các processor thanh toán có cùng quy trình nhưng tích hợp gateway khác nhau.

## 11. When Not to Use

Không dùng chỉ để bọc một constructor đơn giản hoặc khi một `switch` nhỏ, ổn định dễ đọc hơn và không tạo coupling đáng kể.

## 12. Related Patterns

| Pattern | Khác biệt |
| --- | --- |
| Simple Factory | Một đối tượng tập trung chọn concrete type; đây thường là idiom, không phải GoF pattern. Factory Method dùng kế thừa và override method tạo. |
| Abstract Factory | Tạo một họ sản phẩm tương thích qua nhiều factory methods; Factory Method thường tạo một product qua một method. |
| Strategy | Chọn hành vi/thuật toán xử lý. Factory Method chọn cách tạo product; hai pattern có thể cùng dùng nhưng giải quyết vấn đề khác nhau. |

Đây là design pattern ở cấp class, không phải kiến trúc ứng dụng hay architectural style.

## 13. Interview Questions

**Factory Method giải quyết vấn đề gì?**  
Nó chuyển quyết định concrete product từ quy trình chung sang creator chuyên biệt.

**Khác Abstract Factory thế nào?**  
Factory Method tập trung một điểm tạo; Abstract Factory cung cấp nhiều method để tạo các sản phẩm liên quan.

**Client có hoàn toàn không biết concrete creator không?**  
Luồng nghiệp vụ có thể chỉ nhận abstraction. Composition root vẫn phải quyết định concrete creator bằng cấu hình, DI hoặc lựa chọn người dùng.

**SOLID nào liên quan?**  
OCP được hỗ trợ vì thêm concrete creator mà không sửa luồng chung; DIP thể hiện qua việc dùng `IPaymentGateway` thay vì concrete gateway.
