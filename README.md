# PHÂN HỆ QUẢN LÝ HỒ SƠ NHÂN SỰ (HRM PROFILE SYSTEM)

**Đề tài:** Thiết kế và xây dựng phân hệ quản lý hồ sơ nhân sự sử dụng **ASP.NET Core 8 Web API**, **SQL Server** và **ReactJS**.

---

## 1. Cấu trúc thư mục dự án

```text
API-thuc-tap/
├── backend/
│   └── HRM.Profile.API/          # ASP.NET Core 8 Web API + EF Core 8 + ClosedXML + JWT + BCrypt
├── frontend-hrm-profile/         # ReactJS + Vite + Ant Design + Tailwind CSS + Axios
├── docs/
│   ├── Muc_3.6_Ket_Qua_Va_Kiem_Thu.md
│   └── screenshots/              # Hình chụp minh chứng thực tế (Hình 3.5 -> 3.8)
├── hr_management_full.sql        # Script khởi tạo 17 bảng CSDL SQL Server + dữ liệu mẫu tiếng Việt
└── README.md                     # Hướng dẫn cài đặt và chạy dự án
```

---

## 2. Công nghệ sử dụng

- **Backend:** C#, ASP.NET Core 8 Web API, Entity Framework Core 8, SQL Server, JWT Bearer Authentication, BCrypt.Net-Next, ClosedXML (Import/Export Excel `.xlsx`), Swagger OpenAPI 3.0.
- **Frontend:** ReactJS 19, Vite 6, Ant Design 5, Tailwind CSS 4, React Router DOM 7, Axios, Day.js.

---

## 3. Các chức năng chính

1. **Xác thực & Phân quyền (JWT + RBAC):** Đăng nhập, làm mới phiên (`Refresh Token`), phân quyền theo 3 vai trò `ADMIN`, `HR_MANAGER`, `EMPLOYEE`.
2. **Quản lý Danh mục nền HRM:** Nhóm đơn vị, Đơn vị/Phòng ban, Học vị, Chức vụ, Phân loại đào tạo, Ngạch lương, Nhóm lương, Bậc lương.
3. **Quản lý Hồ sơ Nhân viên:** Tìm kiếm, lọc đa tiêu chí, phân trang, thêm/sửa/xóa mềm, **Xuất Excel** và **Import Excel (`.xlsx`)**.
4. **Chi tiết Hồ sơ Nhân viên:**
   - **Quá trình công tác:** Timeline lịch sử công tác, kiểm tra ràng buộc ngày (`toDate > fromDate`), xóa mềm (`isActived = 2`).
   - **Kiêm nhiệm chức vụ:** Đồng bộ danh sách chức vụ kiêm nhiệm qua `ConcurrentPositionIDs`.
5. **Quản lý Đơn nghỉ phép:** Tạo đơn nghỉ phép, tự động tính số ngày, chống trùng khoảng ngày nghỉ (`409 Conflict`), phê duyệt / từ chối đơn.
6. **Nhật ký hệ thống (`Audit Logs`):** Tự động ghi vết `CREATE`, `UPDATE`, `DELETE`, `LOGIN` qua `AppDbContext.SaveChangesAsync` kèm giá trị JSON trước/sau (tự động ẩn thông tin nhạy cảm như mật khẩu và token).

---

## 4. Hướng dẫn cài đặt và chạy dự án

### Bước 1: Khởi tạo Cơ sở dữ liệu SQL Server
1. Mở **SQL Server Management Studio (SSMS)**.
2. Tạo database mới tên `HRM_DB` (hoặc bỏ comment dòng `CREATE DATABASE HRM_DB; USE HRM_DB;` ở đầu file `hr_management_full.sql`).
3. Mở file `hr_management_full.sql` và nhấn **Execute (F5)**.

### Cách nhanh nhất (1 cú nhấp chuột khi bảo vệ báo cáo)
Chỉ cần **nhấp đúp vào file `start.bat`** ở thư mục gốc (hoặc gõ `.\start.bat` trong Terminal). Script sẽ tự động:
1. Bật Backend API tại `http://localhost:5000`
2. Tự cài `npm install` (nếu máy mới chưa có `node_modules`) và bật Frontend tại `http://localhost:5173`
3. Tự mở sẵn 2 tab trình duyệt (Swagger UI & Web quản trị).

---

### Hoặc chạy thủ công bằng lệnh ngắn trong Terminal

#### Bước 2: Chạy Backend API (`http://localhost:5000`)
Kiểm tra `ConnectionStrings:DefaultConnection` trong `backend/HRM.Profile.API/appsettings.json`, sau đó chạy 2 lệnh cực ngắn:
```powershell
cd backend/HRM.Profile.API
dotnet run
```
Swagger UI: `http://localhost:5000/swagger/index.html`

### Bước 3: Chạy Frontend ReactJS (`http://localhost:5173`)
1. Mở terminal mới tại thư mục `frontend-hrm-profile`:
   ```powershell
   cd frontend-hrm-profile
   npm install
   npm run dev
   ```
2. Mở trình duyệt tại: `http://localhost:5173`

---

## 5. Tài khoản đăng nhập mẫu

| Vai trò | Username | Mật khẩu |
| :--- | :--- | :--- |
| **Quản trị hệ thống (`ADMIN`)** | `admin` | `Admin@123` |
| **Quản lý nhân sự (`HR_MANAGER`)** | `hr.lan` | `Admin@123` |
| **Nhân viên (`EMPLOYEE`)** | `nv.tuan` | `Admin@123` |
