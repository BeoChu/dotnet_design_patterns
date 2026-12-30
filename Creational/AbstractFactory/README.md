# Abstract Factory

## 1. Definition

Abstract Factory là creational design pattern cung cấp một interface để tạo các họ sản phẩm liên quan mà không để client phụ thuộc concrete class.

## 2. Intent

Đảm bảo các UI components được dùng cùng nhau thuộc một nền tảng. Factory Windows tạo button và checkbox Windows; factory macOS tạo cả hai thành phần macOS.

## 3. Problem

Checkout UI có button xác nhận và checkbox lưu thẻ. Nếu tạo độc lập từng component, giao diện có thể vô tình ghép button Windows với checkbox macOS.

## 4. Solution

Client nhận `ICheckoutUiFactory` và chỉ gọi các method tạo component. Mỗi concrete factory chịu trách nhiệm tạo một họ sản phẩm tương thích.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `IButton`, `ICheckbox` | Hợp đồng trừu tượng cho từng loại sản phẩm. |
| `ICheckoutUiFactory` | Khai báo các factory method cho cùng họ UI. |
| `WindowsCheckoutUiFactory`, `MacCheckoutUiFactory` | Tạo bộ component cùng nền tảng. |
| `WindowsButton`, `WindowsCheckbox`, `MacButton`, `MacCheckbox` | Concrete products của từng họ. |
| `CheckoutScreen` | Dùng factory abstraction để render UI, không biết concrete product. |

Concrete factory tạo nhiều product liên quan. `CheckoutScreen` giữ một factory duy nhất nên các thành phần của nó đến từ cùng family.

```mermaid
classDiagram
    class ICheckoutUiFactory {
        <<interface>>
        +CreateButton() IButton
        +CreateCheckbox() ICheckbox
    }
    class WindowsCheckoutUiFactory
    class MacCheckoutUiFactory
    class IButton {
        <<interface>>
        +Render()
    }
    class ICheckbox {
        <<interface>>
        +Render()
    }
    class WindowsButton
    class WindowsCheckbox
    class MacButton
    class MacCheckbox
    class CheckoutScreen

    ICheckoutUiFactory <|.. WindowsCheckoutUiFactory
    ICheckoutUiFactory <|.. MacCheckoutUiFactory
    IButton <|.. WindowsButton
    IButton <|.. MacButton
    ICheckbox <|.. WindowsCheckbox
    ICheckbox <|.. MacCheckbox
    WindowsCheckoutUiFactory ..> WindowsButton : creates
    WindowsCheckoutUiFactory ..> WindowsCheckbox : creates
    MacCheckoutUiFactory ..> MacButton : creates
    MacCheckoutUiFactory ..> MacCheckbox : creates
    CheckoutScreen --> ICheckoutUiFactory : uses
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` tạo trực tiếp `WindowsButton` và `MacCheckbox`. Đây không nhất thiết là lỗi compile; vấn đề là từng nơi phải tự đảm bảo product thuộc cùng family. Thêm loại component mới cũng đòi hỏi client biết các concrete class của từng nền tảng.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` truyền `MacCheckoutUiFactory` vào `CheckoutScreen`. Screen gọi factory để tạo button và checkbox cùng family. Muốn dùng Windows, thay factory ở composition root.

**Khác biệt chính:** phiên bản đầu chọn từng product rời rạc; phiên bản sau chọn family một lần rồi dùng các sản phẩm tương thích từ family đó.

## 8. Execution Flow

1. `Program` chọn `MacCheckoutUiFactory`.
2. `CheckoutScreen` nhận `ICheckoutUiFactory`.
3. Khi render, screen gọi `CreateButton` và `CreateCheckbox`.
4. Factory tạo `MacButton` và `MacCheckbox`; screen chỉ gọi abstraction `Render`.

Chạy:

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Kết quả dự kiến của phiên bản có pattern:

```text
E-commerce checkout UI:
Rendered macOS button.
Rendered macOS checkbox.
```

## 9. Advantages and Disadvantages

**Ưu điểm:** client không phụ thuộc concrete UI; các component thuộc cùng family; thêm family mới mà không sửa screen.

**Đánh đổi:** thêm family dễ hơn thêm một loại product mới, vì thêm method sản phẩm đòi sửa interface và tất cả concrete factory. Pattern cũng tạo nhiều interface và class hơn.

## 10. When to Use

Dùng khi cần tạo nhiều sản phẩm liên quan theo biến thể, như UI theo nền tảng hoặc bộ sản phẩm tích hợp có phiên bản tương thích.

## 11. When Not to Use

Không dùng khi chỉ có một loại product, không có family cần giữ tương thích, hoặc biến thể không thay đổi. Khi đó factory đơn giản hoặc constructor thường rõ hơn.

## 12. Related Patterns

| Pattern | Khác biệt |
| --- | --- |
| Factory Method | Một factory method tạo một product; Abstract Factory phối hợp nhiều factory methods cho một family. Abstract Factory có thể được cài bằng nhiều Factory Method. |
| Builder | Tạo một sản phẩm phức tạp theo các bước; Abstract Factory chọn một họ sản phẩm liên quan. |
| Prototype | Tạo đối tượng bằng cách clone prototype có sẵn; Abstract Factory tạo product thông qua factory methods. |

Abstract Factory là design pattern, không phải kiến trúc ứng dụng hay architectural style.

## 13. Interview Questions

**Tại sao cần product family?**  
Để các thành phần được tạo cùng nhau tương thích về nền tảng hoặc biến thể.

**Ưu và nhược điểm về mở rộng?**  
Thêm family mới thuận tiện; thêm product type mới khó hơn vì phải mở rộng abstraction và mọi factory.

**Client biết concrete class nào?**  
Client nghiệp vụ dùng interfaces. Composition root quyết định factory concrete.

**Abstract Factory khác Factory Method?**  
Abstract Factory tạo một nhóm sản phẩm liên quan, còn Factory Method tập trung vào một sản phẩm được concrete creator chọn.
