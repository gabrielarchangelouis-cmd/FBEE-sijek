# TODO - Enplemente lojik estati peman "pa fin peye ≤ 90 jou"

## Nhiệm vụ:
- Thêm 5 trạng thái thanh toán: "aktif", "fin peye", "pa fin peye", "radye", "an reta"
- Tính toán trạng thái dựa trên số ngày quá hạn (90 ngày)

## Các bước cần thực hiện:

- [ ] 1. Tạo PaymentStatus enum
- [ ] 2. Cập nhật Payment Entity - Thêm trường Status
- [ ] 3. Cập nhật PaymentDtos - Thêm Status vào DTOs
- [ ] 4. Cập nhật PaymentsController - Xử lý Status trong các endpoint
- [ ] 5. Cập nhật SQL - Thêm cột Status vào bảng Payments

## Logic tính toán estati:
- "aktif" - Peman aktif (gen peman ki fet)
- "fin peye" - Tele peye (pa gen rès)
- "pa fin peye" - Pa fin peye (anba 90 jou)
- "an reta" - An reta (plis pase 90 jou)
- "radye" - Rade/Pwolonje

## Tiến độ:
Chưa bắt đầu
