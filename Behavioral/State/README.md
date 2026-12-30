# State

## 1. Definition

State là behavioral design pattern chuyển hành vi phụ thuộc state sang các state object riêng; context ủy quyền operation cho state hiện tại.

## 2. Intent

Biểu diễn các luật vòng đời order bằng object Pending, Paid, Shipped, Delivered và Cancelled thay vì một cụm điều kiện lớn.

## 3. Problem

Order có thể pay, ship, deliver hoặc cancel tùy trạng thái. Khi thêm state và operation, các switch/if tập trung dễ bỏ sót tổ hợp và khó kiểm soát transition hợp lệ.

## 4. Solution

`Order` context giữ `IOrderState`. Mỗi state cho phép operation hợp lệ và chuyển context sang state tiếp theo; operation không hợp lệ được từ chối bởi state hiện tại.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `IOrderState` | Khai báo state-specific operations. |
| `OrderState` | Default rejection cho operation không hỗ trợ. |
| `PendingState`, `PaidState`, `ShippedState` | Cho phép transition cụ thể. |
| `DeliveredState`, `CancelledState` | Terminal states trong ví dụ. |
| `Order` | Context giữ state hiện tại và delegate operation. |

State transition gọi `Order.TransitionTo`; context không chứa switch trên status.

```mermaid
classDiagram
    class IOrderState {
        <<interface>>
        +Pay(order)
        +Ship(order)
        +Deliver(order)
        +Cancel(order)
    }
    class OrderState
    class PendingState
    class PaidState
    class ShippedState
    class DeliveredState
    class CancelledState
    class Order {
        -IOrderState _state
        +Pay()
        +Ship()
        +Deliver()
        +Cancel()
    }
    IOrderState <|.. OrderState
    OrderState <|-- PendingState
    OrderState <|-- PaidState
    OrderState <|-- ShippedState
    OrderState <|-- DeliveredState
    OrderState <|-- CancelledState
    Order o--> IOrderState : current state
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` dùng enum và điều kiện trong mỗi operation. Với state ít, cách này dễ hiểu; khi thêm rules, conditional checks dàn trải qua context.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` mỗi concrete state định nghĩa operation cho phép. Happy path Pending → Paid → Shipped → Delivered chạy; cancel sau Delivered bị từ chối.

**Khác biệt:** enum là dữ liệu trạng thái; State objects đóng gói hành vi và transition theo state.

## 8. Execution Flow

1. Order bắt đầu ở `PendingState`.
2. `Pay` được delegate sang Pending, chuyển sang Paid.
3. `Ship` chuyển Paid sang Shipped; `Deliver` chuyển sang Delivered.
4. `Cancel` delegate tới Delivered và bị từ chối.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Order paid.
Order shipped.
Order delivered.
Cannot cancel when Delivered.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** rules theo state tập trung; transition dễ đọc; context ít điều kiện; thêm state thường thêm class mới.

**Đánh đổi:** nhiều class cho state; transition graph phân tán giữa các class; với vài state và operation đơn giản, enum/if có thể rõ hơn.

## 10. When to Use

Dùng khi object có nhiều state với behavior/transition khác biệt và state machine thực sự ảnh hưởng các operation.

## 11. When Not to Use

Không dùng chỉ để bọc một enum nếu mọi state có cùng hành vi hoặc chỉ có một transition nhỏ.

## 12. Related Patterns

**State vs Strategy:** cả hai đặt behavior trong object có thể thay thế và context giữ reference. Strategy được client chọn để thay thuật toán; State thường đổi nội bộ theo transition và behavior đại diện chế độ hiện tại. Execution flow Strategy là client chọn shipping calculation rồi context delegate; flow State là client gọi `Pay`, PendingState đổi context sang PaidState, operation tiếp theo được delegate cho state mới. Chọn Strategy cho thuật toán interchangeable; State khi behavior phụ thuộc lifecycle state. Ví dụ shipping options là Strategy; order Pending/Paid/Shipped là State.

## 13. Interview Questions

**State hơn enum ở điểm nào?**  
State object chứa rules/behavior, không chỉ tên trạng thái; context delegate thay vì switch.

**Ai thay state hiện tại?**  
Thường concrete state yêu cầu context chuyển state sau một transition hợp lệ.

**State có thể là singleton không?**  
Có khi state không mang dữ liệu riêng; ví dụ tạo instance mới để giữ cách tổ chức đơn giản.
