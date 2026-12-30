# Singleton

## 1. Definition

Singleton là creational design pattern giới hạn một class có một instance trong phạm vi process và cung cấp điểm truy cập chung tới instance đó.

## 2. Intent

Ví dụ dùng application configuration bất biến dùng chung cho checkout và inventory. `Lazy<T>` khởi tạo instance khi được truy cập lần đầu và bảo đảm khởi tạo an toàn giữa các threads.

## 3. Problem

Nếu mỗi service tự tạo configuration riêng, chúng có thể đọc hoặc giữ giá trị khác nhau, làm hành vi ứng dụng không nhất quán. Tuy nhiên, một instance toàn cục cũng làm tăng coupling và cần dùng có chủ đích.

## 4. Solution

Constructor được đặt private. `ApplicationConfiguration.Instance` trả về instance duy nhất được giữ trong `Lazy<ApplicationConfiguration>`. `Lazy<T>` mặc định dùng thread-safe initialization mode `ExecutionAndPublication`.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `ApplicationConfiguration` | Giữ cấu hình; private constructor chặn việc tạo tùy ý; static `Instance` cung cấp instance dùng chung. |
| `Lazy<ApplicationConfiguration>` | Khởi tạo trì hoãn và đồng bộ việc khởi tạo concurrent. |
| `Program` | Truy cập instance từ hai consumer và minh họa cùng reference. |

Hai consumer truy cập cùng static property; không cần truyền concrete object qua constructor trong ví dụ minh họa pattern. Trong ứng dụng thực, DI thường là lựa chọn tốt hơn.

```mermaid
classDiagram
    class ApplicationConfiguration {
        -ApplicationConfiguration(environmentName)
        -Lazy~ApplicationConfiguration~ LazyInstance
        +Instance ApplicationConfiguration
        +string EnvironmentName
    }
    class Program

    Program ..> ApplicationConfiguration : accesses Instance
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` tạo hai `ApplicationConfiguration` độc lập. Ví dụ cho thấy hai consumer có thể giữ giá trị khác nhau. Trong ứng dụng bình thường, có thể truyền một instance bằng constructor injection; Singleton không phải giải pháp mặc định cho mọi shared service.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` dùng private constructor và `Lazy<T>`. Cả hai lần lấy `Instance` trả cùng object. Cấu hình trong ví dụ chỉ đọc sau khi tạo, tránh vấn đề đồng bộ khi nhiều thread đọc/ghi state mutable.

**Khác biệt chính:** phiên bản đầu cho phép tạo nhiều configuration; phiên bản sau kiểm soát việc khởi tạo một instance ở cấp process.

## 8. Execution Flow

1. Lần đầu gọi `ApplicationConfiguration.Instance`, `Lazy<T>` chạy factory.
2. Constructor private tạo config `Production`.
3. Instance được lưu trong `Lazy<T>`.
4. Lần truy cập sau nhận đúng instance đã lưu.

Chạy:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Kết quả dự kiến của bản có pattern:

```text
Checkout uses Production configuration.
Inventory uses Production configuration.
Same instance: True
```

## 9. Advantages and Disadvantages

**Ưu điểm:** kiểm soát số instance; truy cập đơn giản; `Lazy<T>` cung cấp lazy, thread-safe initialization.

**Đánh đổi:** global access làm dependency khó nhận biết và unit test khó cô lập; state mutable cần đồng bộ riêng; một instance chỉ tồn tại trong process, không phải giữa nhiều process/máy.

## 10. When to Use

Dùng hiếm và có chủ đích khi invariant “một instance trong process” thật sự cần thiết, chẳng hạn registry immutable nhỏ hoặc resource process-wide khó tạo nhiều lần. Với config ứng dụng hiện đại, ưu tiên configuration binding và DI.

## 11. When Not to Use

Tránh dùng để thay thế dependency injection hoặc chỉ để giảm vài dòng constructor. Không phù hợp khi cần nhiều cấu hình theo tenant/request, nhiều instance trong test, hoặc state mutable được truy cập concurrent mà không có thiết kế đồng bộ.

## 12. Related Patterns

| Cách tiếp cận | Khác biệt |
| --- | --- |
| DI registration `AddSingleton` | Container tạo và quản lý một service instance theo lifetime của service provider. Class không cần static global accessor và có thể được thay thế trong test. Singleton pattern tự áp đặt một instance/access point trong process. |
| Static class | Không có instance để implement interface hoặc truyền qua abstraction; Singleton vẫn là object có thể implement interface. |
| Monostate | Nhiều object khác nhau chia sẻ static state; Singleton giới hạn việc tạo instance. |

Singleton là design pattern, không phải architectural pattern hay architectural style. Trong .NET, DI singleton lifetime và GoF Singleton có khái niệm gần nhau nhưng semantics và coupling khác nhau.

## 13. Interview Questions

**`Lazy<T>` có thread-safe không?**  
Mặc định có; `Lazy<T>` dùng execution-and-publication mode để chỉ một thread khởi tạo value và các thread khác nhận cùng value.

**Singleton khác DI `AddSingleton` thế nào?**  
GoF Singleton khóa instance/access point trong class. DI singleton yêu cầu container quản lý một instance cho mỗi service provider và consumer nhận dependency qua injection.

**Singleton có luôn là lựa chọn tốt cho configuration không?**  
Không. .NET configuration và options qua DI thường testable hơn và hỗ trợ nhiều scope/cấu hình.

**Thread-safe khởi tạo có đồng nghĩa mọi thao tác thread-safe không?**  
Không. Nó chỉ bảo đảm khởi tạo lazy an toàn; nếu instance chứa state mutable, thao tác trên state cần đồng bộ riêng.
