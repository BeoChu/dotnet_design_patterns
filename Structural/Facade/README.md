# Facade

## 1. Definition

Facade là structural design pattern cung cấp một interface đơn giản cho một subsystem gồm nhiều thành phần.

## 2. Intent

Cho client checkout một thao tác checkout rõ ràng thay vì phải tự điều phối inventory, payment, shipping và notification.

## 3. Problem

Client cần gọi reserve inventory, charge payment, tạo shipment rồi gửi confirmation đúng thứ tự. Client nắm quá nhiều chi tiết và dễ bỏ sót bước hoặc sắp xếp sai.

## 4. Solution

`CheckoutFacade.Checkout` gọi các service theo trình tự nghiệp vụ. Subsystem vẫn là các class riêng và có thể được gọi trực tiếp khi một use case cần tương tác chi tiết.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `InventoryService` | Reserve SKU và quantity. |
| `PaymentService` | Charge đơn hàng. |
| `ShippingService` | Tạo shipment. |
| `NotificationService` | Gửi confirmation. |
| `CheckoutFacade` | Điều phối workflow checkout đơn giản. |
| `Program` | Client gọi facade một lần. |

Facade phụ thuộc subsystem; subsystem không phụ thuộc facade. Facade không khóa hay thay thế API trực tiếp của subsystem.

```mermaid
classDiagram
    class CheckoutFacade {
        +Checkout(orderId, sku, quantity, amount) bool
    }
    class InventoryService
    class PaymentService
    class ShippingService
    class NotificationService
    class Program
    Program --> CheckoutFacade : calls
    CheckoutFacade --> InventoryService
    CheckoutFacade --> PaymentService
    CheckoutFacade --> ShippingService
    CheckoutFacade --> NotificationService
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` client tạo và điều phối bốn subsystem. Điều đó vẫn có thể cần ở workflow đặc biệt, nhưng lặp lại trong nhiều client làm coupling và duplication tăng.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` client gọi `CheckoutFacade.Checkout`. Facade giữ sequence và chỉ tiếp tục shipping/notification nếu reserve và charge thành công.

**Khác biệt:** orchestration được tập trung trong một entry point; subsystem vẫn tách biệt.

## 8. Execution Flow

1. Client gọi checkout với order, SKU, quantity và amount.
2. Facade reserve inventory.
3. Nếu thành công, facade charge payment.
4. Tiếp theo tạo shipment rồi gửi confirmation.
5. Trả `true`; nếu reserve hoặc payment thất bại, dừng và trả `false`.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Reserved 2 x MOUSE-01.
Charged USD 50.00 for ORD-3003.
Shipment created for ORD-3003.
Confirmation sent for ORD-3003 (SHIP-1).
```

## 9. Advantages and Disadvantages

**Ưu điểm:** API client đơn giản; giảm coupling với nhiều subsystem; workflow được định vị rõ.

**Đánh đổi:** facade có thể phình thành lớp god object nếu gom quá nhiều use case; nó không thay thế transaction, compensation hay distributed workflow.

## 10. When to Use

Dùng khi nhiều client lặp lại cùng workflow hoặc subsystem có API phức tạp cần một entry point thân thiện.

## 11. When Not to Use

Không cần facade nếu client chỉ gọi một subsystem đơn giản hoặc abstraction mới che mất thao tác chi tiết cần thiết.

## 12. Related Patterns

| So sánh | Khác biệt |
| --- | --- |
| Facade vs Adapter | Facade đơn giản hóa và điều phối nhiều interface; Adapter chuyển một interface thành interface client mong đợi. Chọn facade cho checkout workflow; adapter cho SDK payment lệch interface. |
| Facade vs Mediator | Facade thường cho client một entry point hướng subsystem; Mediator điều phối tương tác ngang giữa các colleague. |
| Facade và access trực tiếp | Facade không nhất thiết encapsulate toàn bộ subsystem; code cần khả năng đặc biệt vẫn có thể gọi service trực tiếp. |

Facade là design pattern cấu trúc, không phải kiến trúc nhiều tầng.

## 13. Interview Questions

**Facade có bắt buộc che subsystem không?**  
Không. Nó cung cấp đường đi đơn giản cho use case phổ biến; API subsystem vẫn có thể dùng trực tiếp.

**Facade có xử lý transaction không?**  
Không tự động. Transaction, retry hay compensation cần thiết kế riêng.

**SOLID nào được hỗ trợ?**  
SRP cho client vì orchestration được chuyển khỏi client; cần giữ facade gọn để không tạo god object.
