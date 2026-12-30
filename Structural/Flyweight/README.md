# Flyweight

## 1. Definition

Flyweight là structural design pattern giảm số object bằng cách chia sẻ intrinsic state giống nhau giữa nhiều context và truyền extrinsic state từ bên ngoài.

## 2. Intent

Catalog có nhiều listing lặp brand/category/specification. Chia sẻ phần mô tả immutable để tránh tạo lại cùng dữ liệu cho mọi SKU.

## 3. Problem

Nếu mỗi listing giữ bản riêng của brand, category và specifications, 1000 dòng tạo 1000 object mô tả dù chỉ có hai model. Với dữ liệu lớn, phần lặp có thể chiếm bộ nhớ đáng kể.

## 4. Solution

`ProductDetailsFactory` cache `ProductDetails` theo model. `CatalogEntry` giữ extrinsic state riêng như ID, price và inventory, đồng thời trỏ đến intrinsic details được chia sẻ.

## 5. Structure

| Thành phần | Vai trò |
| --- | --- |
| `ProductDetails` | Immutable intrinsic state: brand, category, specification. |
| `CatalogEntry` | Extrinsic state riêng và reference đến shared details. |
| `ProductDetailsFactory` | Tra cứu/tạo flyweight và giữ pool dùng chung. |
| `Program` | Tạo 1000 entry thuộc hai model và in số object. |

Factory dùng model làm key. Hai entry có cùng model nhận cùng reference; giá, ID và tồn kho không bị chia sẻ.

```mermaid
classDiagram
    class ProductDetailsFactory {
        -Dictionary~string, ProductDetails~ _shared
        +Get(model) ProductDetails
        +CreatedCount int
    }
    class ProductDetails {
        +Brand string
        +Category string
        +Specifications string
    }
    class CatalogEntry {
        +Id string
        +Price decimal
        +Inventory int
        +Details ProductDetails
    }
    ProductDetailsFactory ..> ProductDetails : reuses
    CatalogEntry --> ProductDetails : shared intrinsic state
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` tạo một `CatalogEntry` riêng với full product details cho từng SKU. 1000 entry đồng nghĩa 1000 object giữ intrinsic fields.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` vẫn tạo 1000 entry, nhưng factory tạo hai `ProductDetails` cho hai model. `ReferenceEquals` xác nhận entry cùng model chia sẻ details.

**Khác biệt:** lượng entry không đổi; chỉ phần trạng thái lặp được chia sẻ. Đây là minh họa số object, không phải benchmark thời gian hay byte.

## 8. Execution Flow

1. Lặp tạo 1000 SKU, mỗi SKU chọn Keyboard hoặc Mouse.
2. Factory tìm model trong dictionary.
3. Cache miss tạo details; cache hit trả object có sẵn.
4. Mỗi entry lưu ID/price/inventory riêng và reference shared.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output không dùng pattern:

```text
Catalog entries: 1000
Product detail objects created: 1000
```

Output dùng pattern:

```text
Catalog entries: 1000
Shared product detail objects created: 2
First two entries share details: True
```

## 9. Advantages and Disadvantages

**Ưu điểm:** giảm số object/lưu trữ lặp khi intrinsic state có nhiều bản trùng; factory quản lý reuse tập trung.

**Đánh đổi:** cần phân tách intrinsic/extrinsic cẩn thận; factory/cache thêm complexity và lookup; chia sẻ mutable state gây lỗi lan truyền; với dataset nhỏ có thể không có lợi. Pattern không tự động làm mọi ứng dụng nhanh hơn.

## 10. When to Use

Dùng khi có rất nhiều object tương tự, phần state lặp lớn và có thể chia sẻ an toàn, ví dụ glyph, tile hoặc catalog metadata.

## 11. When Not to Use

Không dùng nếu object ít, intrinsic data nhỏ, dữ liệu cần mutable độc lập hoặc chi phí quản lý pool vượt phần tiết kiệm.

## 12. Related Patterns

| So sánh | Khác biệt |
| --- | --- |
| Flyweight vs Singleton | Flyweight thường có nhiều shared instance theo key; Singleton giới hạn một instance của một service/type. Flyweight pool giữ nhiều kiểu product details; config singleton giữ một configuration process-wide. |
| Flyweight vs Composite | Flyweight chia sẻ state giữa nhiều context; Composite gom object thành cây. Có thể dùng chung nhưng mục đích khác. |

Flyweight là design pattern, không phải chiến lược cache tổng quát hay architectural style.

## 13. Interview Questions

**Intrinsic và extrinsic state là gì?**  
Intrinsic ổn định và có thể chia sẻ; extrinsic thay đổi theo từng context và được truyền từ bên ngoài.

**Tại sao shared flyweight nên immutable?**  
Thay đổi một object dùng chung có thể ảnh hưởng nhiều listing; immutable tránh side effect đó.

**Flyweight luôn cải thiện performance không?**  
Không. Nó giảm allocation/memory trong workload phù hợp nhưng thêm lookup và quản lý object.
