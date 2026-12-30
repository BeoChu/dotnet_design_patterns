# Observer

Ví dụ dùng order chuyển trạng thái từ `Pending` sang `Confirmed` rồi `Shipped`. Customer, warehouse và shipping components đăng ký nhận thay đổi.

## Chạy ví dụ

Cần .NET 10 SDK. Mỗi implementation là console project độc lập:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

## 1. Definition

Observer là behavioral design pattern định nghĩa quan hệ one-to-many: khi subject đổi state, subject thông báo các observer đã đăng ký.

## 2. Intent

Cho phép order status publisher phát cập nhật tới nhiều bên quan tâm mà không cần biết concrete observer.

## 3. Problem

Nếu `OrderService` gọi trực tiếp customer, warehouse và shipping services, lớp quản lý trạng thái phải biết từng subscriber. Thêm hoặc bỏ một subscriber làm service thay đổi.

## 4. Solution

`OrderSubject` giữ observer abstraction, cung cấp subscribe/unsubscribe và thông báo snapshot danh sách sau khi status thay đổi. Concrete observers xử lý event theo trách nhiệm của mình.

## 5. Structure

| Thành phần | Trách nhiệm | Lý do |
| --- | --- | --- |
| `Order` và `OrderStatus` | Dữ liệu update được publish. | Mang order identity và state. |
| `IOrderObserver` | Hợp đồng nhận status update. | Subject chỉ phụ thuộc abstraction. |
| `OrderSubject` | Quản lý subscriptions và phát update. | Tách publisher khỏi subscribers cụ thể. |
| `CustomerNotificationObserver` | Báo khách status. | Phản ứng riêng của customer. |
| `WarehouseNotificationObserver` | Báo kho status. | Phản ứng riêng của warehouse. |
| `ShippingNotificationObserver` | Báo bộ phận giao hàng status. | Phản ứng riêng của shipping. |

Observers đăng ký vào subject; subject phát cùng một immutable `Order` record tới từng observer. Program bỏ đăng ký warehouse sau event Confirmed.

```mermaid
classDiagram
    class OrderSubject {
        -List~IOrderObserver~ _observers
        +Subscribe(observer)
        +Unsubscribe(observer)
        +ChangeStatus(order, newStatus)
    }
    class IOrderObserver {
        <<interface>>
        +OnOrderStatusChanged(order)
    }
    class CustomerNotificationObserver
    class WarehouseNotificationObserver
    class ShippingNotificationObserver
    class Order {
        +Id string
        +Status OrderStatus
    }
    OrderSubject o--> IOrderObserver : notifies
    IOrderObserver <|.. CustomerNotificationObserver
    IOrderObserver <|.. WarehouseNotificationObserver
    IOrderObserver <|.. ShippingNotificationObserver
    OrderSubject ..> Order : publishes
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` dùng cùng status changes nhưng `OrderService` gọi trực tiếp cả ba notification service. Cách này straightforward khi recipients ít, nhưng class phải sửa khi subscriber thêm/bỏ và không hỗ trợ subscription theo runtime.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` đăng ký ba observer. Sau khi notify Confirmed, warehouse unsubscribe; notify Shipped chỉ tới customer và shipping.

**Khác biệt:** các service được gọi cứng trong OrderService so với subscriber được đăng ký qua interface.

## 8. Execution Flow

1. Program tạo order và subject.
2. Customer, warehouse và shipping observers subscribe.
3. Subject đổi order sang Confirmed và notify ba observers.
4. Warehouse unsubscribe.
5. Subject đổi status sang Shipped và notify hai observers còn lại.

Output của bản có pattern:

```text
With Observer:
Order ORD-1001 changed to Confirmed.
[Customer] Order ORD-1001 is Confirmed.
[Warehouse] Order ORD-1001 status is Confirmed.
[Shipping] Order ORD-1001 status is Confirmed.
Order ORD-1001 changed to Shipped.
[Customer] Order ORD-1001 is Shipped.
[Shipping] Order ORD-1001 status is Shipped.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** publisher tách subscribers; subscription thay đổi lúc chạy; observer riêng lẻ hỗ trợ SRP và thêm observer mới không cần đổi subject (OCP).

**Đánh đổi:** thứ tự gọi là thứ tự đăng ký; exception có thể dừng notification loop; subscription cần hủy để quản lý lifetime. Ví dụ đồng bộ trong memory, không cung cấp retry hay durable delivery.

## 10. When to Use

Dùng khi một state change cần kích hoạt nhiều phản ứng độc lập, ví dụ order lifecycle, UI update hoặc in-process domain notification.

## 11. When Not to Use

Không cần nếu chỉ có một recipient cố định hoặc lời gọi trực tiếp dễ đọc hơn. Với process boundary/durable message, cần message broker hoặc event infrastructure riêng.

## 12. Related Patterns

**Observer vs Mediator:** Observer publisher phát thay đổi one-to-many cho subscribers; Mediator điều phối request/response giữa colleague. Observer structure là subject giữ danh sách observer; Mediator structure là colleague gửi tới mediator điều khiển workflow. Flow Observer phát broadcast; Mediator gọi các bước có thứ tự. Dùng Observer để báo order status cho customer/warehouse/shipping; dùng Mediator để orchestration payment, inventory và shipment.

**Classic Observer vs C# events/delegates:** classic pattern mô tả publisher/subscriber intent và thường dùng observer interface. C# `event`/delegate là language/runtime mechanism có thể hiện thực subscription kiểu observer; chẳng hạn publisher cung cấp `event Action<Order> StatusChanged`, subscriber dùng `publisher.StatusChanged += HandleStatusChanged`, rồi publisher gọi event khi status đổi. Event flow gọi registered delegates; interface version gọi `OnOrderStatusChanged` trên observer list. Event phù hợp callback notification đơn giản; observer interface hữu ích khi subscriber cần class/contract rõ hoặc nhiều callback method. Events không tự xác định business semantics, error policy, durable delivery hay ownership và không đồng nghĩa với message broker.

Observer cũng khác Publish–Subscribe: Pub/Sub thường đặt broker/channel trung gian và có thể vượt process; ví dụ này gọi observers trực tiếp trong cùng process.

## 13. Interview Questions

**Subject có cần biết concrete observers không?**  
Không. Subject chỉ dùng `IOrderObserver`.

**Unsubscribe có tác dụng gì?**  
Ngăn observer nhận những update tiếp theo và giúp quản lý reference/lifetime.

**C# event có phải Observer Pattern không?**  
Events/delegates có thể triển khai observer-style subscription; pattern là ý định/cấu trúc rộng hơn và không tự quyết định semantics giao nhận.
