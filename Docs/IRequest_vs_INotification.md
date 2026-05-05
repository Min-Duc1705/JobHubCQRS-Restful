# IRequest vs INotification trong MediatR

## Tổng quan

MediatR là thư viện triển khai **Mediator Pattern** cho .NET. Nó cung cấp 2 cơ chế giao tiếp hoàn toàn khác nhau:

| | `IRequest<T>` | `INotification` |
|---|---|---|
| **Mô hình** | Request/Response (Hỏi-Đáp) | Publish/Subscribe (Phát-Nghe) |
| **Số Handler** | **Đúng 1** | **0 đến N** |
| **Trả về giá trị** | ✅ Có (`T`) | ❌ Không (`void`) |
| **Sender biết kết quả** | ✅ Biết ngay | ❌ Không biết |
| **Dùng cho** | Command / Query | Domain Event |
| **Nếu thiếu Handler** | ❌ Lỗi runtime | ✅ Không sao |
| **Nếu có 2+ Handler** | ❌ Lỗi runtime | ✅ Bình thường |

---

## 1. IRequest — "Câu hỏi/Lệnh cần câu trả lời"

### Bản chất

`IRequest<T>` là cơ chế **1-1**: 1 người gửi → 1 người xử lý → 1 kết quả trả về.

Giống như bạn gọi điện thoại cho đồng nghiệp để hỏi "Dữ liệu đã xong chưa?" và **chờ câu trả lời** trước khi làm việc tiếp.

### Cú pháp

```csharp
// 1. Định nghĩa Request (Query hoặc Command)
public record GetJobByIdQuery(int Id) : IQuery<JobPostDto>;
//                                      ↑ IQuery<T> kế thừa IRequest<ApiResponse<T>>

// 2. Phải có ĐÚNG 1 Handler
public class GetJobByIdQueryHandler : IQueryHandler<GetJobByIdQuery, JobPostDto>
{
    public async Task<ApiResponse<JobPostDto>> Handle(
        GetJobByIdQuery request,
        CancellationToken cancellationToken)
    {
        // Xử lý và trả về kết quả
        return new ApiSuccessResult<JobPostDto>(dto);
    }
}

// 3. Gọi từ Controller
var result = await _mediator.Send(new GetJobByIdQuery(id));
//           ↑ .Send() — trả về kết quả từ Handler
```

### Quy tắc bắt buộc

```
❌ Không có Handler     → InvalidOperationException: "No handler registered for..."
❌ Có 2+ Handler        → InvalidOperationException: "Multiple handlers registered for..."
✅ Đúng 1 Handler       → Hoạt động bình thường
```

### Ứng dụng trong JobHub

```csharp
// QUERY — Lấy dữ liệu
public record GetJobsQuery(int Page, int PageSize)     : IQuery<PagedResult<JobPostDto>>;
public record GetJobByIdQuery(int Id)                  : IQuery<JobPostDto>;
public record SearchJobsQuery(string Keyword)           : IQuery<List<JobPostDto>>;

// COMMAND — Thực hiện hành động
public record CreateJobCommand(string Title, decimal Salary)   : ICommand<int>;
public record UpdateJobCommand(int Id, string Title)           : ICommand<JobPostDto>;
public record DeleteJobCommand(int Id)                         : ICommand;
```

---

## 2. INotification — "Thông báo, không cần trả lời"

### Bản chất

`INotification` là cơ chế **1-nhiều**: 1 người phát → 0 hoặc N người lắng nghe → **không có gì trả về**.

Giống như đài phát thanh phát sóng tin tức. Đài không quan tâm có bao nhiêu radio đang nghe, và các radio nghe xong cũng không phản hồi lại cho đài.

### Cú pháp

```csharp
// 1. Định nghĩa Event (sự kiện đã xảy ra)
public record JobPostedEvent(Guid Id, int JobId, string Title) : IDomainEvent;
//                                                               ↑ kế thừa INotification

// 2. Có thể có 0, 1, 2, 3... Handler — tất cả đều OK
public class SendEmailOnJobPosted : IDomainEventHandler<JobPostedEvent>
{
    public async Task Handle(JobPostedEvent notification, CancellationToken ct)
    {
        // Gửi email thông báo cho HR
        await _emailService.SendAsync("hr@company.com", $"Có job mới: {notification.Title}");
    }
}

public class UpdateSearchIndexOnJobPosted : IDomainEventHandler<JobPostedEvent>
{
    public async Task Handle(JobPostedEvent notification, CancellationToken ct)
    {
        // Cập nhật Elasticsearch
        await _searchService.IndexAsync(notification.JobId);
    }
}

public class WriteAuditLogOnJobPosted : IDomainEventHandler<JobPostedEvent>
{
    public async Task Handle(JobPostedEvent notification, CancellationToken ct)
    {
        // Ghi audit log
        await _auditService.LogAsync($"Job {notification.JobId} được đăng lúc {DateTime.Now}");
    }
}

// 3. Phát sự kiện từ Handler chính
await _mediator.Publish(new JobPostedEvent(Guid.NewGuid(), job.Id, job.Title));
//             ↑ .Publish() — không chờ, không nhận kết quả
```

### Quy tắc

```
✅ Không có Handler     → Không lỗi, sự kiện phát đi nhưng không ai xử lý
✅ Có 1 Handler         → Handler đó chạy
✅ Có 2, 3, N Handler   → Tất cả chạy tuần tự (mặc định) hoặc song song
```

---

## 3. So sánh luồng xử lý thực tế

### Luồng IRequest (Command)

```
POST /api/jobs
    │
    ▼
JobPostsController.Create()
    │
    ▼ _mediator.Send(new CreateJobCommand(...))
    │
    ▼
CreateJobCommandHandler.Handle()
    ├── Validate dữ liệu
    ├── Tạo Job trong DB
    ├── await _mediator.Publish(new JobPostedEvent(...))  ← Kích hoạt Event
    └── return new ApiSuccessResult<int>(job.Id)
    │
    ▼ (trả về ApiResponse<int>)
Controller nhận kết quả → StatusCode(201, result)
    │
    ▼
Client nhận { "data": 5, "statusCode": 201, "isSucceeded": true }
```

### Luồng INotification (Domain Event) — chạy song song với luồng trên

```
JobPostedEvent được publish
    │
    ├──▶ SendEmailOnJobPosted.Handle()       → Gửi email HR
    ├──▶ UpdateSearchIndexOnJobPosted.Handle() → Cập nhật search
    └──▶ WriteAuditLogOnJobPosted.Handle()   → Ghi audit log

(3 handler chạy độc lập, thất bại của 1 handler không ảnh hưởng handler khác
 và không ảnh hưởng response trả về cho client)
```

---

## 4. Tại sao tách Domain Event?

### ❌ Cách viết KHÔNG dùng Domain Event (Code bị dính chùm)

```csharp
public class CreateJobCommandHandler : ICommandHandler<CreateJobCommand, int>
{
    public async Task<ApiResponse<int>> Handle(CreateJobCommand request, CancellationToken ct)
    {
        var job = new JobPost { Title = request.Title };
        _db.JobPosts.Add(job);
        await _uow.SaveChangesAsync(ct);

        // ❌ Logic phụ nhét thẳng vào Handler chính — vi phạm SRP
        await _emailService.SendAsync("hr@company.com", "Job mới");
        await _searchService.IndexAsync(job.Id);
        await _auditService.LogAsync($"Job {job.Id} created");

        return new ApiSuccessResult<int>(job.Id);
    }
}
```

**Vấn đề:**
- Handler biết quá nhiều thứ (`EmailService`, `SearchService`, `AuditService`)
- Muốn thêm "Thông báo Slack khi có Job mới" → phải sửa Handler này
- Muốn bỏ Elasticsearch → phải sửa Handler này
- Test phức tạp vì phải mock 4 dependencies

### ✅ Cách viết ĐÚNG với Domain Event (Loosely Coupled)

```csharp
public class CreateJobCommandHandler : ICommandHandler<CreateJobCommand, int>
{
    public async Task<ApiResponse<int>> Handle(CreateJobCommand request, CancellationToken ct)
    {
        var job = new JobPost { Title = request.Title };
        _db.JobPosts.Add(job);
        await _uow.SaveChangesAsync(ct);

        // ✅ Chỉ phát sự kiện — không quan tâm ai xử lý
        await _mediator.Publish(new JobPostedEvent(Guid.NewGuid(), job.Id, job.Title), ct);

        return new ApiSuccessResult<int>(job.Id);
    }
}
```

**Lợi ích:**
- Handler chính chỉ làm 1 việc: tạo Job
- Muốn thêm Slack → tạo thêm `SlackNotifyOnJobPosted` **mà không sửa gì cả**
- Muốn bỏ Elasticsearch → xóa `UpdateSearchIndexOnJobPosted` **mà không sửa gì cả**
- Test dễ, chỉ cần mock `IMediator.Publish`

---

## 5. Khi nào dùng cái nào?

| Tình huống | Dùng |
|---|---|
| Lấy danh sách Job | `IRequest` (Query) |
| Tạo Job mới | `IRequest` (Command) |
| Cập nhật Job | `IRequest` (Command) |
| Xóa Job | `IRequest` (Command) |
| Job vừa được đăng → gửi email | `INotification` (Domain Event) |
| Ứng viên nộp CV → thông báo HR | `INotification` (Domain Event) |
| Phỏng vấn kết thúc → cập nhật trạng thái + gửi kết quả | `INotification` (Domain Event) |
| Thanh toán thành công → cập nhật 5 hệ thống | `INotification` (Domain Event) |

---

## 6. Sơ đồ tổng thể trong JobHub

```
Client
  │
  ▼
Controller (HTTP Layer)
  │ _mediator.Send() hoặc _mediator.Publish()
  ▼
MediatR (Trạm điều phối)
  │
  ├── IRequest ──────────────▶ 1 CommandHandler / QueryHandler
  │                                   │
  │                                   ▼
  │                           ApiResponse<T> trả về Controller
  │
  └── INotification ──────────▶ Handler 1 (Email)
                         │────▶ Handler 2 (Search Index)
                         └────▶ Handler 3 (Audit Log)
                               (không trả về gì, chạy độc lập)
```
