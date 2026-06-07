<div align="center">

<img src="assets/logo.png" alt="DesignABear Logo" width="120"/>

# 🧸 DesignABear — E-commerce Platform

### Enterprise-Grade Custom Toy E-commerce Backend
**Build-Your-Own-Bear Workshop meets Modern Cloud Architecture**

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Redis](https://img.shields.io/badge/Redis-Cache-DC382D?logo=redis&logoColor=white)](https://redis.io/)
[![Supabase](https://img.shields.io/badge/Supabase-Storage-3ECF8E?logo=supabase&logoColor=white)](https://supabase.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)

<br>

[![English Version](https://img.shields.io/badge/Language-English-blue?style=for-the-badge&logo=translate)](./README.md)

---

</div>

## 📖 Tổng Quan Dự Án

**DesignABear** là nền tảng thương mại điện tử full-stack cho phép khách hàng thiết kế và tùy chỉnh gấu bông của riêng mình — chọn mẫu gấu, kích cỡ, phụ kiện, chip AI thông minh và các chi tiết cá nhân hóa. Hệ thống quản lý toàn bộ vòng đời từ duyệt sản phẩm → tạo bản thiết kế → thanh toán → sản xuất → kiểm tra chất lượng (QC) → vận chuyển.

*Repository này chứa **backend API server**, được xây dựng với kiến trúc 3 lớp trên .NET 8.*

---

## 🚀 Thông Tin Portfolio & Phát Triển

> **🔒 Lưu ý:** 
> Đây là phiên bản **showcase công khai** của hệ thống backend DesignABear E-commerce, được phát triển trong một **repository riêng tư** trong khuôn khổ Đồ án Tốt nghiệp kỳ Spring 2026 tại Đại học FPT TP.HCM. Do repo gốc là private nên lịch sử commit không có sẵn ở đây. Repository này được duy trì làm demo portfolio cá nhân phục vụ tuyển dụng. Sau khi bảo vệ thành công đồ án tốt nghiệp, dự án này được tiếp tục bảo trì, hoàn thiện và phát triển độc lập duy nhất bởi **Tri Nguyen Minh** (@minhtris-peternguyxn).

### 📐 Sơ đồ Kiến trúc Thay đổi

Hạ tầng máy chủ được hiện đại hóa để chuyển đổi từ máy chủ GCP VM truyền thống sang mô hình Serverless và Managed Services (Vercel, Render, Supabase, và Upstash/Redis).

```mermaid
graph TD
    subgraph "MÔ HÌNH DEPLOY CŨ (GCP VM)"
        UserOld["Người dùng"] -->|Truy cập| GCPA[Domain / DNS]
        GCPA -->|Hosting| GCPFE["Frontend (GCP VM)"]
        GCPFE -->|Gọi API| GCPBE["Backend .NET (GCP VM)"]
        GCPBE -->|Đọc/Ghi dữ liệu| GCPDB[("PostgreSQL (GCP DB)")]
        GCPBE -->|Bộ nhớ đệm| GCPRedis[("Redis (GCP Server)")]
    end

    subgraph "MÔ HÌNH DEPLOY MỚI (Serverless / Managed Cloud)"
        UserNew["Người dùng"] -->|Truy cập| NewDomain["Tên miền riêng"]
        NewDomain -->|Trỏ CNAME| VercelFE["Vercel (Frontend)"]
        VercelFE -->|Gọi HTTPS API| RenderBE["Render (Backend Docker)"]
        
        subgraph "Render Container Runtime"
            RenderBE
            RenderSecrets["Secret Files: dab_ecommerce.appsettings.secrets.json"] -.->|Mount vào /app/| RenderBE
        end

        RenderBE -->|Đọc/Ghi dữ liệu| SupabaseDB[("Supabase (PostgreSQL)")]
        RenderBE -->|Bộ nhớ đệm| UpstashRedis[("Upstash / Redis Labs")]
        
        UptimeRobot["UptimeRobot (Keep-alive)"] -->|Ping mỗi 10 phút vào /api/health| RenderBE
    end

    style UserOld fill:#f9f,stroke:#333,stroke-width:2px
    style UserNew fill:#f9f,stroke:#333,stroke-width:2px
    style SupabaseDB fill:#bbf,stroke:#333,stroke-width:1px
    style UpstashRedis fill:#dfd,stroke:#333,stroke-width:1px
    style RenderBE fill:#fbb,stroke:#333,stroke-width:1px
    style VercelFE fill:#ffb,stroke:#333,stroke-width:1px
```

---

## ✨ Tính Năng Nổi Bật

- 🧸 **Hệ thống Build tuỳ chỉnh** — Thiết kế gấu với mẫu cơ sở, kích cỡ, phụ kiện và chip AI.
- 🛒 **Giỏ hàng & Thanh toán** — Giỏ hàng chống race-condition bằng khóa `SemaphoreSlim`.
- 💳 **Thanh toán trực tuyến** — Tích hợp PayOS với xác nhận qua webhook tự động.
- 🏭 **Quy trình sản xuất** — Theo dõi từng công đoạn (ESP Core + Plush Shell + QC).
- 📦 **Tích hợp vận chuyển** — Tự động tính phí GHTK và tạo nhãn giao hàng.
- 📊 **Quản lý tồn kho** — Quản lý nhiều kho với tính năng giữ số lượng đặt trước (reserved stock).
- 🔍 **Catalog sản phẩm** — Tìm kiếm lọc theo danh mục/nhân vật/bộ sưu tập và cache Redis.
- ⭐ **Đánh giá & Xếp hạng** — Hỗ trợ tải ảnh lên đánh giá của khách hàng.
- 🎫 **Hệ thống khuyến mãi** — Tạo mã coupon giảm giá ràng buộc đơn tối thiểu và giới hạn số lượt.
- 📈 **Dashboard phân tích** — Báo cáo doanh thu, sản phẩm bán chạy và biểu đồ xu hướng.
- 🛡️ **Báo cáo sự cố** — Cho phép khách hàng báo cáo vấn đề sản phẩm và tự động chỉ định nhân viên xử lý.

---

## 🏗️ Kiến Trúc Lớp & Cấu Trúc Dự Án

### Kiến trúc phân lớp
```
┌─────────────────────────────────────────────────────────┐
│                    Tầng WebAPI                           │
│  Controllers · Middleware · Xác thực · Swagger           │
├─────────────────────────────────────────────────────────┤
│                   Tầng Services                          │
│  Logic nghiệp vụ · DTOs · AutoMapper · Validation       │
├─────────────────────────────────────────────────────────┤
│                 Tầng Repositories                        │
│  Unit of Work · Generic Repository · EF Core · Models    │
├─────────────────────────────────────────────────────────┤
│              Hạ tầng / Dịch vụ ngoài                     │
│  PostgreSQL · Redis · Supabase · PayOS · GHTK · SMTP     │
└─────────────────────────────────────────────────────────┘
```

### Cấu trúc thư mục chính
```
DesignABear-Ecommerce-Showcase/
├── DesignABear.WebAPI/              # Entry point của API (Controllers, Middlewares, Workers, Program.cs)
├── DesignABear.Services/            # Tầng xử lý logic nghiệp vụ (Services, DTOs, Mappings, Configurations)
├── DesignABear.Repositories/        # Tầng thao tác database (DbContext, Models, Repositories, UnitOfWork)
├── DesignABear.Tests/               # Project kiểm thử (xUnit)
├── docker-compose.yml               # Cấu hình container orchestrator
└── toys_ecommerce_be.sln            # Solution file
```

---

## 🛠️ Công Nghệ Sử Dụng

### Nền Tảng & Backend
- **Ngôn ngữ**: C# 12 (.NET 8.0 LTS)
- **Web API**: ASP.NET Core
- **ORM**: Entity Framework Core 8
- **Cơ sở dữ liệu**: PostgreSQL 16
- **Caching**: Redis (Cache dữ liệu phân tán, lượt xem, lock session)
- **Object Mapping**: AutoMapper

### Tích Hợp & Dịch Vụ Ngoài
- **Lưu trữ CDN**: Supabase Storage
- **Cổng thanh toán**: PayOS (Chuyển khoản QR code ngân hàng Việt Nam)
- **Hệ thống vận chuyển**: GHTK (Giao Hàng Tiết Kiệm API)
- **Email**: SMTP (Gmail App Passwords)
- **Xác thực**: JWT Bearer Tokens & Google OAuth 2.0
- **DevOps**: Docker & Docker Compose
- **Testing**: xUnit

---

## 📐 Mẫu Thiết Kế Áp Dụng (Design Patterns)

- **Repository Pattern**: Tách biệt truy vấn dữ liệu với các Generic + Specialized repositories.
- **Unit of Work**: Quản lý giao dịch (transaction) đồng nhất giữa nhiều repository.
- **Dependency Injection**: Quản lý vòng đời dịch vụ bằng DI Container.
- **Result Pattern**: Sử dụng wrapper `Result<T>` đồng nhất kết quả trả về của các API.
- **Options Pattern**: Cấu hình phân hệ thông qua `IOptions<T>` có kiểu dữ liệu tường minh.
- **Middleware Pipeline**: Xử lý exceptions toàn cục.
- **Background Services**: Sử dụng `IHostedService` để đồng bộ hóa lượt xem sản phẩm định kỳ.

---

## 🚀 Hướng Dẫn Cài Đặt

### Yêu cầu hệ thống
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 16+](https://www.postgresql.org/download/)
- [Redis](https://redis.io/download) (hoặc chạy qua Docker)
- [Tài khoản Supabase](https://supabase.com/)

### Chạy dưới máy Local
```bash
# 1. Clone repository
git clone https://github.com/minhtris-peternguyxn/DesignABear-Ecommerce-Showcase.git
cd DesignABear-Ecommerce-Showcase

# 2. Thiết lập file secrets (Bên ngoài thư mục repository)
# Tạo file 'dab_ecommerce.appsettings.secrets.json' ở thư mục cha

# 3. Khôi phục dependencies
dotnet restore

# 4. Chạy ứng dụng
dotnet run --project DesignABear.WebAPI
```

### Cấu hình Production (Render)
- **Cài đặt Production**: Tải file `dab_ecommerce.appsettings.secrets.json` của bạn lên thông qua **Advanced Settings > Secret Files** của Render và mount tại đường dẫn `/app/dab_ecommerce.appsettings.secrets.json` để truyền các secrets database và API một cách an toàn.

---

## 🔗 Tài Liệu & Đường Dẫn Liên Quan

| Tài nguyên | Đường dẫn |
|:-----------|:----------|
| 🌐 **Website Demo Trực Tuyến** | [designabear.shop](https://designabear.shop) (Mật khẩu: `minhtri10504`) |
| 📑 **Tài Liệu Dự Án (Báo Cáo, Demo, Hình Ảnh)** | [Thư mục Google Drive](https://drive.google.com/drive/folders/1HyvJ_ja7P2BdN88A7oy6Hs2fxi4oRyQE?usp=sharing) |
| 🧸 **E-commerce Backend** | [README.md](./README.md) (Bản Tiếng Anh) |
| 🤖 **SmartBear IoT Server** | [DesignABear-SmartBearServer-Showcase](https://github.com/minhtris-peternguyxn/DesignABear-SmartBearServer-Showcase) |
| 📱 **Mobile App** | [DesignABear-SmartBearMobileApp-Showcase](https://github.com/minhtris-peternguyxn/DesignABear-SmartBearMobileApp-Showcase) |
| 📄 **Tài liệu API (Swagger)** | Truy cập đường dẫn `/swagger` khi ứng dụng đang chạy local |

---

<div align="center">

## 👥 Nhóm Thực Hiện
**Trường Đại học FPT TP.HCM — Capstone Project Spring 2026**

Made with ❤️ by the DesignABear Team

<sub>⭐ Nếu bạn thấy dự án này hữu ích, hãy tặng cho chúng tôi một ngôi sao nhé!</sub>

</div>
