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

[![Tiếng Việt Version](https://img.shields.io/badge/Language-Tiếng_Việt-red?style=for-the-badge&logo=translate)](./README.vi.md)

---

</div>

## 📖 Project Overview

**DesignABear** is a full-stack e-commerce platform that allows customers to design and customize their own teddy bears — choosing base models, sizes, accessories, AI-powered smart chips, and personalized details. The system handles the entire lifecycle from product browsing → custom build → checkout → payment → manufacturing → quality control → shipping.

*This repository contains the **backend API server**, built with a clean 3-layer architecture on .NET 8.*

---

## 🚀 Portfolio & Development Status

> **🔒 Showcase Notice:** 
> This is a **public showcase** version of the DesignABear E-commerce backend, originally developed in a **private repository** during the Spring 2026 Capstone Project at FPT University HCM. As the original repo is private, commit history is not available here. This repository is maintained as a personal job application portfolio demo. Following the graduation thesis defense, this project is being solely maintained, completed, and developed by **Tri Nguyen Minh** (@minhtris-peternguyxn).

### 📐 Architecture Shift

The hosting infrastructure has been modernized to transition away from the original GCP virtual machines to a serverless and managed cloud setup (Vercel, Render, Supabase, and Upstash/Redis).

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

## ✨ Key Features

- 🧸 **Custom Build System** — Design bears with base model, size, accessories, and smart chip.
- 🛒 **Full Cart & Checkout** — Race-condition-safe cart with `SemaphoreSlim` locking.
- 💳 **Online Payment** — PayOS integration with webhook-based confirmation.
- 🏭 **Manufacturing Pipeline** — Production job tracking (ESP Core + Plush Shell + QC).
- 📦 **Shipping Integration** — GHTK fee calculation and label generation.
- 📊 **Inventory Management** — Multi-warehouse stock with reserved quantity tracking.
- 🔍 **Product Catalog** — Category/character/collection filters with Redis caching.
- ⭐ **Reviews & Ratings** — Support photo uploads.
- 🎫 **Promotion Engine** — Coupon codes with min-order and usage-limit constraints.
- 📈 **Analytics Dashboard** — Revenue reports, top products, daily trends.
- 🛡️ **Issue Reporting** — Customer product issue tracking with staff assignment workflow.

---

## 🏗️ Architecture & Project Structure

### Layer Architecture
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

### Folder Structure
```
DesignABear-Ecommerce-Showcase/
├── DesignABear.WebAPI/              # API entry point (Controllers, Middlewares, Workers, Program.cs)
├── DesignABear.Services/            # Business logic layer (Services, DTOs, Mapping, Configurations)
├── DesignABear.Repositories/        # Data access layer (DbContext, Models, Repositories, UnitOfWork)
├── DesignABear.Tests/               # Unit & integration testing project (xUnit)
├── docker-compose.yml               # Container orchestration
└── toys_ecommerce_be.sln            # Solution file
```

---

## 🛠️ Tech Stack

### Core Framework & Backend
- **Language**: C# 12 (.NET 8.0 LTS)
- **Web API**: ASP.NET Core
- **ORM**: Entity Framework Core 8
- **Database**: PostgreSQL 16
- **Caching**: Redis (Distributed cache, view tracking, session locks)
- **Object Mapping**: AutoMapper

### Integrations & Services
- **Cloud Storage**: Supabase Storage
- **Payment Gateway**: PayOS (Vietnamese QR Code/Bank Transfer)
- **Logistics**: GHTK (Giaohangtietkiem API)
- **Mailing**: SMTP (Gmail App Passwords)
- **Auth**: JWT Bearer Tokens & Google OAuth 2.0
- **DevOps**: Docker & Docker Compose
- **Testing**: xUnit

---

## 📐 Design Patterns Applied

- **Repository Pattern**: Generic + specialized repositories with interfaces.
- **Unit of Work**: Transaction management across multiple repositories.
- **Dependency Injection**: Scoped/Transient/Singleton service registrations.
- **Result Pattern**: Uniform `Result<T>` wrapper for consistent API responses.
- **Options Pattern**: Typed configuration settings using `IOptions<T>`.
- **Middleware Pipeline**: Global exception handling.
- **Background Services**: `IHostedService` for periodic view count sync.

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 16+](https://www.postgresql.org/download/)
- [Redis](https://redis.io/download) (or Docker)
- [Supabase Account](https://supabase.com/)

### Running Locally
```bash
# 1. Clone the repository
git clone https://github.com/minhtris-peternguyxn/DesignABear-Ecommerce-Showcase.git
cd DesignABear-Ecommerce-Showcase

# 2. Setup your local secrets file (Outside the git repository)
# Place 'dab_ecommerce.appsettings.secrets.json' in the parent directory

# 3. Restore dependencies
dotnet restore

# 4. Run the application
dotnet run --project DesignABear.WebAPI
```

### Production Setup (Render)
- **Production Setup**: Upload your `dab_ecommerce.appsettings.secrets.json` file via Render's **Advanced Settings > Secret Files** and mount it at `/app/dab_ecommerce.appsettings.secrets.json` to safely inject database and API secrets.

---

## 🔗 Related Repositories & Docs

| Resource | Link |
|:---------|:-----|
| 🌐 **Live Demo Website** | [designabear.shop](https://designabear.shop) (Password: `minhtri10504`) |
| 📑 **Project Assets (Report, Demo, Images)** | [Google Drive Folder](https://drive.google.com/drive/folders/1HyvJ_ja7P2BdN88A7oy6Hs2fxi4oRyQE?usp=sharing) |
| 🧸 **E-commerce Backend** | This repository (English Version) |
| 🤖 **SmartBear IoT Server** | [DesignABear-SmartBearServer-Showcase](https://github.com/minhtris-peternguyxn/DesignABear-SmartBearServer-Showcase) |
| 📱 **Mobile App** | [DesignABear-SmartBearMobileApp-Showcase](https://github.com/minhtris-peternguyxn/DesignABear-SmartBearMobileApp-Showcase) |
| 📄 **API Documentation** | Available at `/swagger` when running locally |

---

<div align="center">

## 👥 Team
**FPT University HCM — Capstone Project Spring 2026**

Made with ❤️ by the DesignABear Team

<sub>⭐ If you found this project useful, please consider giving it a star!</sub>

</div>