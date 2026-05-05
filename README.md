# 🏢 JobHub CQRS API

<div align="center">

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![Serilog](https://img.shields.io/badge/Serilog-Logging-1E90FF?style=for-the-badge)
![MediatR](https://img.shields.io/badge/MediatR-CQRS-orange?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**API tuyển dụng việc làm được xây dựng trên ASP.NET Core 8, áp dụng mô hình CQRS, kiến trúc Vertical Slice và các nguyên tắc Clean Architecture.**

</div>

---

## 📋 Mục Lục

- [Tổng Quan](#-tổng-quan)
- [Kiến Trúc](#-kiến-trúc)
- [Tính Năng](#-tính-năng)
- [Công Nghệ Sử Dụng](#-công-nghệ-sử-dụng)
- [Cấu Trúc Dự Án](#-cấu-trúc-dự-án)
- [Hướng Dẫn Cài Đặt](#-hướng-dẫn-cài-đặt)
- [Cấu Hình](#-cấu-hình)
- [API Endpoints](#-api-endpoints)
- [Các Mẫu Thiết Kế](#-các-mẫu-thiết-kế)
- [Tác Giả](#-tác-giả)

---

## 🌟 Tổng Quan

**JobHub CQRS API** là một dịch vụ backend cho nền tảng tuyển dụng việc làm, kết nối nhà tuyển dụng và ứng viên. Dự án được thiết kế từ đầu nhằm thể hiện các nguyên tắc kỹ thuật phần mềm nâng cao:

- **CQRS** (Command Query Responsibility Segregation) — tách biệt hoàn toàn luồng đọc và ghi thông qua MediatR
- **Vertical Slice Architecture** — tổ chức code theo tính năng nghiệp vụ thay vì theo tầng kỹ thuật
- **Repository + Unit of Work** — trừu tượng hóa tầng truy cập dữ liệu, dễ kiểm thử và bảo trì
- **Custom Identity** — hệ thống xác thực tùy chỉnh với entity `AppUser` và `AppRole` riêng
- **Structured Logging** — ghi log có cấu trúc với Serilog, đính kèm metadata môi trường, tiến trình và luồng

---

## 🏛️ Kiến Trúc

Ứng dụng được tổ chức theo **Vertical Slice**, mỗi tính năng (ví dụ: `UserCQRS`, `JobCQRS`) là một module độc lập nằm trong thư mục `Features/`. Mỗi slice có cấu trúc nội bộ thống nhất:

```
Feature/
├── Commands/          # Phía ghi: Create, Update, Delete
│   └── CreateXxx/
│       ├── CreateXxxCommand.cs           # IRequest — đầu vào của lệnh
│       ├── CreateXxxCommandHandler.cs    # Logic nghiệp vụ xử lý lệnh
│       └── CreateXxxCommandValidator.cs  # Quy tắc kiểm tra (FluentValidation)
├── Queries/           # Phía đọc: GetXxx, GetAllXxx
├── DTOs/              # Đối tượng truyền dữ liệu (Request / Response)
└── Events/            # Domain events (mở rộng trong tương lai)
```

### Luồng Xử Lý Request

```
HTTP Request
    │
    ▼
[Controller]  — mỏng, chỉ dispatch qua MediatR
    │
    ▼
[CommandHandler / QueryHandler]  — toàn bộ logic nghiệp vụ
    │  sử dụng Repository & Unit of Work
    ▼
[Repository]  ──►  [JobHubDbContext]  ──►  [PostgreSQL]
    │
    ▼
[AutoMapper]  ──►  Response DTO
    │
    ▼
[ApiResponse<T>]  ──►  HTTP Response
```

---

## ✨ Tính Năng

| Domain | Mô tả |
|--------|-------|
| 👤 **Người dùng** | Tạo và quản lý tài khoản, xác thực qua Identity tùy chỉnh |
| 🔐 **Xác thực** | Đăng nhập, đăng ký với mật khẩu được mã hóa (`IPasswordHasher`) |
| 🏢 **Công ty** | Hồ sơ công ty liên kết với danh sách việc làm |
| 💼 **Việc làm** | Đăng tin tuyển dụng với bộ lọc (cấp độ, địa điểm, lương, kỹ năng) |
| 📄 **Hồ sơ** | Nộp hồ sơ ứng tuyển gắn với người dùng và vị trí tuyển dụng |
| 🛠️ **Kỹ năng** | Danh mục kỹ năng đính kèm theo từng việc làm |
| 📧 **Đăng ký nhận tin** | Quản lý đăng ký nhận thông báo việc làm qua email |
| 👥 **Vai trò** | Phân quyền người dùng theo vai trò (RBAC) |

---

## 🛠️ Công Nghệ Sử Dụng

| Tầng | Công nghệ |
|------|-----------|
| **Framework** | ASP.NET Core 8 (`Microsoft.NET.Sdk.Web`) |
| **Ngôn ngữ** | C# 12 với Nullable Reference Types bật sẵn |
| **ORM** | Entity Framework Core 8 + Npgsql (PostgreSQL) |
| **CQRS Bus** | MediatR 14 |
| **Kiểm tra dữ liệu** | FluentValidation 12 (DI extensions) |
| **Ánh xạ đối tượng** | AutoMapper 16 |
| **Xác thực & phân quyền** | ASP.NET Core Identity + EF Core store |
| **Logging** | Serilog (Console + Rolling File) với enricher môi trường/tiến trình/luồng |
| **Tài liệu API** | Swagger / Swashbuckle |
| **Cơ sở dữ liệu** | PostgreSQL 16 (chạy qua Docker) |
| **Container hóa** | Docker Compose |

---

## 📁 Cấu Trúc Dự Án

```
JobHubCQRS/
│
├── Common/                        # Hạ tầng dùng chung & cross-cutting concerns
│   ├── Audit/                     # Hỗ trợ audit metadata
│   ├── Domains/                   # Entity base (EntityAuditBase<T>, IDomainEntity)
│   ├── Exceptions/                # Các loại exception tùy chỉnh
│   ├── Logging/                   # Cấu hình bootstrap Serilog
│   ├── Mappings/                  # AutoMapper MappingProfile
│   ├── Message/                   # Abstraction ICommand / IQuery / ICommandHandler
│   ├── Repositories/              # Contract IRepository<T> dùng chung
│   ├── Response/                  # ApiResponse<T>, ApiSuccessResult, ApiErrorResult
│   └── UnitOfWork/                # Interface IUnitOfWork
│
├── Configuration/                 # Cấu hình entity theo Fluent API (EF Core)
│
├── Controllers/                   # Controller mỏng — chỉ nhận request và dispatch MediatR
│
├── Data/                          # JobHubDbContext (EF Core + Identity)
│
├── Entities/                      # Domain entity
│   ├── Identity/                  # AppUser, AppRole (entity Identity tùy chỉnh)
│   ├── Job.cs
│   ├── Company.cs
│   ├── Resume.cs
│   ├── Skill.cs
│   └── Subscriber.cs
│
├── Enums/                         # Enum dùng chung (VD: LevelEnum)
│
├── Extensions/                    # Extension methods cho DI và middleware pipeline
│   ├── ServiceExtensions.cs       # Đăng ký DB, Identity, MediatR, AutoMapper
│   └── ApplicationExtensions.cs  # Cấu hình middleware pipeline
│
├── Features/                      # Module tính năng theo Vertical Slice
│   ├── AuthCQRS/
│   ├── CompanyCQRS/
│   ├── JobCQRS/
│   ├── ResumeCQRS/
│   ├── RoleCQRS/
│   ├── SkillCQRS/
│   ├── SubscriberCQRS/
│   └── UserCQRS/
│
├── Repositories/                  # Triển khai Repository cụ thể
│   ├── Interface/
│   └── UserRepository.cs
│
├── appsettings.json               # Cấu hình ứng dụng
├── appsettings.Development.json   # Ghi đè cho môi trường Development
├── docker-compose.yml             # Định nghĩa container PostgreSQL
└── Program.cs                     # Điểm khởi động ứng dụng
```

---

## 🚀 Hướng Dẫn Cài Đặt

### Yêu Cầu

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [Git](https://git-scm.com/)

### Bước 1 — Clone dự án

```bash
git clone https://github.com/your-username/JobHubCQRS.git
cd JobHubCQRS
```

### Bước 2 — Khởi động cơ sở dữ liệu

Chạy PostgreSQL 16 bằng Docker Compose:

```bash
docker-compose up -d
```

Container `jobhub_postgres` sẽ được tạo với:
- **Database:** `JobHubDb`
- **Port:** `5432`
- **Volume:** `postgres_data` (dữ liệu được giữ lại khi restart)

### Bước 3 — Áp dụng Migration

```bash
dotnet ef database update
```

### Bước 4 — Chạy ứng dụng

```bash
dotnet run
```

Ứng dụng sẽ khởi động tại:
- **HTTP:** `http://localhost:5000`
- **Swagger UI:** `http://localhost:5000/swagger`

---

## ⚙️ Cấu Hình

### `appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=JobHubDb;Username=postgres;Password=yourpassword"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Debug",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      {
        "Name": "File",
        "Args": {
          "path": "logs/jobhub-.log",
          "rollingInterval": "Day",
          "retainedFileCountLimit": 30
        }
      }
    ],
    "Enrich": ["FromLogContext", "WithMachineName", "WithProcessId", "WithThreadId"],
    "Properties": {
      "Application": "JobHubCQRS"
    }
  }
}
```

> ⚠️ **Bảo mật:** Không commit thông tin đăng nhập thật lên source control. Hãy dùng biến môi trường hoặc [.NET User Secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets) trong môi trường phát triển.

---

## 📡 API Endpoints

Tất cả URL đều theo quy ước chữ thường (`LowercaseUrls = true`).

| Phương thức | Endpoint | Mô tả |
|-------------|----------|-------|
| `POST` | `/api/users` | Tạo tài khoản người dùng mới |
| `GET` | `/api/users/{id}` | Lấy thông tin người dùng theo ID |
| `POST` | `/api/auth/login` | Đăng nhập và nhận token |
| `GET` | `/api/jobs` | Danh sách việc làm đang tuyển |
| `POST` | `/api/jobs` | Đăng tin tuyển dụng mới |
| `GET` | `/api/jobs/{id}` | Chi tiết một vị trí tuyển dụng |
| `GET` | `/api/companies` | Danh sách công ty |
| `POST` | `/api/resumes` | Nộp hồ sơ ứng tuyển |

> 📖 Tài liệu đầy đủ và tương tác tại Swagger: `/swagger`

---

## 🎨 Các Mẫu Thiết Kế

### CQRS với MediatR

Lệnh ghi và truy vấn đọc được tách biệt hoàn toàn thông qua các kiểu request của MediatR:

```csharp
// Command (lệnh ghi)
public record CreateUserCommand : ICommand<UserResponse>
{
    public string FirstName   { get; init; }
    public string LastName    { get; init; }
    public string Email       { get; init; }
    public string Password    { get; init; }
    public string PhoneNumber { get; init; }
}

// Handler xử lý lệnh
public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, UserResponse>
{
    public async Task<ApiResponse<UserResponse>> Handle(
        CreateUserCommand request, CancellationToken cancellationToken)
    {
        // 1. Kiểm tra email đã tồn tại
        // 2. Mã hóa mật khẩu qua IPasswordHasher<AppUser>
        // 3. Lưu vào DB qua IUserRepository + IUnitOfWork
        // 4. Ánh xạ entity → DTO qua AutoMapper
        // 5. Trả về ApiSuccessResult<UserResponse>
    }
}
```

### Repository + Unit of Work

```csharp
// Đăng ký Scoped — dùng chung DbContext trong cùng một request
services.AddScoped<IUnitOfWork>(provider =>
    provider.GetRequiredService<JobHubDbContext>());

services.AddScoped<IUserRepository, UserRepository>();
```

### Phong bì API Response thống nhất

Tất cả endpoint trả về cùng một cấu trúc `ApiResponse<T>`:

```json
{
  "isSuccess": true,
  "message": "Tạo tài khoản thành công",
  "data": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "fullName": "Nguyễn Văn A",
    "email": "a@example.com"
  }
}
```

### Structured Logging với Serilog

Mỗi handler ghi log theo cấu trúc BEGIN/END để theo dõi toàn bộ luồng xử lý:

```csharp
_logger.LogInformation("BEGIN {MethodName} - Email: {Email}", MethodName, request.Email);
// ... xử lý nghiệp vụ ...
_logger.LogInformation("END {MethodName} - Created UserId: {UserId}", MethodName, user.Id);
```

Log được ghi đồng thời ra **Console** và **file hàng ngày** (rolling) tại `logs/`, đính kèm metadata: `MachineName`, `ProcessId`, `ThreadId`.

---

## 👤 Tác Giả

**[Tên của bạn]**

- 🎓 Sinh viên đại học, đam mê kiến trúc phần mềm và phát triển backend
- 💼 [LinkedIn](https://linkedin.com/in/your-profile)
- 🐙 [GitHub](https://github.com/your-username)

---

<div align="center">

⭐ Nếu dự án này hữu ích, hãy để lại một ngôi sao nhé!

Được xây dựng với ❤️ và ASP.NET Core 8

</div>
