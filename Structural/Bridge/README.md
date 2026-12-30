# Bridge

## 1. Definition

Bridge là structural design pattern tách abstraction khỏi implementation để cả hai có thể thay đổi độc lập.

## 2. Intent

Tách nội dung notification (confirmation, shipping, payment alert) khỏi delivery channel (email, SMS, push).

## 3. Problem

Nếu tạo class cho từng cặp loại thông báo và kênh, ba loại thông báo nhân ba kênh tạo chín biến thể. Mỗi chiều mới lại làm số class tăng theo tích.

## 4. Solution

`OrderNotification` là abstraction giữ tham chiếu `INotificationChannel`. Subclass quyết định message; implementation channel quyết định cách gửi. Hai chiều nối bằng composition.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `OrderNotification` | Abstraction chung, format message và ủy quyền gửi. |
| `OrderConfirmation`, `ShippingUpdate`, `PaymentAlert` | Refined abstractions tạo nội dung thông báo. |
| `INotificationChannel` | Implementation interface cho thao tác giao nhận. |
| `EmailChannel`, `SmsChannel`, `PushNotificationChannel` | Concrete implementations. |

Thông báo chứa channel qua constructor. Thêm loại thông báo không cần sửa channel; thêm channel không cần sửa loại thông báo.

```mermaid
classDiagram
    class OrderNotification {
        <<abstract>>
        -INotificationChannel channel
        +Send(orderId)
        #CreateMessage(orderId)* string
    }
    class OrderConfirmation
    class ShippingUpdate
    class PaymentAlert
    class INotificationChannel {
        <<interface>>
        +Deliver(message)
    }
    class EmailChannel
    class SmsChannel
    class PushNotificationChannel
    OrderNotification <|-- OrderConfirmation
    OrderNotification <|-- ShippingUpdate
    OrderNotification <|-- PaymentAlert
    INotificationChannel <|.. EmailChannel
    INotificationChannel <|.. SmsChannel
    INotificationChannel <|.. PushNotificationChannel
    OrderNotification o--> INotificationChannel : delegates to
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` dùng một service với nhánh chọn message và channel. Cách này đơn giản lúc đầu nhưng hai chiều bị dồn vào cùng lớp; thêm biến thể kéo theo chỉnh sửa switch và dễ tạo ma trận điều kiện.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` ghép `ShippingUpdate` với `SmsChannel`, hoặc ghép type/channel khác tùy nhu cầu. Không cần class `ShippingUpdateSms` riêng.

**Khác biệt:** WithoutPattern xử lý hai biến thể bằng điều kiện tập trung; Bridge tạo hai hierarchy nhỏ kết nối bằng composition.

## 8. Execution Flow

1. Tạo notification type, ví dụ `ShippingUpdate`.
2. Truyền `SmsChannel` vào constructor abstraction.
3. `Send` tạo message cụ thể rồi ủy quyền `Deliver`.
4. Channel in ra phương thức gửi.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của bản có pattern:

```text
[Email] Order ORD-3002 is confirmed.
[SMS] Order ORD-3002 has shipped.
[Push] Payment issue for order ORD-3002.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** hai chiều mở rộng độc lập; tránh class explosion; abstraction không bị gắn với một implementation cụ thể; composition hỗ trợ DIP.

**Đánh đổi:** thêm abstraction và interface; không cần thiết nếu chỉ có một chiều biến thể hoặc không có thay đổi độc lập.

## 10. When to Use

Dùng khi có hai trục biến thể độc lập, mỗi trục có thể tăng riêng, như notification type và delivery channel hoặc báo cáo và định dạng xuất.

## 11. When Not to Use

Không dùng chỉ vì có interface và class triển khai. Nếu chỉ có một loại message và một kênh cố định, gọi trực tiếp đơn giản hơn.

## 12. Related Patterns

| So sánh | Khác biệt |
| --- | --- |
| Bridge vs Adapter | Bridge chủ động tách hai trục trước khi chúng phát triển. Adapter bọc API có sẵn để làm nó khớp target interface. Bridge cho phép ghép type/channel; Adapter chuyển `MakePayment` thành `Pay`. |
| Bridge vs Strategy | Strategy thay thuật toán có thể hoán đổi trong một abstraction; Bridge giữ hai hierarchy độc lập có thể mở rộng song song. Có thể trông giống nhau về composition nhưng mục đích khác. |

Bridge là design pattern, không phải architectural style.

## 13. Interview Questions

**Vì sao Bridge dùng composition?**  
Abstraction ủy quyền hành vi cho implementation, nên hai chiều thay đổi mà không cần subclass cho mọi cặp.

**Khi nào có class explosion?**  
Khi nhiều chiều biến thể được mã hóa bằng một class cho từng tổ hợp.

**SOLID nào liên quan?**  
DIP qua `INotificationChannel`; OCP vì có thể thêm channel hoặc notification mới qua class mới.
