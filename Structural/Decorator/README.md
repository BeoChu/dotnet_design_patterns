# Decorator

## 1. Definition

Decorator là structural design pattern gắn thêm trách nhiệm cho object bằng cách bọc nó trong object khác có cùng interface.

## 2. Intent

Cho phép khách hàng thêm gift wrapping, extended warranty và express delivery cho đơn hàng theo tổ hợp lựa chọn lúc chạy.

## 3. Problem

Nếu mỗi tổ hợp option là một subclass (ví dụ wrapped-and-warranty-and-express), số lớp tăng nhanh. Các boolean trong một service cũng khiến mỗi option mới sửa logic giá trung tâm.

## 4. Solution

`IOrder` là component contract. Decorator giữ một `IOrder`, gọi operation của nó rồi cộng giá/thêm mô tả. Các wrapper có thể xếp lồng nhau tùy chọn.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `IOrder` | Component interface dùng chung. |
| `BasicOrder` | Concrete component với giá nền. |
| `OrderDecorator` | Base decorator giữ component được bọc. |
| `GiftWrapping`, `ExtendedWarranty`, `ExpressDelivery` | Concrete decorators bổ sung chi phí và mô tả. |
| `Program` | Chọn và lồng decorator lúc chạy. |

Mỗi decorator vừa là `IOrder`, vừa giữ một `IOrder` khác. Quan hệ recursive này cho phép nhiều lớp wrapper.

```mermaid
classDiagram
    class IOrder {
        <<interface>>
        +GetPrice() decimal
        +GetDescription() string
    }
    class BasicOrder
    class OrderDecorator {
        <<abstract>>
        -IOrder order
    }
    class GiftWrapping
    class ExtendedWarranty
    class ExpressDelivery
    IOrder <|.. BasicOrder
    IOrder <|.. OrderDecorator
    OrderDecorator <|-- GiftWrapping
    OrderDecorator <|-- ExtendedWarranty
    OrderDecorator <|-- ExpressDelivery
    OrderDecorator o--> IOrder : wraps
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` dùng ba boolean và một phép tính tổng. Đây là lựa chọn hợp lý khi option rất ít và ổn định. Khi thêm hành vi mới, `Calculate` phải đổi; boolean call site cũng cần đọc kỹ để hiểu cấu hình.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` tạo `BasicOrder(100)`, bọc bằng `GiftWrapping` rồi `ExtendedWarranty`. Tổng 125; thêm express delivery chỉ cần bọc thêm `ExpressDelivery`.

**Khác biệt:** options là object có thể kết hợp thay vì nhánh trong lớp tính giá gốc.

## 8. Execution Flow

1. `BasicOrder` cung cấp giá 100.
2. `GiftWrapping` thêm 5 và cập nhật mô tả.
3. `ExtendedWarranty` nhận decorator trước làm component, thêm 20.
4. Client gọi `GetPrice` qua wrapper ngoài; lời gọi lần lượt đi xuống component.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của bản có pattern:

```text
Basic order, gift wrapping, extended warranty: USD 125.00
```

## 9. Advantages and Disadvantages

**Ưu điểm:** thêm feature động; phối hợp nhiều option; tuân thủ OCP mà không sửa component; composition thay cho subclass cho từng tổ hợp.

**Đánh đổi:** nhiều wrapper nhỏ; thứ tự bọc có thể ảnh hưởng kết quả; debug stack wrapper sâu khó hơn.

## 10. When to Use

Dùng khi cần thêm option độc lập lúc chạy và các option có thể kết hợp, như dịch vụ bổ sung, stream processing hoặc middleware-like behavior.

## 11. When Not to Use

Không dùng khi chỉ có một biến thể cố định hoặc wrapper làm API khó theo dõi hơn một cấu hình đơn giản.

## 12. Related Patterns

| So sánh | Khác biệt |
| --- | --- |
| Decorator vs Proxy | Cả hai giữ object cùng interface. Decorator thêm trách nhiệm và thường được client chọn/kết hợp; Proxy kiểm soát truy cập/lifecycle tới subject, như lazy loading ảnh. |
| Decorator vs Adapter | Decorator giữ interface component; Adapter chuyển interface để client tương thích. |
| Decorator vs Composite | Decorator bọc một component và thêm hành vi; Composite chứa nhiều component thành cây. |
| Decorator vs inheritance | Inheritance định nghĩa behavior tĩnh trong subclass; Decorator kết hợp behavior linh hoạt lúc chạy. |

Decorator là design pattern, không phải architectural style.

## 13. Interview Questions

**Decorator tuân thủ OCP ra sao?**  
Thêm feature mới bằng decorator mới mà không sửa component hiện có.

**Có thể thay bằng inheritance không?**  
Subclass phù hợp với biến thể cố định; decorator linh hoạt hơn khi nhiều feature cần kết hợp lúc chạy.

**Thứ tự wrapper quan trọng không?**  
Có thể. Nếu decorator biến đổi output/giá trị, thứ tự bọc quyết định thứ tự áp dụng.
