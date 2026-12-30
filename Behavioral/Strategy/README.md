# Strategy

## 1. Definition

Strategy là behavioral design pattern đóng gói một nhóm thuật toán cùng abstraction để có thể thay thế lẫn nhau.

## 2. Intent

Chọn cách tính phí standard, express hoặc same-day cho parcel lúc chạy.

## 3. Problem

Một calculator có switch theo shipping method. Mỗi phương án mới cần sửa switch, và thuật toán phí nằm chung trong một class.

## 4. Solution

`IShippingStrategy` khai báo `CalculateCost`. Mỗi shipping class cài một thuật toán. `ShippingCostCalculator` giữ strategy hiện tại và có thể đổi nó khi runtime.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `IShippingStrategy` | Hợp đồng tính phí. |
| `StandardShipping`, `ExpressShipping`, `SameDayShipping` | Thuật toán phí độc lập. |
| `ShippingCostCalculator` | Context delegate phép tính tới strategy được chọn. |
| `Program` | Chọn/đổi strategy. |

Context biết abstraction; concrete strategies không biết context.

```mermaid
classDiagram
    class IShippingStrategy {
        <<interface>>
        +CalculateCost(weightKg) decimal
    }
    class StandardShipping
    class ExpressShipping
    class SameDayShipping
    class ShippingCostCalculator {
        -IShippingStrategy _strategy
        +SelectStrategy(strategy)
        +Calculate(weightKg) decimal
    }
    IShippingStrategy <|.. StandardShipping
    IShippingStrategy <|.. ExpressShipping
    IShippingStrategy <|.. SameDayShipping
    ShippingCostCalculator o--> IShippingStrategy : delegates
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` calculator chọn bằng string/switch. Với vài lựa chọn ổn định, đây ngắn gọn; nhưng mỗi thuật toán mới sửa calculator và string không có compile-time safety.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` khởi đầu bằng Standard rồi chọn Express tại runtime. Thuật toán Express trả phí USD 16.00 cho 2 kg.

**Khác biệt:** các algorithm có type riêng và context gọi interface thay vì switch.

## 8. Execution Flow

1. Tạo context với Standard strategy.
2. Chọn Express strategy.
3. Context gọi `CalculateCost(2)` trên strategy hiện tại.
4. Express trả base 12 + 2 × weight.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Express shipping: USD 16.00
```

## 9. Advantages and Disadvantages

**Ưu điểm:** thuật toán tách riêng; có thể đổi lúc chạy; OCP vì strategy mới không sửa context; test thuật toán độc lập.

**Đánh đổi:** nhiều class/interface; client phải chọn đúng strategy; strategy đơn giản có thể khiến pattern thừa.

## 10. When to Use

Dùng khi có nhiều cách thực hiện cùng một tác vụ và lựa chọn có thể đổi theo input/configuration.

## 11. When Not to Use

Không cần nếu chỉ có một thuật toán hoặc switch ngắn, ổn định dễ hiểu.

## 12. Related Patterns

**Strategy vs Command:** Strategy là thuật toán thay thế cho context và thường trả kết quả; Command là request object gửi tới receiver, có thể queue hoặc undo. Strategy flow là context gọi calculator hiện được chọn; Command flow là invoker gọi `Execute` rồi command chuyển yêu cầu tới receiver. Chọn Strategy cho shipping formula; Command cho add/remove cart operation.

**Strategy vs State:** Strategy được client chọn để đổi algorithm; State object thường quản lý state-dependent behavior và tự chuyển context. Cấu trúc đều dùng context và interface nhưng State classes thường biểu diễn các chế độ/lifecycle transition. Strategy flow đổi algorithm theo lựa chọn client; State flow đổi state sau operation hợp lệ. Chọn Strategy cho cách tính cước; State cho order lifecycle.

## 13. Interview Questions

**Strategy hỗ trợ OCP thế nào?**  
Thêm class strategy mới mà không sửa context đã phụ thuộc interface.

**Strategy khác method overload ra sao?**  
Strategy đóng gói thuật toán thành object có thể inject/chọn độc lập; overload chỉ cung cấp nhiều signature.

**Làm sao chọn strategy trong ứng dụng thật?**  
Có thể chọn theo request, user choice hoặc configuration; pattern không bắt buộc một cách chọn cụ thể.
