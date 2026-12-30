# Memento

## 1. Definition

Memento là behavioral design pattern lưu snapshot trạng thái object để khôi phục về sau mà không làm lộ representation nội bộ cho caretaker.

## 2. Intent

Hỗ trợ undo khi chỉnh sửa tên, mô tả và giá sản phẩm.

## 3. Problem

Nếu client tự ghi từng property trước khi sửa, mỗi khi editor thêm field mới client phải biết và cập nhật code snapshot/restore. Điều đó làm lộ state và dễ khôi phục thiếu dữ liệu.

## 4. Solution

Originator `ProductEditor` tự tạo và restore memento. Memento giữ snapshot opaque; `EditorHistory` (caretaker) chỉ lưu/đưa lại object memento, không đọc các field bên trong.

## 5. Structure

| Thành phần | Trách nhiệm |
| --- | --- |
| `ProductEditor` | Originator sở hữu state và định nghĩa Save/Restore. |
| `ProductEditor.Memento` | Snapshot opaque do originator tạo; chứa private state. |
| `EditorHistory` | Caretaker lưu memento trong stack và yêu cầu editor restore. |
| `Program` | Thực hiện edit rồi undo. |

Caretaker chỉ thấy kiểu memento và không có API truy cập snapshot fields. Originator là nơi duy nhất hiểu cách serialize state của chính nó.

```mermaid
classDiagram
    class ProductEditor {
        -State state
        +Edit(name, description, price)
        +Save() Memento
        +Restore(memento)
    }
    class Memento {
        -State state
    }
    class EditorHistory {
        -Stack~Memento~ _snapshots
        +Save(editor)
        +Undo(editor)
    }
    ProductEditor ..> Memento : creates and restores
    EditorHistory o--> Memento : stores opaque snapshots
    EditorHistory --> ProductEditor : asks to restore
```

## 6. Implementation Without the Pattern

`WithoutPattern/Program.cs` client copies name, description and price into local variables and later assigns them back. Với ba property, cách này đơn giản; nếu state lớn hoặc private/nested, logic backup nằm sai nơi và khó đồng bộ.

## 7. Implementation With the Pattern

`WithPattern/Program.cs` history lưu memento do editor tạo. Khi undo, history chuyển memento lại editor; editor tự đọc snapshot private và khôi phục.

**Khác biệt:** snapshot vẫn chứa dữ liệu nhưng quyền hiểu/đọc state nằm ở originator, không phải caretaker.

## 8. Execution Flow

1. Editor tạo state ban đầu.
2. History gọi `Save` trước khi thay đổi.
3. Editor cập nhật ba trường.
4. `Undo` lấy snapshot từ stack và gọi `Restore`.

```powershell
dotnet run --project .\WithoutPattern\WithoutPattern.csproj
dotnet run --project .\WithPattern\WithPattern.csproj
```

Output:

```text
Edited:
Premium Desk Lamp | Adjustable warm light | USD 49.00
Restored:
Desk Lamp | Warm light | USD 35.00
```

## 9. Advantages and Disadvantages

**Ưu điểm:** giữ encapsulation; hỗ trợ undo/history; originator kiểm soát snapshot contract.

**Đánh đổi:** snapshot nhiều có thể dùng nhiều memory; state chứa resource mutable cần copy an toàn; caretaker phải quản lý giới hạn/lifecycle history.

## 10. When to Use

Dùng cho undo/redo, draft editing hoặc checkpoint khi object cần khôi phục trạng thái trước.

## 11. When Not to Use

Không cần nếu state nhỏ, chỉ có một field hoặc việc tính lại dễ hơn lưu snapshot. Không lưu secret/resource handle vào memento nếu không cần.

## 12. Related Patterns

**Memento vs Prototype:** Memento lưu state của cùng originator để khôi phục object đó; Prototype clone để tạo một object mới từ mẫu. Memento thường có caretaker và representation opaque; Prototype cung cấp `Clone` trả bản copy cho client. Flow Memento là save → mutate → restore; Prototype là clone → customize bản mới. Chọn Memento cho undo editor; Prototype cho tạo product variant từ template. Cả hai có thể copy state nhưng ownership/intent khác.

## 13. Interview Questions

**Caretaker có thể đọc memento không?**  
Không trong thiết kế này. Caretaker lưu snapshot và trả nó cho originator.

**Memento khác object copy thông thường thế nào?**  
Copy thường tạo object mới để dùng độc lập; Memento lưu snapshot theo giao ước originator để phục hồi state kín.

**Có thể lưu nhiều snapshot không?**  
Có. Caretaker dùng stack/list để hỗ trợ undo nhiều bước hoặc redo theo chính sách riêng.
