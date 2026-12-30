# Prototype

## 1. Definition

Prototype là creational design pattern tạo object mới bằng cách sao chép một object mẫu đã tồn tại.

## 2. Intent

Cho phép khách hàng bắt đầu từ product configuration có sẵn rồi điều chỉnh bản sao, thay vì nhập lại toàn bộ dữ liệu cấu hình.

## 3. Problem

Một product template có nhiều thông tin như tên, giá và danh sách phụ kiện. Tạo từng cấu hình mới bằng tay lặp lại dữ liệu; copy nông còn có thể khiến danh sách mutable bị dùng chung giữa template và bản sao.

## 4. Solution

Product triển khai `IProductPrototype.Clone`. Clone tạo object mới và sao chép sâu collection mutable `Accessories`, trong khi dữ liệu scalar như string và decimal được copy theo giá trị/tham chiếu bất biến.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `IProductPrototype` | Khai báo thao tác clone, không buộc client biết cách copy nội bộ. |
| `ProductConfiguration` | Prototype cụ thể chứa cấu hình và tự tạo bản sao độc lập. |
| `Program` | Tạo template, clone rồi tùy chỉnh bản sao. |

Client gọi `Clone` trên prototype. Bản clone có cùng dữ liệu ban đầu nhưng collection accessories độc lập.

```mermaid
classDiagram
    class IProductPrototype {
        <<interface>>
        +Clone() IProductPrototype
    }
    class ProductConfiguration {
        +string Name
        +decimal Price
        +List~string~ Accessories
        +Clone() IProductPrototype
    }
    class Program

    IProductPrototype <|.. ProductConfiguration
    Program ..> IProductPrototype : clones
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` tạo cấu hình bản sao bằng constructor thủ công. Ví dụ truyền cùng `List<string>` của template, nên thêm phụ kiện vào bản sao cũng làm template đổi theo. Việc copy tay cũng cần cập nhật mỗi khi thêm field mới.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` gọi `template.Clone()`. `ProductConfiguration.Clone` tạo danh sách mới bằng collection expression, nên sửa danh sách bản sao không ảnh hưởng template.

**Khác biệt chính:** phiên bản đầu để client biết cách dựng bản sao và vô tình chia sẻ collection; phiên bản sau đóng gói logic clone trong prototype và copy sâu phần mutable.

## 8. Execution Flow

1. Tạo template `Starter Laptop` với `Charger` và `Sleeve`.
2. Gọi `Clone` để tạo cấu hình độc lập.
3. Đổi tên bản sao và thêm `Wireless Mouse`.
4. In cả hai cấu hình; template không có phụ kiện mới.

Chạy:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Kết quả dự kiến của bản có pattern:

```text
Template: Starter Laptop, USD 999.00, accessories: Charger, Sleeve
Copy: Starter Laptop - Student Bundle, USD 999.00, accessories: Charger, Sleeve, Wireless Mouse
```

## 9. Advantages and Disadvantages

**Ưu điểm:** tái sử dụng cấu hình có sẵn; giảm thao tác tạo lặp lại; che giấu chi tiết copy; dễ tạo biến thể từ template.

**Đánh đổi:** phải quyết định copy nông hay sâu; object graph phức tạp có thể khiến clone khó triển khai; clone có thể sao chép nhầm identity hoặc dữ liệu không nên nhân bản.

## 10. When to Use

Dùng khi cấu hình khởi tạo tốn công, có nhiều template, hoặc cần tạo nhiều biến thể gần giống nhau rồi tùy chỉnh.

## 11. When Not to Use

Không cần Prototype nếu object nhỏ và dễ tạo bằng constructor, hoặc nếu semantics của việc clone phức tạp/không rõ. Hãy xác định rõ identity, ownership và độ sâu copy.

## 12. Related Patterns

| Pattern | Khác biệt |
| --- | --- |
| Factory Method | Creator chọn và tạo product; Prototype tạo object bằng cách yêu cầu object mẫu tự clone. |
| Abstract Factory | Tạo các product mới theo family; Prototype sao chép một instance đã cấu hình. |
| Builder | Lắp ráp object mới từng bước; Prototype bắt đầu từ object có sẵn. |

Prototype là design pattern ở cấp object, không phải kiến trúc ứng dụng hay architectural style.

## 13. Interview Questions

**Shallow copy và deep copy khác gì?**  
Shallow copy tạo object ngoài mới nhưng giữ tham chiếu tới object con; deep copy cũng tạo bản sao độc lập cho các phần mutable cần tách.

**`ICloneable` có luôn được khuyến nghị không?**  
Không nhất thiết, vì interface không nói rõ shallow hay deep copy. Interface chuyên biệt như `IProductPrototype` có thể diễn tả semantics rõ hơn.

**Prototype phù hợp khi nào?**  
Khi có object mẫu đã cấu hình và việc tạo biến thể bằng copy đơn giản hơn dựng lại từ đầu.

**SOLID liên quan thế nào?**  
Clone logic nằm trong chính kiểu sở hữu dữ liệu; client phụ thuộc abstraction. Cần tránh để `Clone` sao chép trách nhiệm hoặc identity không phù hợp.
