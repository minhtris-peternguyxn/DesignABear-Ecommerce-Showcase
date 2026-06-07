# 🚀 Hướng dẫn Triển khai WebAPI lên Render

Tài liệu này hướng dẫn chi tiết từng bước để triển khai dịch vụ WebAPI của dự án **DesignABear-Ecommerce-Showcase** lên đám mây **Render** sử dụng Docker.

---

## 📋 Yêu Cầu Chuẩn Bị
1. Tài khoản **Render** (đăng ký miễn phí tại [render.com](https://render.com)).
2. Repository **DesignABear-Ecommerce-Showcase** đã được push lên tài khoản GitHub của bạn (`minhtris-peternguyxn`).
3. Nội dung file secrets `dab_ecommerce.appsettings.secrets.json` đang nằm ở máy tính của bạn (để nạp vào Render).

---

## 🛠️ Các Bước Thực Hiện

### Bước 1: Thiết lập Redis Cloud (Khuyên dùng)
Vì ứng dụng sử dụng Redis để lưu cache và đồng bộ lượt xem sản phẩm, bạn nên cấu hình một Redis instance trên cloud thay thế cho `localhost:6379`.
*Bạn có thể sử dụng dịch vụ **Redis miễn phí** của Render hoặc **Upstash Redis**.*

#### Cách 1: Sử dụng Render Redis (Miễn phí trên Render)
1. Trên Dashboard của Render, chọn **New** ➜ **Redis**.
2. Đặt tên: `designabear-redis`.
3. Chọn vùng (Region): **Singapore** (hoặc vùng gần bạn nhất).
4. Nhấn **Create Redis**.
5. Đợi dịch vụ tạo xong, sao chép đường dẫn **Internal Redis URL** hoặc **External Redis URL** (dạng `redis://red-xxxxxxxxxx:password@host:port`).

#### Cách 2: Sử dụng Upstash Redis (Miễn phí)
1. Đăng ký tài khoản tại [Upstash](https://upstash.com).
2. Tạo một database Redis mới, chọn Region là `ap-southeast-1` (Singapore).
3. Sao chép chuỗi kết nối **Endpoint** và mật khẩu để ráp thành định dạng: `host:port,password=your_password,ssl=true`.

> **✏️ Cập nhật File Secrets:**
> Mở file `dab_ecommerce.appsettings.secrets.json` trên máy tính của bạn, thay thế giá trị ở mục `"Redis"` bằng chuỗi kết nối mới lấy được:
> ```json
> "Redis": {
>   "Configuration": "địa-chỉ-redis-cloud-của-bạn,abortConnect=false",
>   "InstanceName": "my-redis:"
> }
> ```

---

### Bước 2: Tạo Web Service trên Render
1. Trên Dashboard của Render, chọn **New** ➜ **Web Service**.
2. Chọn **Build and deploy from a Git repository**.
3. Chọn repository `DesignABear-Ecommerce-Showcase` từ danh sách tài khoản GitHub của bạn.
4. Cấu hình các thông số cơ bản:
   - **Name**: `designabear-ecommerce-api`
   - **Region**: Chọn **Singapore** (hoặc cùng region với DB/Redis của bạn để giảm độ trễ).
   - **Branch**: `main`
   - **Root Directory**: Để trống (mặc định là thư mục gốc của repo).
   - **Runtime**: Chọn **Docker**.

---

### Bước 3: Cấu hình nâng cao (Advanced Settings)
Nhấp vào nút **Advanced** ở cuối trang cấu hình để thiết lập các thông số Docker và nạp file bí mật:

1. **Docker Build Context**: Điền `.` (dấu chấm). 
   *Lưu ý: Bắt buộc phải là thư mục gốc `.` vì Dockerfile cần sao chép các dự án con `DesignABear.Services` và `DesignABear.Repositories` nằm cùng cấp.*
2. **Dockerfile Path**: Điền `DesignABear.WebAPI/Dockerfile`.
3. **Secret Files**:
   - Nhấn **Add Secret File**.
   - **Filename**: `dab_ecommerce.appsettings.secrets.json`
   - **File Contents**: Copy toàn bộ nội dung của file `dab_ecommerce.appsettings.secrets.json` trên máy của bạn và dán vào ô này.
4. **Environment Variables** (Tùy chọn):
   - Nhấn **Add Environment Variable** để thiết lập:
     - `ASPNETCORE_ENVIRONMENT` = `Production`
     - `ENABLE_SWAGGER` = `true` (nếu bạn muốn xem trang Swagger UI khi chạy thử nghiệm).

---

### Bước 4: Khởi chạy và Kiểm tra
1. Nhấn **Create Web Service**.
2. Render sẽ tự động tải mã nguồn, build Docker image theo cấu hình và deploy. Quá trình này có thể mất từ 3-5 phút.
3. Khi log hiển thị `Application started. Press Ctrl+C to shut down.` và trạng thái chuyển sang **Live**, ứng dụng đã hoạt động thành công!
4. **Kiểm tra trạng thái hoạt động (Health Check)**:
   - Truy cập vào đường dẫn API của dịch vụ được Render cấp (ví dụ: `https://designabear-ecommerce-api.onrender.com/api/health`).
   - Nếu trả về JSON dạng `{"status":"Healthy", ...}` nghĩa là dịch vụ đã hoạt động trơn tru.

---

## ⚡ Giải pháp duy trì hoạt động (Keep-alive) cho gói Free
Với gói Free trên Render, Web Service sẽ tự động đi vào trạng thái ngủ (sleep) sau **15 phút** không có bất kỳ request nào truy cập. Khi có request mới, Render sẽ mất khoảng 30s-1 phút để khởi động lại container (gây ra tình trạng lag/chậm ở lần truy cập đầu).

**Giải pháp khắc phục:**
1. Truy cập vào [UptimeRobot](https://uptimerobot.com) (hoặc bất cứ công cụ giám sát nào tương tự).
2. Tạo một Monitor mới:
   - **Monitor Type**: `HTTP(s)`
   - **Friendly Name**: `DesignABear API Keep-Alive`
   - **URL (or IP)**: `https://<tên-web-service-của-bạn>.onrender.com/api/health`
   - **Monitoring Interval**: Mỗi **10 phút** một lần (để gửi request trước khi Render rơi vào trạng thái ngủ).
