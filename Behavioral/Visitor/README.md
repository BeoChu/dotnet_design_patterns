# Visitor

## 1. Definition

Visitor là behavioral design pattern tách operation khỏi object structure bằng cách đưa operation vào visitor có method riêng cho từng concrete element.

## 2. Intent

Thêm tính giá, tạo report và tính tax cho physical, digital và subscription product mà không nhét tất cả operation vào product classes.

## 3. Problem

Product types cần nhiều operation. Nếu operation nằm trong product, class phình theo từng feature; nếu dùng type switch bên ngoài, mỗi operation lặp lại switch và dễ quên type mới.

## 4. Solution

Mỗi `IProduct` có `Accept(IProductVisitor)`. Concrete product gọi `visitor.Visit(this)` với đúng concrete type; visitor triển khai overload cho từng product type. Cơ chế này tạo double dispatch.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `IProduct` | Element abstraction, khai báo `Accept`. |
| `PhysicalProduct`, `DigitalProduct`, `SubscriptionProduct` | Concrete elements, dispatch tới overload tương ứng. |
| `IProductVisitor` | Khai báo operation cho mọi concrete product type. |
| `ProductPriceCalculator`, `ProductReportGenerator`, `ProductTaxCalculator` | Concrete visitors chứa từng operation. |
| `Program` | Gửi mỗi visitor qua product collection. |

`Accept` chọn visitor overload dựa trên concrete product. Visitor object có thể chọn operation; concrete product không cần biết operation implementation.

```mermaid
classDiagram
    class IProduct {
        <<interface>>
        +Accept(visitor)
    }
    class PhysicalProduct
    class DigitalProduct
    class SubscriptionProduct
    class IProductVisitor {
        <<interface>>
        +Visit(physical)
        +Visit(digital)
        +Visit(subscription)
    }
    class ProductPriceCalculator
    class ProductReportGenerator
    class ProductTaxCalculator
    IProduct <|.. PhysicalProduct
    IProduct <|.. DigitalProduct
    IProduct <|.. SubscriptionProduct
    IProductVisitor <|.. ProductPriceCalculator
    IProductVisitor <|.. ProductReportGenerator
    IProductVisitor <|.. ProductTaxCalculator
    IProduct ..> IProductVisitor : accepts
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` dùng switch pattern matching trong `ProductOperations`. Đây là lựa chọn hợp lý với ít type/operation; khi thêm operation, phải cập nhật switch ở nơi tương ứng và tránh bỏ sót type.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` có 3 visitors độc lập. Mỗi element implement `Accept`; calculator và report được áp dụng qua cùng product collection.

**Khác biệt:** operation được tổ chức theo visitor type thay vì switch theo product type trong mỗi service.

## 8. Execution Flow

1. Program tạo ba concrete products.
2. Mỗi product nhận `Accept(report)` và gọi overload `Visit(PhysicalProduct)` hoặc overload đúng type.
3. Product collection được duyệt tiếp với price visitor và tax visitor.
4. Visitor cộng kết quả/hiển thị report theo dữ liệu concrete type.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của bản có pattern:

```text
Keyboard: physical, 1.2 kg
Design Guide: digital, 0.5 GB
Premium Plan: subscription, 1 months
Catalog total: USD 130.00
Tax total: USD 11.40
```

## 9. Advantages and Disadvantages

**Ưu điểm:** thêm operation mới bằng visitor mới; operation liên quan được gom; product structure không chứa báo cáo/tax logic.

**Đánh đổi:** thêm concrete product type buộc sửa visitor interface và mọi visitor; double dispatch cần `Accept`; pattern kém phù hợp khi element types thay đổi thường xuyên.

## 10. When to Use

Dùng khi element type tương đối ổn định nhưng cần nhiều operation khác nhau trên chúng, như báo cáo hoặc export nhiều định dạng.

## 11. When Not to Use

Không dùng khi product types thay đổi liên tục hoặc operation đơn giản đến mức method trực tiếp rõ hơn.

## 12. Related Patterns

**Visitor vs Strategy:** cả hai đóng gói behavior trong object riêng. Strategy chọn một thuật toán để context dùng cho một tác vụ; Visitor chạy operation trên nhiều concrete element type và cần method dispatch theo element. Cấu trúc Visitor có `Accept` cùng overload `Visit`; Strategy chỉ cần context → strategy interface. Flow Visitor là element gọi `Accept`, sau đó concrete element dispatch sang overload `Visit` tương ứng; Strategy context gọi algorithm đã chọn. Chọn Visitor cho nhiều report trên loại product ổn định; chọn Strategy cho chọn cách tính shipping.

## 13. Interview Questions

**Double dispatch nghĩa là gì?**  
Operation được chọn dựa trên concrete element và concrete visitor: element gọi `Accept`, rồi overload `Visit(this)` chọn method tương ứng.

**Trade-off khi thêm product type?**  
Phải thêm overload vào visitor interface và cập nhật mọi concrete visitor.

**Tại sao không chỉ đặt method vào visitor class?**  
`Accept` cho phép concrete element dispatch đúng type mà không cần external type switch; chính cơ chế đó hỗ trợ double dispatch.
