# 3.6. Kết quả xây dựng và kiểm thử hệ thống

Sau quá trình phân tích, thiết kế cơ sở dữ liệu SQL Server và triển khai mã nguồn theo kiến trúc phân tầng trên nền tảng **ASP.NET Core 8 Web API** kết hợp giao diện quản trị **ReactJS (Vite + Ant Design + Tailwind CSS)**, hệ thống quản lý hồ sơ nhân sự đã hoàn thiện đầy đủ các nhóm chức năng cốt lõi và mở rộng. Phần dưới đây trình bày các minh chứng thực tế và kết quả kiểm thử tích hợp trên toàn hệ thống.

---

## 3.6.1. Minh chứng API và giao diện đã hoàn thiện

### Hình 3.5: Giao diện tài liệu API trên Swagger UI
Hệ thống Backend tích hợp chuẩn **OpenAPI 3.0 (Swagger UI)** kèm cấu hình xác thực **JWT Bearer (`Authorize`)**, tổ chức rõ ràng các nhóm endpoint nghiệp vụ gồm: `AuditLogs`, `Auth`, các danh mục nền (`CatalogUnitGroup`, `CatalogUnit`, `CatalogDegree`, `CatalogPosition`, ...), `HrEmployees`, `HrEmployeeWorkHistory`, `HrEmployeeEmployment` và `HrLeaveRequests`.

![Hình 3.5: Giao diện tài liệu API trên Swagger UI](./screenshots/Hinh_3.5_Swagger_UI.png)

*Hình 3.5: Giao diện tài liệu API trên Swagger UI thể hiện các nhóm endpoint Auth, HrEmployees, HrLeaveRequests và AuditLogs.*

---

### Hình 3.6: Kết quả gọi thử API đăng nhập (`POST /api/v1/auth/login`)
Khi thực hiện gọi thử endpoint `POST /api/v1/auth/login` với thông tin tài khoản quản trị (`admin` / `Admin@123`), hệ thống đối chiếu mật khẩu băm **BCrypt** trong cơ sở dữ liệu và trả về mã trạng thái **`200 OK`** cùng chuỗi `accessToken` (JWT), `refreshToken`, thời điểm hết hạn `expiresAt` và thông tin phân quyền người dùng (`roleCode: "ADMIN"`).

![Hình 3.6: Kết quả gọi thử API đăng nhập](./screenshots/Hinh_3.6_API_Login_200_OK.png)

*Hình 3.6: Kết quả gọi thử API đăng nhập trả về mã 200 OK kèm accessToken, refreshToken và thông tin vai trò người dùng.*

---

### Hình 3.7: Giao diện Danh sách nhân viên trên ReactJS
Màn hình quản lý danh sách nhân viên (`/employees`) được xây dựng đồng bộ với RESTful API, hỗ trợ tìm kiếm theo từ khóa (mã nhân viên, họ tên, email), lọc đa tiêu chí theo đơn vị, chức vụ, học vị, phân trang dữ liệu và tích hợp chức năng **Xuất Excel** / **Import Excel** (`.xlsx` qua thư viện `ClosedXML`).

![Hình 3.7: Giao diện Danh sách nhân viên trên ReactJS](./screenshots/Hinh_3.7_Danh_Sach_Nhan_Vien_Excel.png)

*Hình 3.7: Giao diện Danh sách nhân viên trên ReactJS có phân trang, tìm kiếm, bộ lọc và nút Xuất/Import Excel.*

---

### Hình 3.8: Giao diện Nhật ký hệ thống (Audit Logs) / Quản lý đơn nghỉ phép

**Phương án A – Giao diện Nhật ký hệ thống (`Audit Logs`):**
Tự động ghi vết mọi thao tác `Thêm mới`, `Cập nhật`, `Xóa`, `Đăng nhập` thông qua cơ chế override `SaveChangesAsync` của `AppDbContext` kết hợp `AuditUserMiddleware`, lưu rõ tài khoản thực hiện, đối tượng tác động, danh sách cột thay đổi và giá trị JSON trước/sau (đồng thời loại bỏ các trường nhạy cảm như `PasswordHash`, `RefreshToken`).

![Hình 3.8A: Giao diện Nhật ký hệ thống Audit Logs](./screenshots/Hinh_3.8A_Nhat_Ky_He_Thong_AuditLogs.png)

*Hình 3.8 (Phương án A): Giao diện Nhật ký hệ thống (Audit Logs).*

**Phương án B – Giao diện Quản lý đơn nghỉ phép (`HrLeaveRequests`):**
Hỗ trợ nhân viên tạo đơn nghỉ phép (tự động tính số ngày nghỉ và kiểm tra chống trùng lặp khoảng ngày), cho phép cấp quản lý (`ADMIN`, `HR_MANAGER`) phê duyệt hoặc từ chối trực tiếp trên giao diện.

![Hình 3.8B: Giao diện Quản lý đơn nghỉ phép](./screenshots/Hinh_3.8B_Quan_Ly_Don_Nghi_Phep.png)

*Hình 3.8 (Phương án B): Giao diện Quản lý đơn nghỉ phép.*

---

## 3.6.2. Kịch bản và kết quả kiểm thử hệ thống

Quá trình kiểm thử được tiến hành kết hợp giữa kiểm thử API và kiểm thử tích hợp giao diện người dùng trên trình duyệt đối với các luồng thành công (Happy Path), luồng kiểm tra ràng buộc dữ liệu (Validation) và kiểm soát phân quyền (RBAC).

| Mã TC | Nhóm chức năng | Mô tả kịch bản kiểm thử | Kết quả mong đợi | Kết quả thực tế | Đánh giá |
| :--- | :--- | :--- | :--- | :--- | :---: |
| **TC01** | Xác thực (`Auth`) | Đăng nhập với tài khoản hợp lệ (`admin` / `Admin@123`) qua `POST /api/v1/auth/login` | HTTP `200 OK`, trả về `accessToken`, `refreshToken` và `roleCode = ADMIN` | HTTP `200 OK`, cấp đúng cặp token và thông tin user | **Đạt** |
| **TC02** | Xác thực (`Auth`) | Đăng nhập sai mật khẩu | HTTP `401 Unauthorized`, `msgCode = ERR_AUTH_INVALID_CREDENTIALS` | HTTP `401`, trả đúng `ERR_AUTH_INVALID_CREDENTIALS` | **Đạt** |
| **TC03** | Xác thực (`Auth`) | Cấp lại token qua `POST /api/v1/auth/refresh-token` | HTTP `200 OK`, trả về cặp `accessToken` và `refreshToken` mới | HTTP `200 OK`, làm mới phiên thành công | **Đạt** |
| **TC04** | Bảo mật & RBAC | Gọi API `/api/v1/hrm/HrEmployees` không đính kèm Bearer Token | HTTP `401 Unauthorized`, giao diện tự chuyển hướng về `/login` | HTTP `401`, Axios Interceptor chuyển về `/login` | **Đạt** |
| **TC05** | Bảo mật & RBAC | Tài khoản vai trò `EMPLOYEE` (`nv.tuan`) truy cập API `/api/v1/hrm/AuditLogs` | HTTP `403 Forbidden` (chỉ cho phép `ADMIN`, `HR_MANAGER`) | HTTP `403 Forbidden` | **Đạt** |
| **TC06** | Hồ sơ nhân viên | Tìm kiếm và phân trang danh sách nhân viên (`page=1&pageSize=5&keyword=Nguy`) | HTTP `200 OK`, trả về danh sách khớp từ khóa kèm `totalCount` | HTTP `200 OK`, lọc đúng bản ghi và tổng số trang | **Đạt** |
| **TC07** | Hồ sơ nhân viên | Thêm nhân viên có định dạng Email sai (`khong-hop-le`) | HTTP `400 Bad Request`, `msgCode = ERR_EMPLOYEE_EMAIL_INVALID` | HTTP `400`, trả đúng `ERR_EMPLOYEE_EMAIL_INVALID` | **Đạt** |
| **TC08** | Hồ sơ nhân viên | Cập nhật thông tin nhân viên qua `PUT /api/v1/hrm/HrEmployees/{id}` | HTTP `200 OK`, cập nhật CSDL và tự động sinh bản ghi `UPDATE` trong `auditLogs` | HTTP `200 OK`, dữ liệu và Audit Log cập nhật đồng bộ | **Đạt** |
| **TC09** | Excel Import/Export | Xuất danh sách nhân viên qua `GET /api/v1/hrm/HrEmployees/export` | HTTP `200 OK`, tải về tệp `.xlsx` hợp lệ đúng bộ lọc hiện hành | Tải thành công tệp `DanhSachNhanVien_*.xlsx` | **Đạt** |
| **TC10** | Quá trình công tác | Thêm quá trình công tác có `toDate <= fromDate` | Chặn ở Form Client và trả HTTP `400` (`ERR_WORK_HISTORY_DATE_INVALID`) ở Backend | Hiển thị thông báo lỗi tiếng Việt, không lưu dữ liệu sai | **Đạt** |
| **TC11** | Kiêm nhiệm chức vụ | Cập nhật mảng `ConcurrentPositionIDs` cho nhân viên | HTTP `200 OK`, đồng bộ xóa chức vụ cũ và thêm mới các chức vụ kiêm nhiệm | Hiển thị đúng các Tag chức vụ kiêm nhiệm sau khi lưu | **Đạt** |
| **TC12** | Đơn nghỉ phép | Tạo đơn nghỉ phép mới và phê duyệt đơn (`PUT .../decision`) | Tạo đơn ở trạng thái `Chờ duyệt (0)`, sau khi duyệt chuyển sang `Đã duyệt (1)` | Cập nhật đúng trạng thái, người duyệt và thời gian duyệt | **Đạt** |
| **TC13** | Đơn nghỉ phép | Tạo đơn nghỉ phép trùng khoảng ngày với đơn đang chờ duyệt / đã duyệt của cùng nhân viên | HTTP `409 Conflict`, `msgCode = ERR_CONFLICT` | HTTP `409`, cảnh báo trùng ngày nghỉ phép | **Đạt** |
| **TC14** | Xử lý lỗi `404` | Truy vấn bản ghi không tồn tại (`GET /api/v1/hrm/HrLeaveRequests/999999`) | HTTP `404 Not Found`, `msgCode = ERR_LEAVE_ID_NOT_FOUND` | HTTP `404`, trả đúng `ERR_LEAVE_ID_NOT_FOUND` | **Đạt** |
| **TC15** | Nhật ký (`AuditLogs`) | Kiểm tra bảo mật dữ liệu trong `oldValues` / `newValues` của bảng `auditLogs` | Ghi đúng `username` người thao tác, tuyệt đối không lưu `PasswordHash` hay `RefreshToken` | `100%` bản ghi có `username`, `0` bản ghi chứa thông tin nhạy cảm | **Đạt** |

