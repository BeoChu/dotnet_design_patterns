# Mediator

## 1. Definition

Mediator là behavioral design pattern gom giao tiếp giữa các component vào một đối tượng trung gian, giảm tham chiếu trực tiếp giữa chúng.

## 2. Intent

Điều phối quy trình order qua payment, inventory, shipping và notification mà không để các service gọi lẫn nhau.

## 3. Problem

Workflow có nhiều bước phụ thuộc thứ tự. Nếu component gọi trực tiếp lẫn nhau, thay đổi một service có thể kéo theo nhiều service khác và tạo dependency graph khó hiểu.

## 4. Solution

`OrderMediator` biết các service subsystem và phối hợp chúng. `OrderService` gọi mediator abstraction để bắt đầu quy trình; subsystem không giữ reference trực tiếp tới subsystem khác.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `IOrderMediator` | Contract cho thao tác đặt order. |
| `OrderMediator` | Điều phối charge, reserve, shipping và notification theo sequence. |
| `PaymentService`, `InventoryService`, `ShippingService`, `NotificationService` | Component thực hiện từng tác vụ chuyên biệt. |
| `OrderService` | Colleague/client khởi tạo workflow qua mediator. |

Mediator biết subsystem; component không cần biết nhau. Mediator chỉ chứa một workflow nhỏ trong ví dụ, không nên trở thành nơi chứa toàn bộ business logic ứng dụng.

```mermaid
classDiagram
    class IOrderMediator {
        <<interface>>
        +PlaceOrder(orderId) bool
    }
    class OrderMediator
    class OrderService
    class PaymentService
    class InventoryService
    class ShippingService
    class NotificationService
    IOrderMediator <|.. OrderMediator
    OrderService --> IOrderMediator : sends request
    OrderMediator --> PaymentService
    OrderMediator --> InventoryService
    OrderMediator --> ShippingService
    OrderMediator --> NotificationService
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` `OrderService` giữ và gọi bốn dependency. Đây có thể phù hợp cho một workflow duy nhất; khi nhiều colleague cần phối hợp lẫn nhau, dependency direct dễ lan rộng.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` `OrderService` chỉ giữ `IOrderMediator`. `OrderMediator` phối hợp cùng service calls, giữ business component nhỏ và không kết nối trực tiếp với nhau.

**Khác biệt:** nơi khởi động workflow không còn biết subsystem sequence; mediator làm trung gian điều phối.

## 8. Execution Flow

1. `OrderService` gọi `PlaceOrder` trên mediator.
2. Mediator charge payment; nếu fail thì dừng.
3. Mediator reserve inventory; nếu fail thì dừng.
4. Mediator yêu cầu shipping tạo shipment và notification báo khách.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Payment charged for ORD-4002.
Inventory reserved for ORD-4002.
Shipment arranged for ORD-4002.
Customer notified for ORD-4002.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** giảm many-to-many dependencies; thay đổi workflow tập trung; component dễ tái dùng/test riêng.

**Đánh đổi:** mediator có thể thành God Object; luồng gián tiếp khó trace; cần giữ mediator theo một workflow/domain boundary hợp lý.

## 10. When to Use

Dùng khi nhiều component giao tiếp qua quy tắc phối hợp phức tạp hoặc thay đổi thường xuyên.

## 11. When Not to Use

Không cần nếu chỉ có một service gọi tuần tự vài dependency và abstraction mediator không giảm coupling thực tế.

## 12. Related Patterns

**Mediator vs Observer:** Mediator chủ động điều phối nhiều colleague và thường biết các component cụ thể; Observer phát thay đổi từ publisher tới subscribers độc lập, không điều phối workflow. Cấu trúc Mediator có quan hệ colleague↔mediator; Observer có subject→observer list. Flow Mediator là request đi vào và mediator gọi các bước theo thứ tự; Observer là subject phát thông báo tới người đăng ký. Chọn Mediator cho checkout sequence; Observer cho nhiều bên nhận order status event.

**Mediator Pattern và MediatR:** Mediator là pattern/ý tưởng thiết kế. MediatR là thư viện .NET phổ biến triển khai kiểu gửi request/notification qua mediator abstraction cùng pipeline behaviors; thư viện không đồng nghĩa với pattern và không bắt buộc để áp dụng pattern. Ví dụ này dùng C# thuần vì một workflow nhỏ không cần framework.

## 13. Interview Questions

**Mediator làm giảm coupling thế nào?**  
Colleague gửi yêu cầu tới mediator thay vì giữ reference và gọi các colleague khác.

**Mediator khác Observer ra sao?**  
Mediator điều phối tương tác; Observer phát thông báo one-to-many.

**MediatR có phải pattern không?**  
Không. Đó là thư viện/framework hỗ trợ cách tổ chức mediator-style request và notification trong .NET.
