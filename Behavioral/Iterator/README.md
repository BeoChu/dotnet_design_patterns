# Iterator

## 1. Definition

Iterator là behavioral design pattern cung cấp cách duyệt các phần tử tuần tự mà không để client phụ thuộc cách collection lưu dữ liệu.

## 2. Intent

Cho client duyệt product catalog bằng `foreach` mà không truy cập list nội bộ hoặc index.

## 3. Problem

Nếu client cần biết collection lưu bằng list, array hay cấu trúc khác, thay đổi storage sẽ buộc thay đổi client. Nhiều client cũng có thể lặp lại logic index và boundary.

## 4. Solution

`ProductCatalog` giữ list private và triển khai `IEnumerable<Product>`. `GetEnumerator` dùng iterator block `yield return`; compiler tạo `IEnumerator<Product>` để `foreach` dùng.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `Product` | Phần tử được duyệt. |
| `ProductCatalog` | Aggregate giữ storage nội bộ và cung cấp enumerator. |
| `IEnumerable<Product>` | Contract tạo iterator. |
| `IEnumerator<Product>` | Theo dõi vị trí và trả phần tử kế tiếp; được C# compiler/`foreach` sử dụng. |
| `Program` | Duyệt aggregate bằng `foreach`. |

Aggregate không lộ `_products`. Client chỉ phụ thuộc abstraction enumerable.

```mermaid
classDiagram
    class IEnumerable~Product~ {
        <<interface>>
        +GetEnumerator()
    }
    class ProductCatalog {
        -List~Product~ _products
        +Add(product)
        +GetEnumerator()
    }
    class IEnumerator~Product~ {
        <<interface>>
        +MoveNext()
        +Current Product
    }
    class Product
    ProductCatalog ..|> IEnumerable~Product~
    IEnumerable~Product~ ..> IEnumerator~Product~ : creates
    ProductCatalog o--> Product : stores
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` giữ `List<Product>` ngay trong client và duyệt bằng index. Cách này ngắn cho ví dụ nhỏ nhưng làm lộ storage và buộc client biết count/index.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` đóng gói list trong `ProductCatalog`, cung cấp `IEnumerable<Product>` và duyệt bằng foreach.

**Khác biệt:** traversal contract tách khỏi storage. Trong .NET, phần lớn trường hợp nên dùng `IEnumerable<T>`/`IEnumerator<T>` có sẵn thay vì tự viết iterator class.

## 8. Execution Flow

1. Thêm product vào catalog.
2. `foreach` gọi `GetEnumerator`.
3. Enumerator lần lượt yield Keyboard và Mouse.
4. Client chỉ nhận mỗi `Product`, không truy cập list nội bộ.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Keyboard: USD 80.00
Mouse: USD 25.00
```

## 9. Advantages and Disadvantages

**Ưu điểm:** ẩn representation; traversal thống nhất; hỗ trợ nhiều kiểu collection và lazy sequence.

**Đánh đổi:** iterator có state/lifecycle; sửa collection trong lúc duyệt có thể lỗi; custom iterator class không cần thiết nếu `yield` hoặc collection chuẩn đáp ứng.

## 10. When to Use

Dùng khi muốn traversal tách khỏi collection hoặc cần lazy/custom traversal order.

## 11. When Not to Use

Không tự xây iterator abstraction riêng nếu collection đã triển khai `IEnumerable<T>` và cách duyệt chuẩn là đủ.

## 12. Related Patterns

**Iterator vs `IEnumerable`/`IEnumerator`:** GoF Iterator mô tả intent và vai trò Aggregate/Iterator. .NET cung cấp sẵn các interface, `foreach`, và iterator block `yield`; cấu trúc ở đây dùng chính cơ chế .NET để hiện thực intent. `IEnumerable<T>` tạo traversal; `IEnumerator<T>` giữ cursor. Tự implement `IEnumerator<T>` chỉ đáng cân nhắc khi semantics đặc biệt cần thiết. Ví dụ catalog ẩn list nhưng vẫn dùng foreach; chọn custom enumerator khi cần traversal đặc thù như phân trang hoặc đọc streaming.

## 13. Interview Questions

**Khác nhau giữa `IEnumerable<T>` và `IEnumerator<T>`?**  
Enumerable tạo enumerator; enumerator giữ vị trí hiện tại và di chuyển qua phần tử.

**`yield return` làm gì?**  
Compiler tạo state machine triển khai enumerator, thường giúp viết traversal lazy rõ ràng.

**Iterator có cần copy collection không?**  
Không mặc định. Enumerator có thể duyệt storage trực tiếp; semantics khi collection bị sửa cần được xác định.
