# Chain of Responsibility

## 1. Definition

Chain of Responsibility là behavioral design pattern cho phép nhiều handler lần lượt xử lý một request. Mỗi handler có thể xử lý, từ chối hoặc chuyển request tới handler tiếp theo.

## 2. Intent

Tách người gửi order approval request khỏi các bước validate, payment verification, inventory và fraud detection.

## 3. Problem

Một service duy nhất phải giữ đúng thứ tự và chi tiết mọi bước kiểm tra. Thêm bước mới làm service trung tâm dài hơn và khó cấu hình pipeline riêng.

## 4. Solution

Mỗi handler tập trung vào một kiểm tra. Handler nhận request, dừng với rejection nếu không đạt hoặc gọi handler tiếp theo. Client nối các handler theo thứ tự cần thiết.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `OrderRequest` | Dữ liệu mà pipeline kiểm tra. |
| `OrderHandler` | Abstraction có `Handle`, tham chiếu handler kế tiếp và helper pass/reject. |
| `OrderValidationHandler` | Kiểm tra quantity. |
| `PaymentVerificationHandler` | Kiểm tra payment đã xác thực. |
| `InventoryCheckHandler` | Kiểm tra tồn kho đủ. |
| `FraudDetectionHandler` | Từ chối request có dấu hiệu fraud. |
| `Program` | Composition root cấu hình chain rồi gửi request. |

Các concrete handler kế thừa contract chung. `SetNext` cho phép đổi thứ tự hoặc bỏ handler mà không sửa nơi gửi request.

```mermaid
classDiagram
    class OrderHandler {
        <<abstract>>
        -OrderHandler _next
        +SetNext(next) OrderHandler
        +Handle(order)* bool
    }
    class OrderValidationHandler
    class PaymentVerificationHandler
    class InventoryCheckHandler
    class FraudDetectionHandler
    class OrderRequest
    OrderHandler <|-- OrderValidationHandler
    OrderHandler <|-- PaymentVerificationHandler
    OrderHandler <|-- InventoryCheckHandler
    OrderHandler <|-- FraudDetectionHandler
    OrderHandler o--> OrderHandler : next handler
    OrderHandler ..> OrderRequest : validates
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` gọi từng kiểm tra trong `OrderApprovalService`. Với pipeline cố định và rất ngắn, cách này dễ đọc. Khi các bước thay đổi theo workflow, lớp phải sửa và client không thể tái cấu hình pipeline.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` nối bốn handler. Request đạt điều kiện sẽ đi tiếp; handler đầu tiên gặp lỗi in lý do từ chối và trả `false`, không gọi phần còn lại.

**Khác biệt:** một service gọi toàn bộ bước cố định so với nhiều handler độc lập nối tiếp nhau.

## 8. Execution Flow

1. `Program` tạo và nối validation → payment → inventory → fraud.
2. Gửi `ORD-4001` vào handler đầu.
3. Mỗi handler kiểm tra điều kiện rồi gọi `Pass`.
4. Nếu request qua hết chain, handler cuối báo approved; nếu fail, chain dừng tại đó.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Validating order ORD-4001.
Order validation passed.
Payment verification passed.
Inventory check passed.
Fraud check passed.
Order approved.
Second request:
Validating order ORD-4002.
Order validation passed.
Payment verification passed.
Rejected: Insufficient inventory.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** sender không biết handler cụ thể; handler có thể thêm/bỏ/sắp xếp độc lập; mỗi bước tuân theo SRP.

**Đánh đổi:** request có thể không được handler nào xử lý nếu chain cấu hình sai; flow gián tiếp khó debug hơn; chain tuần tự không thay thế workflow engine cho process phức tạp.

## 10. When to Use

Dùng khi request cần qua pipeline kiểm tra hoặc nhiều handler tùy chọn, ví dụ validation, authorization và fraud checks.

## 11. When Not to Use

Không cần nếu chỉ có một handler hoặc thứ tự cứng, nhỏ và rõ ràng hơn khi gọi trực tiếp.

## 12. Related Patterns

**Chain of Responsibility vs Decorator:** cả hai có thể tạo chuỗi object cùng interface. Chain lần lượt đưa request qua các handler; handler có thể xử lý hoặc dừng. Decorator bọc component để cộng trách nhiệm và thường ủy quyền xuyên suốt. Chọn Chain cho pipeline validation có early rejection; chọn Decorator để thêm warranty vào order. Về cấu trúc, chain giữ liên kết `next`, còn decorator giữ component được bọc. Flow của Chain có thể dừng giữa chuỗi; Decorator thường đi qua lớp wrapper theo thứ tự bọc.

## 13. Interview Questions

**Ai quyết định handler xử lý request?**  
Mỗi handler tự quyết định có xử lý, từ chối hoặc chuyển tiếp dựa trên request.

**Chain phải gọi tới cuối không?**  
Không. Handler có thể dừng khi request được xử lý hoặc bị từ chối.

**SOLID nào liên quan?**  
SRP vì từng handler có một trách nhiệm; OCP vì có thể thêm handler mới và cấu hình chain mà không sửa sender.
