# Command

## 1. Definition

Command là behavioral design pattern đóng gói một yêu cầu thành object, nhờ đó có thể truyền, xếp hàng, ghi lịch sử hoặc hoàn tác yêu cầu.

## 2. Intent

Tách nơi yêu cầu thao tác giỏ hàng khỏi object thực sự sửa giỏ hàng.

## 3. Problem

Nếu UI gọi trực tiếp các method của cart, UI biết cách thực hiện từng thao tác, khó ghi lại lịch sử và không có nơi thống nhất để undo hoặc queue.

## 4. Solution

Mỗi command giữ receiver và tham số. Invoker chỉ gọi `Execute` và lưu command; command biết cách gọi receiver và hoàn tác tác động.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `ICartCommand` | Khai báo `Execute` và `Undo`. |
| `ShoppingCart` | Receiver thực hiện add/remove/update. |
| `AddProductCommand`, `RemoveProductCommand`, `UpdateQuantityCommand` | Đóng gói request và dữ liệu cần để chạy/undo. |
| `CartCommandInvoker` | Chạy command và giữ history để undo gần nhất. |
| `Program` | Tạo command và gửi chúng qua invoker. |

Command tham chiếu receiver; invoker chỉ biết interface. `RemoveProductCommand` và `UpdateQuantityCommand` lưu trạng thái trước để khôi phục.

```mermaid
classDiagram
    class ICartCommand {
        <<interface>>
        +Execute()
        +Undo()
    }
    class ShoppingCart
    class AddProductCommand
    class RemoveProductCommand
    class UpdateQuantityCommand
    class CartCommandInvoker {
        -Stack~ICartCommand~ _history
        +Execute(command)
        +UndoLast()
    }
    ICartCommand <|.. AddProductCommand
    ICartCommand <|.. RemoveProductCommand
    ICartCommand <|.. UpdateQuantityCommand
    AddProductCommand --> ShoppingCart : receiver
    RemoveProductCommand --> ShoppingCart
    UpdateQuantityCommand --> ShoppingCart
    CartCommandInvoker --> ICartCommand : invokes
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` gọi cart trực tiếp. Hợp lý cho một script nhỏ; khi cần queue, audit hoặc undo, call site phải tự lưu tham số/trạng thái và thêm logic cho từng thao tác.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` tạo commands, invoker thực thi chúng rồi undo command cuối. Add, remove và update đều biểu diễn như object cùng contract.

**Khác biệt:** request là object độc lập có thể lưu và chạy lại thay vì lời gọi method trực tiếp.

## 8. Execution Flow

1. Tạo receiver `ShoppingCart` và invoker.
2. Gửi Add Keyboard, Update quantity, Add Mouse dưới dạng command.
3. Invoker gọi Execute và đẩy mỗi command vào history.
4. `UndoLast` lấy Add Mouse khỏi stack và đảo ngược thao tác.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output của bản có pattern:

```text
Keyboard: 2
```

## 9. Advantages and Disadvantages

**Ưu điểm:** tách requester/receiver; hỗ trợ undo, queue, logging và replay; mỗi command tuân theo SRP.

**Đánh đổi:** tạo nhiều class nhỏ; undo không phải lúc nào cũng khả thi nếu side effect bên ngoài không thể đảo ngược; history cần quản lý giới hạn và lỗi.

## 10. When to Use

Dùng khi request cần trì hoãn, xếp hàng, lưu lịch sử, log hoặc hỗ trợ undo/redo.

## 11. When Not to Use

Không cần bọc mọi method call nếu không có lợi ích như queue, history hoặc tách requester khỏi receiver.

## 12. Related Patterns

**Command vs Strategy:** cả hai có thể dùng interface và object có thể thay thế. Strategy đóng gói thuật toán để context chọn một cách tính tại thời điểm chạy; Command đóng gói một yêu cầu cụ thể để invoker thực thi/lưu/undo. Cấu trúc Strategy thường là context → algorithm; Command là invoker → command → receiver. Execution flow của Strategy là context delegate tính phí cho algorithm đang chọn; flow Command là invoker gọi `Execute`, command gọi receiver và có thể vào history. Ví dụ chọn ExpressShipping là Strategy; AddProduct vào cart là Command. Chọn Strategy khi cần thay thuật toán; Command khi request cần trở thành dữ liệu có lifecycle.

## 13. Interview Questions

**Vai trò receiver và invoker khác gì?**  
Receiver thực hiện business operation; invoker quyết định lúc gọi command nhưng không biết chi tiết receiver.

**Lưu command có thể dùng cho việc gì?**  
Queue xử lý nền, audit, retry hoặc lưu lịch sử. Khi replay cần cân nhắc tính idempotent.

**Undo hoạt động ra sao?**  
Command lưu đủ trạng thái trước hoặc thông tin bù để đảo tác động; không phải mọi tác động đều hoàn tác được.
