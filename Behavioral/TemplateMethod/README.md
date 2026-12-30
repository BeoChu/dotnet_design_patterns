# Template Method

## 1. Definition

Template Method là behavioral design pattern định nghĩa skeleton của thuật toán trong base class và cho subclass override một số bước mà không đổi thứ tự tổng thể.

## 2. Intent

Tái sử dụng workflow xử lý order chung trong khi cho phép order nội địa và quốc tế khác validation, payment hoặc shipping.

## 3. Problem

Các processor có workflow tương tự nhưng copy toàn bộ sequence sẽ gây duplication; một processor dễ bỏ bước hoặc chạy sai thứ tự.

## 4. Solution

`OrderProcessingTemplate.Process` giữ fixed sequence. Subclass cài bước abstract bắt buộc; base cung cấp default implementation cho inventory và notification, có thể override như hook khi cần.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `OrderProcessingTemplate` | Algorithm skeleton và hook/default step. |
| `StandardOrderProcessor` | Quy tắc validation, payment, domestic shipping. |
| `InternationalOrderProcessor` | Quy tắc order quốc tế và customs shipping. |
| `Program` | Chọn processor và chạy hai order. |

Validation/payment/shipping là abstract bắt buộc. `UpdateInventory` và `SendNotification` là virtual step có default behavior. Template method `Process` không virtual nên base kiểm soát trình tự.

```mermaid
classDiagram
    class OrderProcessingTemplate {
        <<abstract>>
        +Process(orderId)
        #ValidateOrder(orderId)*
        #ProcessPayment(orderId)*
        #UpdateInventory(orderId)
        #ArrangeShipping(orderId)*
        #SendNotification(orderId)
    }
    class StandardOrderProcessor
    class InternationalOrderProcessor
    OrderProcessingTemplate <|-- StandardOrderProcessor
    OrderProcessingTemplate <|-- InternationalOrderProcessor
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` có hai processor copy lại workflow. Với hai flow rất nhỏ, duplication có thể chấp nhận; khi sequence đổi, cần cập nhật và kiểm tra từng bản.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` base gọi các bước theo một thứ tự duy nhất. Subclass chỉ cung cấp khác biệt. Inventory và notification dùng implementation mặc định chung.

**Khác biệt:** duplicated sequence chuyển thành algorithm skeleton có extension points rõ ràng.

## 8. Execution Flow

1. Client gọi `Process` trên subclass.
2. Base chạy validation, payment, inventory, shipping, notification theo thứ tự.
3. Virtual dispatch chọn implementation của subclass cho abstract steps.
4. Hook chung chạy từ base nếu subclass không override.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của bản có pattern:

```text
Validating standard order ORD-4003.
Processing card payment.
Inventory updated.
Domestic shipping arranged.
Customer notified.
Validating international order ORD-4004.
Processing international payment.
Inventory updated.
Customs and international shipping arranged.
Customer notified.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** sequence nhất quán; giảm duplication; hook cho phép customization giới hạn; inversion of control qua virtual dispatch.

**Đánh đổi:** subclass bị ràng buộc base algorithm; thêm branch mới có thể làm hierarchy nặng; inheritance kém linh hoạt hơn composition.

## 10. When to Use

Dùng khi nhiều workflow có cùng sequence phần lớn, chỉ khác một số step ổn định.

## 11. When Not to Use

Không dùng nếu các workflow khác nhau nhiều hoặc step cần cấu hình/đổi độc lập lúc runtime; khi đó composition/Strategy hợp lý hơn.

## 12. Related Patterns

**Template Method vs Strategy:** Template Method dùng inheritance; base giữ sequence và subclass override step. Strategy dùng composition; context ủy quyền một thuật toán có thể thay lúc runtime. Flow Template Method cố định thứ tự trong base rồi virtual dispatch từng hook; Strategy gọi một algorithm object được chọn. Chọn Template Method cho pipeline order có sequence bắt buộc; chọn Strategy cho shipping calculation có thể hoán đổi. Về cấu trúc, subclass kế thừa template; context giữ strategy interface.

## 13. Interview Questions

**Template Method áp dụng Hollywood Principle ra sao?**  
Base class gọi subclass hook theo flow kiểm soát; subclass không tự điều khiển toàn algorithm.

**Hook khác abstract step thế nào?**  
Abstract step bắt buộc subclass cung cấp; hook có default behavior và là tùy chọn override.

**Đánh đổi lớn nhất là gì?**  
Subclass phụ thuộc thứ tự và cấu trúc base algorithm; thay đổi base có thể ảnh hưởng mọi subclass.
