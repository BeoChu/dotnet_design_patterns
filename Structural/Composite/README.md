# Composite

## 1. Definition

Composite là structural design pattern tổ chức object thành cây và cho client dùng cùng một abstraction để thao tác với leaf hoặc nhóm object.

## 2. Intent

Cho phép catalog hiển thị và tính giá cho một sản phẩm hoặc category lồng nhau theo cách thống nhất.

## 3. Problem

Category có thể chứa sản phẩm và category con. Nếu client phải kiểm tra từng loại, mọi thao tác như display hoặc tính tổng cần nhánh riêng và đệ quy thủ công.

## 4. Solution

`ICatalogComponent` khai báo `GetTotalPrice` và `Display`. `Product` là leaf; `ProductCategory` là composite chứa `ICatalogComponent` và thực hiện operation đệ quy.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `ICatalogComponent` | Abstraction chung cho leaf và composite. |
| `Product` | Leaf giữ giá, không có child. |
| `ProductCategory` | Composite chứa product/category con và tổng hợp operation. |
| `Program` | Lắp cây catalog và gọi operation trên root. |

Quan hệ `ProductCategory` → `ICatalogComponent` cho phép category chứa cả sản phẩm lẫn category. Client gọi operation trên root mà không cần phân biệt node.

```mermaid
classDiagram
    class ICatalogComponent {
        <<interface>>
        +GetTotalPrice() decimal
        +Display(indent)
    }
    class Product
    class ProductCategory {
        -List~ICatalogComponent~ _children
        +Add(component)
        +Remove(component)
        +GetTotalPrice() decimal
        +Display(indent)
    }
    ICatalogComponent <|.. Product
    ICatalogComponent <|.. ProductCategory
    ProductCategory o--> ICatalogComponent : contains many
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` có category giữ hai collection tách nhau: product và subcategory. Category vẫn phải tự xử lý từng collection trong display và total. Client không thể gọi một operation thống nhất lên product leaf.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` dùng chung `ICatalogComponent`. `ProductCategory` duyệt child interface và đệ quy qua cùng operation. Cây có thể lồng nhiều cấp.

**Khác biệt:** Composite đưa operation xuống abstraction chung; code trước cần hiểu cấu trúc hai collection khác nhau.

## 8. Execution Flow

1. Tạo root `Catalog`.
2. Tạo category `Computers`, thêm `Keyboard` vào đó.
3. Thêm Computers và `Mouse` vào root.
4. `Display` in node; mỗi category tính giá bằng cách cộng child recursively.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của bản có pattern:

```text
Catalog (USD 105.00)
  Computers (USD 80.00)
    Keyboard (USD 80.00)
  Mouse (USD 25.00)
```

## 9. Advantages and Disadvantages

**Ưu điểm:** client xử lý leaf/group đồng nhất; cây có thể lồng sâu; thêm leaf hoặc composite mới qua abstraction (OCP).

**Đánh đổi:** interface chung đôi khi buộc leaf/composite hỗ trợ operation không phù hợp; cần ngăn chu trình nếu cây được chỉnh sửa phức tạp; tổng giá duyệt toàn bộ cây mỗi lần.

## 10. When to Use

Dùng khi dữ liệu có cấu trúc cây và client cần áp dụng operation lên node hoặc toàn nhóm, như catalog, menu, thư mục hoặc cấu trúc tổ chức.

## 11. When Not to Use

Không dùng nếu quan hệ luôn phẳng hoặc leaf và group có hành vi quá khác nhau để chia sẻ abstraction hợp lý.

## 12. Related Patterns

| So sánh | Khác biệt |
| --- | --- |
| Composite vs Decorator | Composite chứa nhiều child để biểu diễn nhóm/cây; Decorator bọc một component để thêm trách nhiệm. Cả hai có thể dùng cùng interface. Chọn Composite cho category nhiều sản phẩm; Decorator cho order có gói quà. |
| Composite vs Iterator | Composite biểu diễn cấu trúc cây và operation; Iterator cung cấp cách duyệt collection mà không lộ biểu diễn. Có thể kết hợp nhưng giải quyết mục đích khác. |

Composite là design pattern, không phải kiến trúc ứng dụng.

## 13. Interview Questions

**Leaf và Composite khác nhau thế nào?**  
Leaf thực hiện operation trên dữ liệu riêng; Composite lưu child và tổng hợp/ủy quyền operation.

**Vì sao client có thể xử lý đồng nhất?**  
Cả leaf và composite triển khai cùng component abstraction.

**Điểm đánh đổi thường gặp?**  
Một interface chung có thể làm API rộng; cấu trúc cây cần quản lý vòng lặp và chi phí duyệt.
