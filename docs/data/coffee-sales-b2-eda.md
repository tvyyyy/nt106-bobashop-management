# Khảo sát nhanh dữ liệu B2

Nguồn [Coffee Sales của Yaroslav Isaienkov trên Kaggle](https://www.kaggle.com/datasets/ihelon/coffee-sales), giấy phép **CC0: Public Domain** theo metadata của Kaggle. Tác giả mô tả dữ liệu là giao dịch máy bán cà phê. CSV không có trường xác nhận dữ liệu tổng hợp hay trường xác định múi giờ. Các mốc dưới đây giữ nguyên giờ ghi trong file.

| Chỉ số | index_1.csv | index_2.csv |
|---|---:|---:|
| Số dòng | 3.636 | 262 |
| Khoảng thời gian | 01/03/2024 – 23/03/2025 | 08/02/2025 – 23/03/2025 |
| Thanh toán tiền mặt | 89 | 80 |
| Thanh toán thẻ | 3.547 | 182 |
| Dòng có mã thẻ | 3.547 | 0 |
| Mã thẻ khác nhau | 1.316 | 0 |
| Tên món sau chuẩn hóa | 8 | 30 |
| Dòng trùng hoàn toàn ngoài lần xuất hiện đầu tiên | 0 | 2 |
| Dòng trùng khóa thời gian, phương thức, mã thẻ, tên món | 0 | 2 |
| Dòng thiếu tên món, có giờ sai cú pháp, hoặc số tiền không dương/không hợp lệ | 0 | 0 |

Cả hai file có `date`, `datetime`, `cash_type`, `money` và `coffee_name`. Chỉ file 1 có `card`. Sau khi chuẩn hóa Unicode, khoảng trắng và hoa thường, hai file có **33 tên món** với **5 món chung**. Hai dòng trùng ở file 2 cần quy tắc xử lý nếu mở rộng nhập dữ liệu, vì nguồn không có mã giao dịch để phân biệt bản sao với giao dịch thực trùng thuộc tính.

## Menu cho đợt nạp đầu

| Tên tương ứng trong Products | Số giao dịch ở file 1 |
|---|---:|
| Americano with Milk | 824 |
| Latte | 782 |
| Americano | 578 |
| Cappuccino | 501 |
| Cortado | 292 |
| Hot Chocolate | 282 |
| Cocoa | 243 |
| Espresso | 134 |
| **Tổng** | **3.636** |

- **Giá.** Bỏ qua `money` khi nạp. Menu mới cần giá VNĐ cho mỗi món ở trên. Đơn dùng `Products.Price` làm `UnitPrice` và dùng `OrderPriceCalculator` tính tổng.
- **Thanh toán và khách.** Ánh xạ `cash` sang `Cash`, `card` sang `PayOS` theo quy ước của đồ án. Mã thẻ chỉ dùng để tạo định danh nội bộ cho lịch sử khách. 89 dòng tiền mặt thiếu định danh khách nên cần ghi nhận là giao dịch khách vãng lai, không dùng để suy ra hành vi của một cá nhân.
- **Thời gian.** Xác nhận múi giờ nguồn trước khi ghi UTC. Dữ liệu kết thúc 23/03/2025 nên cửa sổ 7 hoặc 30 ngày tính từ hiện tại sẽ không có đơn B2. Nếu cần trình diễn trên lịch sử nguồn, tính một báo cáo riêng với mốc cuối dataset.
- **Mua cùng nhau.** CSV không có mã đơn hay số lượng. Một dòng chỉ ghi một món. Với quy ước một dòng thành một đơn, B2 không tạo được giỏ có nhiều món để kiểm chứng luật mua cùng.

## Tái lập

Tải bộ dữ liệu và đặt hai CSV vào `tools/data/raw/`. Chạy bằng Python, chỉ dùng thư viện chuẩn.

```sh
python tools/data/eda_b2.py tools/data/raw/index_1.csv tools/data/raw/index_2.csv
```

SHA-256 của bản đã phân tích

| File | SHA-256 |
|---|---|
| index_1.csv | `2A600445A1836DA436A3E890E1E1CCE0ECF279D369D3A9E280DB3EA0D06B594E` |
| index_2.csv | `793D2EAFF83354112C274C6C8AB53AF0198196B782892A213773B62283813149` |
