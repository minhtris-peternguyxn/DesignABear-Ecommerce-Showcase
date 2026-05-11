<div align="center">

# 🧸 DesignABear — E-commerce Platform

### Enterprise-Grade Custom Toy E-commerce Backend

**Build-Your-Own-Bear Workshop meets Modern Cloud Architecture**

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Redis](https://img.shields.io/badge/Redis-Cache-DC382D?logo=redis&logoColor=white)](https://redis.io/)
[![Supabase](https://img.shields.io/badge/Supabase-Storage-3ECF8E?logo=supabase&logoColor=white)](https://supabase.com/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE)

[English](#-english) · [Tiếng Việt](#-tiếng-việt)

</div>

---

## 📌 About This Repository / Về Repository Này

> **🔒 Note:** This is a **public showcase** version of the DesignABear E-commerce backend, originally developed in a **private repository** during the Spring 2026 Capstone Project at FPT University HCM. As the original repo is private, **commit history is not available here** — we kindly ask readers to understand this limitation. All secrets and credentials have been removed and replaced with template placeholders.
>
> **🔒 Lưu ý:** Đây là phiên bản **showcase công khai** của hệ thống backend DesignABear E-commerce, được phát triển trong một **repository riêng tư** trong khuôn khổ Đồ án Tốt nghiệp kỳ Spring 2026 tại Đại học FPT TP.HCM. Do repo gốc là private nên **lịch sử commit không có sẵn ở đây** — mong quý độc giả thông cảm. Toàn bộ thông tin nhạy cảm đã được loại bỏ và thay bằng template placeholder.

---

## 🔗 Related Repositories / Các Repo Liên Quan

| Repository | Description / Mô tả | Link |
|:-----------|:---------------------|:-----|
| 🧸 **E-commerce Backend** | This repository / Repo hiện tại | You are here ✨ |
| 🤖 **SmartBear IoT Server** | AI-powered smart toy backend / Backend gấu thông minh tích hợp AI | [DesignABear-SmartBearServer-Showcase](https://github.com/minhtris-peternguyxn/DesignABear-SmartBearServer-Showcase) |
| 📱 **Mobile App** | Flutter mobile application / Ứng dụng di động Flutter | [DesignABear-SmartBearMobileApp-Showcase](https://github.com/minhtris-peternguyxn/DesignABear-SmartBearMobileApp-Showcase) |

---

## 📄 Documentation & Demo / Tài Liệu & Demo

| Resource | Link |
|:---------|:-----|
| 📑 **Project Report / Báo Cáo Đồ Án** | [Google Drive — Coming Soon](#) |
| 🎬 **Video Demo** | [Google Drive — Coming Soon](#) |
| 🖼️ **System Screenshots / Ảnh Hệ Thống** | [Google Drive — Coming Soon](#) |
| 📊 **API Documentation (Swagger)** | Available at `/swagger` when running locally |

---

# 🇬🇧 English

## Overview

**DesignABear** is a full-stack e-commerce platform that allows customers to design and customize their own teddy bears — choosing base models, sizes, accessories, AI-powered smart chips, and personalized details. The system handles the entire lifecycle from product browsing → custom build → checkout → payment → manufacturing → quality control → shipping.

This repository contains the **backend API server**, built with a clean 3-layer architecture on .NET 8.

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────┐
│                    WebAPI Layer                          │
│  Controllers · Middleware · Auth · Swagger               │
├─────────────────────────────────────────────────────────┤
│                   Services Layer                         │
│  Business Logic · DTOs · AutoMapper · Validation         │
├─────────────────────────────────────────────────────────┤
│                 Repositories Layer                        │
│  Unit of Work · Generic Repository · EF Core · Models    │
├─────────────────────────────────────────────────────────┤
│              Infrastructure / External                   │
│  PostgreSQL · Redis · Supabase · PayOS · GHTK · SMTP     │
└─────────────────────────────────────────────────────────┘
```

## 🛠️ Tech Stack

### Core Framework
| Technology | Version | Purpose |
|:-----------|:--------|:--------|
| **.NET** | 8.0 LTS | Web API runtime |
| **ASP.NET Core** | 8.0 | REST API framework |
| **Entity Framework Core** | 8.x | ORM & database migrations |
| **C#** | 12 | Primary language |

### Data & Caching
| Technology | Purpose |
|:-----------|:--------|
| **PostgreSQL 16** | Primary relational database |
| **Redis** | Distributed caching, view count tracking, session locks |
| **Supabase Storage** | Media/image CDN & file uploads |

### Payments & Logistics
| Technology | Purpose |
|:-----------|:--------|
| **PayOS** | Vietnamese payment gateway (QR code / bank transfer) |
| **GHTK (Giaohangtietkiem)** | Domestic shipping fee calculation & order fulfillment |

### Authentication & Security
| Technology | Purpose |
|:-----------|:--------|
| **JWT Bearer Tokens** | Stateless authentication |
| **Google OAuth 2.0** | Social login |
| **BCrypt** | Password hashing |
| **OTP via Email** | Account verification |

### DevOps & Tooling
| Technology | Purpose |
|:-----------|:--------|
| **Docker & Docker Compose** | Containerized deployment |
| **Swagger / OpenAPI** | Interactive API documentation |
| **AutoMapper** | Object-to-object mapping |
| **xUnit** | Unit & integration testing |

## 📐 Design Patterns

| Pattern | Implementation |
|:--------|:---------------|
| **Repository Pattern** | Generic + specialized repositories with interfaces |
| **Unit of Work** | Transaction management across multiple repositories |
| **Dependency Injection** | Full DI container with scoped services |
| **Result Pattern** | `Result<T>` for consistent API responses |
| **Options Pattern** | `IOptions<T>` for typed configuration |
| **Middleware Pipeline** | Global exception handling middleware |
| **Background Services** | `IHostedService` for periodic view count sync |

## ✨ Key Features

- 🧸 **Custom Build System** — Design bears with base model, size, accessories, and smart chip
- 🛒 **Full Cart & Checkout** — Race-condition-safe cart with SemaphoreSlim locking
- 💳 **Online Payment** — PayOS integration with webhook-based confirmation
- 🏭 **Manufacturing Pipeline** — Production job tracking (ESP Core + Plush Shell + QC)
- 📦 **Shipping Integration** — GHTK fee calculation and label generation
- 📊 **Inventory Management** — Multi-warehouse stock with reserved quantity tracking
- 🔍 **Product Catalog** — Category/character/collection filters with Redis caching
- ⭐ **Reviews & Ratings** — With photo upload support
- 🎫 **Promotion Engine** — Coupon codes with min-order and usage-limit constraints
- 📈 **Analytics Dashboard** — Revenue reports, top products, daily trends
- 🛡️ **Issue Reporting** — Customer product issue tracking with staff assignment workflow

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 16+](https://www.postgresql.org/download/)
- [Redis](https://redis.io/download) (or Docker)
- [Supabase Account](https://supabase.com/) (for media storage)

### Setup

```bash
# 1. Clone the repository
git clone https://github.com/td7legend/DesignABear-Ecommerce-Showcase.git
cd DesignABear-Ecommerce-Showcase

# 2. Copy the template and fill in your secrets
cp DesignABear.WebAPI/appsettings.template.json DesignABear.WebAPI/appsettings.json
# Edit appsettings.json with your actual credentials

# 3. Restore dependencies
dotnet restore

# 4. Apply database migrations
dotnet ef database update --project DesignABear.Repositories --startup-project DesignABear.WebAPI

# 5. Run the application
dotnet run --project DesignABear.WebAPI
```

### Docker

```bash
docker-compose up -d
```

The API will be available at `http://localhost:7002` and Swagger at `http://localhost:7002/swagger`.

## 📁 Project Structure

```
DesignABear-Ecommerce-Showcase/
├── DesignABear.WebAPI/              # API entry point
│   ├── Controllers/                 # 28 REST controllers
│   ├── Middlewares/                  # Global exception handler
│   ├── Workers/                     # Background services
│   └── Program.cs                   # App configuration & DI
├── DesignABear.Services/            # Business logic layer
│   ├── Services/Implementations/    # 30+ service classes
│   ├── Services/Interfaces/         # Service contracts
│   ├── DTOs/                        # Request & response models
│   ├── Configurations/              # Typed settings classes
│   └── Common/                      # Result pattern, exceptions
├── DesignABear.Repositories/        # Data access layer
│   ├── Data/                        # EF Core DbContext & seeding
│   ├── Models/                      # Entity models & constants
│   ├── Repositories/                # Generic + specialized repos
│   ├── UnitOfWork/                  # Transaction management
│   ├── Migrations/                  # EF Core migrations
│   └── Integrations/               # External API clients (GHTK)
├── DesignABear.Tests/               # xUnit test project
├── docker-compose.yml               # Container orchestration
└── toys_ecommerce_be.sln            # Solution file
```

## 🧪 Running Tests

```bash
dotnet test
```

---

# 🇻🇳 Tiếng Việt

## Tổng Quan

**DesignABear** là nền tảng thương mại điện tử full-stack cho phép khách hàng thiết kế và tùy chỉnh gấu bông của riêng mình — chọn mẫu gấu, kích cỡ, phụ kiện, chip AI thông minh và các chi tiết cá nhân hóa. Hệ thống quản lý toàn bộ vòng đời từ duyệt sản phẩm → tạo bản thiết kế → thanh toán → sản xuất → kiểm tra chất lượng (QC) → vận chuyển.

Repository này chứa **backend API server**, được xây dựng với kiến trúc 3 lớp trên .NET 8.

## 🏗️ Kiến Trúc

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

## 🛠️ Công Nghệ Sử Dụng

### Nền Tảng Chính
| Công nghệ | Phiên bản | Mục đích |
|:-----------|:----------|:---------|
| **.NET** | 8.0 LTS | Runtime cho Web API |
| **ASP.NET Core** | 8.0 | Framework xây dựng REST API |
| **Entity Framework Core** | 8.x | ORM & database migrations |
| **C#** | 12 | Ngôn ngữ chính |

### Dữ Liệu & Cache
| Công nghệ | Mục đích |
|:-----------|:---------|
| **PostgreSQL 16** | Cơ sở dữ liệu quan hệ chính |
| **Redis** | Cache phân tán, theo dõi lượt xem, khóa session |
| **Supabase Storage** | CDN lưu trữ media/hình ảnh |

### Thanh Toán & Vận Chuyển
| Công nghệ | Mục đích |
|:-----------|:---------|
| **PayOS** | Cổng thanh toán Việt Nam (QR / chuyển khoản) |
| **GHTK** | Tính phí vận chuyển & quản lý đơn giao hàng |

### Xác Thực & Bảo Mật
| Công nghệ | Mục đích |
|:-----------|:---------|
| **JWT Bearer Tokens** | Xác thực không trạng thái (stateless) |
| **Google OAuth 2.0** | Đăng nhập bằng Google |
| **BCrypt** | Mã hóa mật khẩu |
| **OTP qua Email** | Xác minh tài khoản |

### DevOps & Công Cụ
| Công nghệ | Mục đích |
|:-----------|:---------|
| **Docker & Docker Compose** | Triển khai containerized |
| **Swagger / OpenAPI** | Tài liệu API tương tác |
| **AutoMapper** | Mapping đối tượng tự động |
| **xUnit** | Unit test & integration test |

## 📐 Design Patterns Áp Dụng

| Pattern | Triển Khai |
|:--------|:-----------|
| **Repository Pattern** | Generic + specialized repositories có interface |
| **Unit of Work** | Quản lý transaction xuyên suốt nhiều repository |
| **Dependency Injection** | DI container đầy đủ với scoped services |
| **Result Pattern** | `Result<T>` cho response API nhất quán |
| **Options Pattern** | `IOptions<T>` cho cấu hình có kiểu dữ liệu |
| **Middleware Pipeline** | Middleware xử lý exception toàn cục |
| **Background Services** | `IHostedService` cho đồng bộ view count định kỳ |

## ✨ Tính Năng Nổi Bật

- 🧸 **Hệ thống Build tuỳ chỉnh** — Thiết kế gấu với mẫu cơ sở, kích cỡ, phụ kiện và chip AI
- 🛒 **Giỏ hàng & Thanh toán** — Giỏ hàng chống race-condition bằng SemaphoreSlim
- 💳 **Thanh toán trực tuyến** — Tích hợp PayOS với xác nhận qua webhook
- 🏭 **Quy trình sản xuất** — Theo dõi công đoạn (ESP Core + Plush Shell + QC)
- 📦 **Tích hợp vận chuyển** — Tính phí GHTK và in nhãn tự động
- 📊 **Quản lý tồn kho** — Đa kho với theo dõi số lượng đặt trước
- 🔍 **Catalog sản phẩm** — Lọc theo danh mục/nhân vật/bộ sưu tập, cache Redis
- ⭐ **Đánh giá & Xếp hạng** — Hỗ trợ upload ảnh đánh giá
- 🎫 **Hệ thống khuyến mãi** — Mã giảm giá với ràng buộc đơn tối thiểu & giới hạn sử dụng
- 📈 **Dashboard phân tích** — Báo cáo doanh thu, sản phẩm bán chạy, xu hướng hàng ngày
- 🛡️ **Báo cáo sự cố** — Theo dõi vấn đề sản phẩm với quy trình phân công nhân viên

## 🚀 Cài Đặt & Chạy

### Yêu Cầu

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 16+](https://www.postgresql.org/download/)
- [Redis](https://redis.io/download) (hoặc dùng Docker)
- [Tài khoản Supabase](https://supabase.com/) (để lưu trữ media)

### Hướng Dẫn

```bash
# 1. Clone repository
git clone https://github.com/td7legend/DesignABear-Ecommerce-Showcase.git
cd DesignABear-Ecommerce-Showcase

# 2. Copy template và điền thông tin của bạn
cp DesignABear.WebAPI/appsettings.template.json DesignABear.WebAPI/appsettings.json
# Chỉnh sửa appsettings.json với credentials thực tế

# 3. Khôi phục dependencies
dotnet restore

# 4. Áp dụng database migrations
dotnet ef database update --project DesignABear.Repositories --startup-project DesignABear.WebAPI

# 5. Chạy ứng dụng
dotnet run --project DesignABear.WebAPI
```

### Docker

```bash
docker-compose up -d
```

API sẽ chạy tại `http://localhost:7002` và Swagger tại `http://localhost:7002/swagger`.

## 📁 Cấu Trúc Dự Án

```
DesignABear-Ecommerce-Showcase/
├── DesignABear.WebAPI/              # Entry point của API
│   ├── Controllers/                 # 28 REST controllers
│   ├── Middlewares/                  # Xử lý exception toàn cục
│   ├── Workers/                     # Background services
│   └── Program.cs                   # Cấu hình ứng dụng & DI
├── DesignABear.Services/            # Tầng logic nghiệp vụ
│   ├── Services/Implementations/    # 30+ service classes
│   ├── Services/Interfaces/         # Service contracts
│   ├── DTOs/                        # Request & response models
│   ├── Configurations/              # Typed settings classes
│   └── Common/                      # Result pattern, exceptions
├── DesignABear.Repositories/        # Tầng truy xuất dữ liệu
│   ├── Data/                        # EF Core DbContext & seeding
│   ├── Models/                      # Entity models & constants
│   ├── Repositories/                # Generic + specialized repos
│   ├── UnitOfWork/                  # Quản lý transaction
│   ├── Migrations/                  # EF Core migrations
│   └── Integrations/               # External API clients (GHTK)
├── DesignABear.Tests/               # xUnit test project
├── docker-compose.yml               # Container orchestration
└── toys_ecommerce_be.sln            # Solution file
```

## 🧪 Chạy Tests

```bash
dotnet test
```

---

<div align="center">

## 👥 Team

**FPT University HCM — Capstone Project Spring 2026**

Made with ❤️ by the DesignABear Team

</div>

---

<div align="center">
<sub>⭐ If you found this project useful, please consider giving it a star!</sub>
<br/>
<sub>⭐ Nếu bạn thấy dự án này hữu ích, hãy cho chúng tôi một ngôi sao nhé!</sub>
</div>