# Project Architecture Blueprint
## Queue Management System — ASP.NET Core 8 Clean Architecture

> **Bu sənədin məqsədi:** Bu sənəd `Claude Opus 4.8` tərəfindən oxunacaq və həmin modelin yeni bir layihə (məsələn Warehouse Management System) qurmaq üçün istifadə edəcəyi texniki blueprint-dir. Hər hissə real koddan çıxarılmışdır — heç bir şey güman üzərindən yazılmamışdır.

---

## 1. Purpose of this document

Bu sənəd aşağıdakıları əhatə edir:
- Mövcud QMS layihəsinin **real** Clean Architecture strukturu
- Hər layer-in məqsədi, dependency qaydaları, içindəki fayllar
- Domain entity-lərin tam blueprint-i (real field adları ilə)
- CQRS / MediatR pattern-inin handler-ə qədər izahı
- `DomainSuccess<T>` / `DomainError` result model-i
- Repository pattern-i (open-generic)
- `BaseDbContext` → `DevDbContext` + `TestDbContext` ayrımı
- Global soft-delete query filter mexanizmi
- Audit field-lərinin avtomatik set olunması (`SaveChangesAsync`)
- Migration strategiyası (2 ayrı DbContext, 2 ayrı migration qovluğu)
- Seed data (DevDbInitializer + TestDbContextInitializer)
- Infrastructure services (JWT, CurrentUser, Localization, Email, SMS, File)
- SignalR realtime arxitekturası (QueueHub, QueueGroupNames, IQueueRealtimeNotifier)
- Localization (JSON resource faylları, ILocalizationService)
- API layer (BaseApiController, Respond() method, controller pattern-i)
- Naming conventions
- Yeni modul əlavə etmə addım-addım blueprint-i
- **README və real kod arasındakı fərqlər** (ayrıca bölmə)
- **Claude Opus 4.8 üçün yeni layihə yaratma instruction-ı**

---

## 2. Solution Overview

**Solution faylı:** `QueueManagementSystem.sln`

5 project, 3 solution qovluğu:

```
src/
├── QueueManagementSystem.Core/
│   ├── Domain          (net8.0)      — heç bir xarici asılılıq yoxdur*
│   └── Application     (net8.0)      — yalnız Domain-ə istinad edir
│
├── QueueManagementSystem.Infrastructure/
│   ├── Infrastructure  (net8.0)      — Application + Domain
│   └── Persistance     (net8.0)      — yalnız Application-a istinad edir
│
└── QueueManagementSystem.API/
    └── API             (net8.0.Web)  — Application + Domain + Infrastructure + Persistance
```

*Domain csproj-da JWT, EF Core kimi paketlər var (aşağıda izah olunur).

### NuGet paketlər (csproj-dan çıxarılmış):

**Domain.csproj:**
```xml
Microsoft.AspNetCore.Authentication.JwtBearer 8.0.13
Microsoft.AspNetCore.Authorization 8.0.13
Microsoft.AspNetCore.Http 2.2.0
Microsoft.AspNetCore.Http.Abstractions 2.2.0
Microsoft.EntityFrameworkCore 8.0.12
Microsoft.Extensions.Configuration.Binder 8.0.2
Microsoft.Extensions.DependencyInjection.Abstractions 9.0.0
Microsoft.Extensions.Identity.Core 8.0.12
Microsoft.IdentityModel.Tokens 8.3.0
System.IdentityModel.Tokens.Jwt 8.3.0
```
> ⚠️ WARNING: Domain-də JWT/EF paketlərinin olması Clean Architecture prinsipinə zidd görünsə də, bu `DomainError` class-ında `Microsoft.AspNetCore.Http.StatusCodes` istifadəsi səbəbindən baş verir. Yeni layihədə bu asılılığı qırmaq mümkündür — `DomainError`-u öz status code integer-ləri ilə qurmaq olar.

**Application.csproj:**
```xml
AutoMapper 13.0.1
ClosedXML 0.102.2        (Excel)
CSharpFunctionalExtensions 3.4.3   (IResult<TSuccess, TError> — ÇOX VACİB)
FluentValidation 11.11.0
MediatR 12.4.1
Microsoft.EntityFrameworkCore 8.0.13
Microsoft.ML.OnnxRuntime 1.23.0
SixLabors.ImageSharp 3.1.4
```

**Infrastructure.csproj:**
```xml
MailKit 4.3.0
MediatR 12.4.1
Microsoft.AspNetCore.Authentication.JwtBearer 8.0.13
Microsoft.EntityFrameworkCore.SqlServer 8.0.12
Microsoft.EntityFrameworkCore.Tools 8.0.12
System.IdentityModel.Tokens.Jwt 8.3.0
XAct.Core.PCL 0.0.5014
+ FrameworkReference: Microsoft.AspNetCore.App
```

**Persistance.csproj:**
```xml
Microsoft.EntityFrameworkCore.SqlServer 8.0.12
Microsoft.EntityFrameworkCore.Tools 8.0.12
Microsoft.EntityFrameworkCore.Design 8.0.12
```

**API.csproj:**
```xml
FluentValidation 11.11.0
FluentValidation.AspNetCore 11.3.0
Microsoft.AspNetCore.Authentication.JwtBearer 8.0.13
Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore 8.0.11
Microsoft.AspNetCore.Localization 2.2.0
Microsoft.Extensions.Localization 8.0.11
Swashbuckle.AspNetCore 7.2.0
ClosedXML 0.102.2
```

---

## 3. Layer Dependency Rules

```
Domain
  ↑
Application
  ↑           ↑
Infrastructure  Persistance
       ↑           ↑
         API (bütün layer-lərə istinad edir)
```

### Qaydalar:
| Layer | Asılı ola bilər | Asılı olmamalıdır |
|-------|----------------|-------------------|
| `Domain` | heç kim (ideal olaraq) | Application, Infrastructure, Persistance, API |
| `Application` | Domain | Infrastructure, Persistance, API |
| `Infrastructure` | Application, Domain | Persistance, API |
| `Persistance` | Application (Interface-lər üçün) | Infrastructure, API |
| `API` | Hamısı | — |

### Layer yaratma qaydası (yeni layihə üçün):
1. `dotnet new classlib -n Domain` — target: `net8.0`
2. `dotnet new classlib -n Application` — Domain-ə reference əlavə et
3. `dotnet new classlib -n Infrastructure` — Application + Domain-ə reference əlavə et
4. `dotnet new classlib -n Persistance` — yalnız Application-a reference əlavə et
5. `dotnet new webapi -n API` — bütün layer-lərə reference əlavə et

---

## 4. Domain Layer Blueprint

**Yer:** `Domain/`

**Əsas məqsəd:** Entity-lər, enum-lar, base class-lar, domain result types. Heç bir framework asılılığı olmamalıdır (ideal olaraq).

### Qovluq strukturu:
```
Domain/
├── Common/
│   ├── Entities/
│   │   ├── BaseEntity.cs
│   │   ├── BaseAuditedEntity.cs
│   │   ├── BaseTimestampedEntity.cs
│   │   ├── AuditedEntity.cs      (interface-lər)
│   │   ├── DomainError.cs        (DomainError, DomainSuccess, DomainSuccess<T>)
│   │   ├── IEntity.cs
│   │   └── ISoftDelete.cs
│   └── Utility/
│       └── Utilities.cs          (HashPassword, GetCurrentUserId, GetDateTimeNow, ...)
├── Entities/
│   ├── Company.cs
│   ├── Floor.cs
│   ├── Room.cs                   (YENİ — README-də yoxdur)
│   ├── Department.cs
│   ├── RequestType.cs
│   ├── DepartmentRequestType.cs  (junction)
│   ├── Desk.cs
│   ├── OperatorDesk.cs           (eligibility)
│   ├── DeskSession.cs            (runtime — YENİ)
│   ├── DeskSessionBreak.cs       (YENİ)
│   ├── BreakPolicy.cs            (YENİ)
│   ├── DepartmentUser.cs         (junction)
│   ├── UserDepartmentRequestType.cs (3-yönlü capability — YENİ)
│   ├── QueueTicket.cs
│   ├── User.cs
│   ├── Role.cs
│   └── UserRole.cs
├── Enums/
│   ├── QueueStatus.cs
│   └── KioskAvailabilityChangeReason.cs
└── Security/
    └── AccessToken.cs
```

### Bu layer-də saxlanmamalı:
- DbContext, repository implementation-ları
- Controller, middleware, handler class-ları
- Infrastructure library-lərə birbaşa asılılıq

---

## 5. Base Entity and Audit Model

### IEntity (interface):
```csharp
// Domain/Common/Entities/IEntity.cs
public interface IEntity { }
```

### ISoftDelete (interface):
```csharp
// Domain/Common/Entities/ISoftDelete.cs
public interface ISoftDelete
{
    bool IsDeleted { get; set; }
}
```

### Audit interface-ləri (AuditedEntity.cs):
```csharp
public interface IAudited { }

public interface IHasCreationTime : IAudited
{
    DateTime CreatedDate { get; set; }
}

public interface IHasModificationTime : IAudited
{
    DateTime? LastModifiedDate { get; set; }
}

public interface IModificationAudited : IHasModificationTime
{
    Guid? LastModifiedUserId { get; set; }
}

public interface IHasDeletionTime : IAudited
{
    DateTime? DeletedDate { get; set; }
}

public interface IDeletionAudited : IHasDeletionTime
{
    Guid? DeletedUserId { get; set; }
}
```

### BaseEntity<TKey>:
```csharp
// Domain/Common/Entities/BaseEntity.cs
public abstract class BaseEntity<T> : IEntity
{
    public T Id { get; set; }
}
```

### BaseAuditedEntity<TKey> — ƏSAS BASE CLASS:
```csharp
// Domain/Common/Entities/BaseAuditedEntity.cs
public abstract class BaseAuditedEntity<TKey> : BaseEntity<TKey>,
    IHasCreationTime, IHasModificationTime, IHasDeletionTime,
    IModificationAudited, IDeletionAudited, ISoftDelete
{
    public DateTime? DeletedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
    public Guid? LastModifiedUserId { get; set; }
    public DateTime CreatedDate { get; set; }
    public Guid? CreatedUserId { get; set; }
    public Guid? DeletedUserId { get; set; }
    public bool IsDeleted { get; set; }
}
```

> ✅ **QAYDA:** Bu layihədə bütün entity-lər `BaseAuditedEntity<TKey>` -dən inherit edir. Yeni layihədə eyni qayda tətbiq edilməlidir.

### BaseTimestampedEntity<TKey> (user audit olmadan):
```csharp
// Domain/Common/Entities/BaseTimestampedEntity.cs
public abstract class BaseTimestampedEntity<TKey> : BaseEntity<TKey>,
    IHasCreationTime, IHasModificationTime, IHasDeletionTime, ISoftDelete
{
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
    public DateTime? DeletedDate { get; set; }
    public bool IsDeleted { get; set; }
}
```
> Bu class mövcuddur, lakin hal-hazırda layihədə heç bir entity-nin ondan istifadə etdiyi görünmür. Ehtiyac olmasa istifadə etmə.

### Key tipi qaydaları:
- **`int` key:** Company, Floor, Room, Department, Desk, RequestType, Role, DepartmentUser, DepartmentRequestType, UserDepartmentRequestType, OperatorDesk, DeskSession, DeskSessionBreak, BreakPolicy, QueueTicket, UserRole
- **`Guid` key:** **yalnız `User`** entity-si Guid istifadə edir

> ⚠️ **WARNING:** User entity-si `Guid` istifadə edir. Buna görə `CreatedUserId`, `LastModifiedUserId`, `DeletedUserId` sahələri `Guid?`-dir (int deyil). Bütün audit user ID-ləri `Guid?` tipindədir.

---

## 6. Domain Entities — Tam Blueprint

### Company (fiziki ierarxiyanın kökü + business kökü):
```csharp
public class Company : BaseAuditedEntity<int>
{
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public TimeSpan? KioskOpenTime { get; set; }   // null = 24/7
    public TimeSpan? KioskCloseTime { get; set; }  // null = 24/7

    // Navigation
    public ICollection<Floor> Floors { get; set; }
    public ICollection<Department> Departments { get; set; }
    public ICollection<QueueTicket> QueueTickets { get; set; }

    // Domain method
    public bool IsKioskOpenNow(TimeSpan currentTime) { ... }
}
```

### Floor (fiziki mərtəbə — Company-yə bağlı):
```csharp
public class Floor : BaseAuditedEntity<int>
{
    public int CompanyId { get; set; }
    public int FloorNumber { get; set; }
    public string? Name { get; set; }
    public bool IsActive { get; set; } = true;

    public Company? Company { get; set; }
    public ICollection<Room> Rooms { get; set; }
}
```

### Room (fiziki otaq — Floor-a bağlı, README-də YOX):
```csharp
public class Room : BaseAuditedEntity<int>
{
    public int FloorId { get; set; }
    public string Name { get; set; } = default!;  // "4-cü otaq", "Reception"
    public int RoomNumber { get; set; }
    public bool IsActive { get; set; } = true;

    public Floor? Floor { get; set; }
    public ICollection<Desk> Desks { get; set; }
}
```
> **Unique constraint:** `(FloorId, RoomNumber) WHERE IsDeleted = 0`

### Desk (fiziki masa — YALNIZ Room-a bağlı, Department-ə DEYİL):
```csharp
public class Desk : BaseAuditedEntity<int>
{
    public int RoomId { get; set; }
    public string DeskNumber { get; set; } = default!;  // "A12", "V1", "G1" — STRING!
    public bool IsActive { get; set; } = true;

    public Room? Room { get; set; }
    public ICollection<OperatorDesk> OperatorDesks { get; set; }
    public ICollection<DeskSession> DeskSessions { get; set; }
    public ICollection<QueueTicket> QueueTickets { get; set; }
}
```
> ⚠️ **KRİTİK:** Desk-dən Floor, Company məlumatı almaq üçün: `Desk.Room.Floor.Company`. Desk-də nə Department, nə FloorId saxlanır.

### Department (business şöbə — birbaşa Company-yə bağlı):
```csharp
public class Department : BaseAuditedEntity<int>
{
    public int CompanyId { get; set; }  // birbaşa company-yə bağlı (floor-a deyil)
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Company? Company { get; set; }
    public ICollection<DepartmentRequestType> DepartmentRequestTypes { get; set; }
    public ICollection<DepartmentUser> DepartmentUsers { get; set; }
    public ICollection<QueueTicket> QueueTickets { get; set; }
}
```

### RequestType (xidmət tipi — Department-ə birbaşa bağlı DEYİL, junction ilə):
```csharp
public class RequestType : BaseAuditedEntity<int>
{
    public string Name { get; set; } = default!;
    public string TicketPrefix { get; set; } = default!;  // "E", "M", "T" — bilet kodu prefix-i
    public bool IsActive { get; set; } = true;

    public ICollection<DepartmentRequestType> DepartmentRequestTypes { get; set; }
    public ICollection<UserDepartmentRequestType> UserDepartmentRequestTypes { get; set; }
    public ICollection<QueueTicket> QueueTickets { get; set; }
}
```
> **KRİTİK:** RequestType global entity-dir. Eyni RequestType ("Ezamiyyət") bir neçə Department-də istifadə oluna bilər.

### DepartmentRequestType (Department ↔ RequestType M:N junction):
```csharp
public class DepartmentRequestType : BaseAuditedEntity<int>
{
    public int DepartmentId { get; set; }
    public int RequestTypeId { get; set; }
    public bool IsActive { get; set; } = true;

    public Department? Department { get; set; }
    public RequestType? RequestType { get; set; }
}
```

### DepartmentUser (User ↔ Department M:N — üzvlük):
```csharp
public class DepartmentUser : BaseAuditedEntity<int>
{
    public int DepartmentId { get; set; }
    public Guid UserId { get; set; }
    public string? Position { get; set; }
    public bool IsActive { get; set; } = true;  // uzunmüddətli üzvlük statusu
    public DateTime? StartDate { get; set; }

    public Department? Department { get; set; }
    public User? User { get; set; }
}
```

### UserDepartmentRequestType (User+Department+RequestType 3-yönlü capability — README-də YOX):
```csharp
public class UserDepartmentRequestType : BaseAuditedEntity<int>
{
    public Guid UserId { get; set; }
    public int DepartmentId { get; set; }
    public int RequestTypeId { get; set; }
    public bool IsActive { get; set; } = true;

    public User? User { get; set; }
    public Department? Department { get; set; }
    public RequestType? RequestType { get; set; }
}
```
> **Məna:** "Adil, HR department-ində Ezamiyyət sorğularına baxa bilər." Routing zamanı bu cədvəl istifadə olunur.

### OperatorDesk (User ↔ Desk eligibility — bir user yalnız bir aktiv masa):
```csharp
public class OperatorDesk : BaseAuditedEntity<int>
{
    public Guid UserId { get; set; }
    public int DeskId { get; set; }
    public bool IsActive { get; set; } = true;   // bir user üçün yalnız BİR aktiv ola bilər
    public DateTime? AssignedAt { get; set; }

    public User? User { get; set; }
    public Desk? Desk { get; set; }
}
```
> **Filtered unique index:** `(UserId) WHERE IsActive = 1` — bir user yalnız bir aktiv masa assignment-inə malik ola bilər.

### DeskSession (runtime — operatorun masada aktiv sessiyası — README-də YOX):
```csharp
public class DeskSession : BaseAuditedEntity<int>
{
    public int DeskId { get; set; }
    public Guid UserId { get; set; }
    public bool IsActive { get; private set; } = true;
    public DateTime StartedAt { get; set; } = DateTime.Now;
    public DateTime? EndedAt { get; private set; }

    // Break state
    public bool IsOnBreak { get; private set; } = false;
    public DateTime? BreakStartedAt { get; private set; }
    public DateTime? BreakEndedAt { get; private set; }
    public string? BreakReason { get; private set; }
    public int? ActiveBreakPolicyId { get; private set; }
    public int? ActiveBreakId { get; private set; }

    public Desk? Desk { get; set; }
    public User? User { get; set; }
    public ICollection<QueueTicket> QueueTickets { get; set; }
    public ICollection<DeskSessionBreak> DeskSessionBreaks { get; set; }

    // Domain methods
    public bool CanAutoCall() => IsActive && !IsOnBreak;
    public void StartBreak(int breakPolicyId, int breakId, string? reason = null) { ... }
    public void EndBreak() { ... }
    public void Close() { ... }
}
```

### BreakPolicy (admin tərəfindən idarə olunan fasilə qaydaları — README-də YOX):
```csharp
public class BreakPolicy : BaseAuditedEntity<int>
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = default!;     // "Nahar fasiləsi"
    public int MaxDurationMinutes { get; set; }
    public int MaxUsageCountPerDay { get; set; }
    public bool IsActive { get; set; } = true;

    public Company? Company { get; set; }
    public ICollection<DeskSessionBreak> DeskSessionBreaks { get; set; }
}
```

### DeskSessionBreak (break tarixçəsi — README-də YOX):
```csharp
public class DeskSessionBreak : BaseAuditedEntity<int>
{
    public int DeskSessionId { get; set; }
    public int BreakPolicyId { get; set; }
    public Guid UserId { get; set; }
    public int DeskId { get; set; }
    public int CompanyId { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? EndedAt { get; set; }
    public int AllowedDurationMinutes { get; set; }
    public string? Reason { get; set; }
    public bool IsActive { get; private set; } = true;

    // Calculated properties
    public bool IsOverLimit { ... }
    public TimeSpan? Duration { ... }

    public DeskSession? DeskSession { get; set; }
    public BreakPolicy? BreakPolicy { get; set; }

    public void End() { ... }
}
```

### QueueTicket (növbə bileti — GLOBAL FIFO):
```csharp
public class QueueTicket : BaseAuditedEntity<int>
{
    public string TicketCode { get; set; } = default!;   // "E-001", "M-014"
    public int CompanyId { get; set; }                   // kioskdan gəlir — saxlanır!
    public int DepartmentId { get; set; }                // kioskdan gəlir — saxlanır!
    public int RequestTypeId { get; set; }               // kioskdan gəlir — saxlanır!
    
    public int? DeskId { get; private set; }             // yarananda NULL
    public int? DeskSessionId { get; private set; }      // yarananda NULL
    public Guid? AssignedUserId { get; private set; }    // yarananda NULL

    public QueueStatus Status { get; private set; } = QueueStatus.Waiting;
    public DateTime IssuedAt { get; set; } = DateTime.Now;
    public DateTime? CalledAt { get; private set; }
    public DateTime? ServedAt { get; private set; }
    public byte[] RowVersion { get; set; } = default!;  // optimistic concurrency

    public Company? Company { get; set; }
    public Department? Department { get; set; }
    public RequestType? RequestType { get; set; }
    public Desk? Desk { get; set; }
    public DeskSession? DeskSession { get; set; }
    public User? AssignedUser { get; set; }

    // Domain methods
    public void CallFromSession(Guid operatorId, int deskId, int deskSessionId) { ... }
    public void Finish(Guid operatorId) { ... }
    public void Cancel(Guid operatorId) { ... }
    public void MarkTransferred(Guid operatorId) { ... }
    public void MarkNoShow(Guid operatorId) { ... }
}
```

> **KRİTİK GLOBAL FIFO QAYDASİ:**  
> Bilet yarananda `DeskId = NULL`, `DeskSessionId = NULL`, `AssignedUserId = NULL`.  
> Operator "CallNext" basanda sistem FIFO sırası ilə (IssuedAt ASC) uyğun Waiting ticket-i tapır.  
> Routing: `UserDepartmentRequestType` cədvəlinə əsasən — operator hansı Department + RequestType cütlüklərini görə bilər.

### QueueStatus (enum):
```csharp
public enum QueueStatus
{
    Waiting = 0,      // gözləyir — global pool-da
    Called = 1,       // çağırılıb
    Served = 2,       // xidmət göstərildi
    NoShow = 3,       // gəlmədi
    Cancelled = 4,    // ləğv edildi
    Transferred = 5   // başqa masaya yönləndirildi
}
```
> ⚠️ **README ilə fərq:** README-də Waiting=1, Called=2, Served=3, Redirected=4, Cancelled=5 yazılıb. Real kodda Waiting=0, NoShow=3, Cancelled=4, Transferred=5.

### User:
```csharp
public class User : BaseAuditedEntity<Guid>   // KEY: Guid!
{
    public string Name { get; set; } = default!;
    public string? SurName { get; set; }
    public string? FatherName { get; set; }
    public string FinCode { get; set; } = default!;
    public string SerialNumber { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public string? InternalNumber { get; set; }
    public string Email { get; set; } = default!;
    public string? Password { get; set; }
    public bool IsEmailVerified { get; set; } = false;
    public string? EmailVerificationToken { get; set; }
    public DateTime? EmailVerificationTokenExpiry { get; set; }
    public string? UserImageUrl { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<UserRole> UserRoles { get; set; }
    public ICollection<DepartmentUser> DepartmentUsers { get; set; }
    public ICollection<UserDepartmentRequestType> UserDepartmentRequestTypes { get; set; }
    public ICollection<OperatorDesk> OperatorDesks { get; set; }
    public ICollection<DeskSession> DeskSessions { get; set; }
}
```
> ⚠️ README-dəki User ilə fərq: Real User-də `FinCode`, `SerialNumber`, `FatherName`, `UserImageUrl` sahələri var. README-də bunlar yoxdur.

### Role, UserRole:
```csharp
public class Role : BaseAuditedEntity<int>
{
    public string RoleName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public ICollection<UserRole>? UserRoles { get; set; }
}

public class UserRole : BaseAuditedEntity<int>
{
    public Guid UserId { get; set; }
    public int RoleId { get; set; }
    public bool IsActive { get; set; }
    public User? User { get; set; }
    public Role? Role { get; set; }
}
```

---

## 7. Application Layer Blueprint

**Yer:** `Application/`

**Əsas məqsəd:** CQRS Commands/Queries, DTO-lar, interface-lər, handler-lər. Framework asılılığı olmamalıdır (yalnız MediatR, AutoMapper).

### Qovluq strukturu:
```
Application/
├── Common/
│   ├── Behaviors/
│   │   └── RequestValidationBehavior.cs   (FluentValidation pipeline)
│   ├── Constants/
│   │   └── ResponseMessages.cs             (bütün mesaj key-ləri)
│   ├── Exceptions/
│   │   └── ValidationException.cs
│   ├── Globals/
│   │   └── GlobalUsings.cs
│   ├── Helpers/
│   │   └── SearchTokenHelper.cs
│   ├── Interfaces/
│   │   ├── Hubs/
│   │   │   ├── IQueueHub.cs
│   │   │   ├── IQueueHubClient.cs
│   │   │   └── IQueueRealtimeNotifier.cs
│   │   ├── Repos/
│   │   │   └── IRepository.cs
│   │   └── Services/
│   │       ├── ICurrentUserService.cs
│   │       ├── IEmailService.cs
│   │       ├── IFileService.cs
│   │       ├── IFileStorageService.cs
│   │       ├── ILocalizationService.cs
│   │       ├── IQueueRoutingService.cs
│   │       └── ISmsSenderService.cs
│   ├── Mappings/
│   │   ├── IMapFrom.cs
│   │   ├── IMapTo.cs
│   │   └── MappingProfile.cs
│   ├── Pagination/
│   │   ├── PaginatedList.cs
│   │   └── PaginationFilter.cs
│   ├── Security/
│   │   ├── CustomClaimTypes.cs
│   │   ├── Permissions.cs
│   │   └── Dtos/RoleClaimsDto.cs
│   ├── Serialization/
│   │   └── FlexibleBoolJsonConverter.cs
│   └── Utility/
│       └── Utilities.cs
├── Dtos/
│   ├── CompanyDtos/
│   ├── DepartmentDtos/
│   ├── DeskDtos/
│   ├── FloorDtos/
│   ├── QueueDtos/           (realtime event DTO-ları da buradadır)
│   ├── RequestTypeDtos/
│   ├── RoleDtos/
│   ├── RoomDtos/
│   └── UserDtos/
├── Features/
│   ├── Commands/
│   │   ├── BreakCommands/
│   │   ├── CompanyCommands/
│   │   ├── DepartmentCommands/
│   │   ├── DeskCommands/
│   │   ├── FloorCommands/
│   │   ├── QueueCommands/
│   │   ├── RequestTypeCommands/
│   │   ├── RoleCommands/
│   │   ├── RoomCommands/
│   │   └── UserCommands/
│   └── Queries/
│       ├── BreakPolicyQueries/
│       ├── CompanyQueries/
│       ├── DepartmentQueries/
│       ├── DeskQueries/
│       ├── FloorQueries/
│       ├── QueueQueries/
│       ├── RequestTypeQueries/
│       ├── RoleQueries/
│       ├── RoomQueries/
│       └── UserQueries/
└── DependencyInjectionApplication.cs
```

### DI registration (Application layer):
```csharp
// Application/DependencyInjectionApplication.cs
public static IServiceCollection AddApplication(this IServiceCollection services)
{
    services.AddAutoMapper(Assembly.GetExecutingAssembly());
    services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(
        Assembly.GetExecutingAssembly(),
        typeof(IRepository<,>).Assembly));
    services.AddTransient(typeof(IPipelineBehavior<,>), typeof(RequestValidationBehavior<,>));
    return services;
}
```

---

## 8. CQRS and MediatR Conventions

### Command pattern:
```csharp
// Application/Features/Commands/XxxCommands/CreateXxxCommand.cs
public class CreateXxxCommand : IRequest<IResult<DomainSuccess<GetXxxDto>, DomainError>>
{
    public string Name { get; set; } = default!;
    // ... digər property-lər
}

public class CreateXxxCommandHandler
    : IRequestHandler<CreateXxxCommand, IResult<DomainSuccess<GetXxxDto>, DomainError>>
{
    private readonly IRepository<Xxx, int> _xxxRepository;
    private readonly ILocalizationService _localizer;

    public CreateXxxCommandHandler(
        IRepository<Xxx, int> xxxRepository,
        ILocalizationService localizer)
    {
        _xxxRepository = xxxRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetXxxDto>, DomainError>> Handle(
        CreateXxxCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Current user yoxla (əgər lazımdırsa)
        var userId = Utilities.GetCurrentUserId();
        if (userId == Guid.Empty)
            return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
                DomainError.Unauthorized(_localizer[nameof(ResponseMessages.UserNotFound)]));

        // 2. Request null check
        if (request is null)
            return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.RequestIsEmpty)]));

        // 3. Validation
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.XxxNameRequired)]));

        // 4. Business rule — duplicate check
        var exists = await _xxxRepository.GetAll()
            .AnyAsync(x => x.Name == request.Name && !x.IsDeleted, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.XxxAlreadyExists)]));

        // 5. Entity yarat
        var entity = new Xxx
        {
            Name = request.Name,
            IsActive = true
        };

        // 6. Repository ilə əlavə et
        await _xxxRepository.AddAsync(entity);
        await _xxxRepository.CommitAsync(cancellationToken);

        // 7. DTO qur
        var dto = new GetXxxDto
        {
            Id = entity.Id,
            Name = entity.Name,
            IsActive = entity.IsActive
        };

        // 8. Success response qaytar
        return Result.Success<DomainSuccess<GetXxxDto>, DomainError>(
            DomainSuccess<GetXxxDto>.Created(
                dto,
                _localizer[nameof(ResponseMessages.XxxCreatedSuccessfully)]));
    }
}
```

### Query pattern:
```csharp
public class GetXxxByIdQuery : IRequest<IResult<DomainSuccess<GetXxxDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetXxxByIdQueryHandler
    : IRequestHandler<GetXxxByIdQuery, IResult<DomainSuccess<GetXxxDto>, DomainError>>
{
    private readonly IRepository<Xxx, int> _repository;
    private readonly ILocalizationService _localizer;

    public async Task<IResult<DomainSuccess<GetXxxDto>, DomainError>> Handle(
        GetXxxByIdQuery request,
        CancellationToken cancellationToken)
    {
        var entity = await _repository.GetAll()
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetXxxDto { Id = x.Id, Name = x.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (entity is null)
            return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.XxxNotFound)]));

        return Result.Success<DomainSuccess<GetXxxDto>, DomainError>(
            DomainSuccess<GetXxxDto>.OK(entity,
                _localizer[nameof(ResponseMessages.XxxRetrievedSuccessfully)]));
    }
}
```

### Mühüm handler qaydaları:
1. Handler-dən heç vaxt entity birbaşa qaytarılmır — həmişə DTO
2. `GetAll()` üzərindən `AsNoTracking()` query-lərdə mütləqdir
3. SaveChanges → `CommitAsync(cancellationToken)` repository üzərindən çağırılır
4. Handler-lər interface-ə (`IRepository<,>`) bağlıdır, concrete class-a yox
5. `Utilities.GetCurrentUserId()` static method-la JWT-dən UserId alınır
6. Localization: `_localizer[nameof(ResponseMessages.XKey)]` — həmişə `nameof()` ilə

### Kompleks handler nümunəsi — CallNextCommand:
Real layihədəki `CallNextCommandHandler`-dən çıxarılmış pattern:

```csharp
// Bu handler həm "Finish" həm "CallNext" edir — bir düymə axını
public class CallNextCommand : IRequest<IResult<DomainSuccess<CallNextDto>, DomainError>> { }

public class CallNextCommandHandler : IRequestHandler<...>
{
    private const int MaxRetryAttempts = 3;  // concurrency retry üçün

    // 1. Cari user-in aktiv DeskSession-u tapılır
    // 2. Break-dədirsə rədd edilir
    // 3. Cari "Called" ticket varsa → Finish (domain method: ticket.Finish(operatorId))
    //    → SignalR: NotifyTicketCompleted
    // 4. Növbəti uyğun Waiting ticket axtarılır (FIFO + capability routing)
    //    → MaxRetryAttempts ilə DbUpdateConcurrencyException catch edilir
    // 5. Tapılarsa: ticket.CallFromSession() → Status = Called
    //    → SignalR: NotifyTicketCalled
    // 6. Snapshot: NotifyCurrentCallsUpdated, NotifyWaitingSummaryUpdated
    // 7. Operator personal: NotifyCurrentTicketChanged
    // 8. OK + DTO qaytar (notFound deyil, həmişə OK — "Növbədə müştəri yoxdur" da OK-dır)
}
```

---

## 9. Result, DomainSuccess and DomainError Response Model

**Yer:** `Domain/Common/Entities/DomainError.cs`

Bu layihə `CSharpFunctionalExtensions` NuGet paketindən `IResult<TSuccess, TError>` istifadə edir.

### DomainError (record):
```csharp
public record DomainError(int StatusCode, string Message) : BaseDomainResponse(StatusCode, Message)
{
    public static DomainError NotFound(string message = "...")
        => new(StatusCodes.Status404NotFound, ...);

    public static DomainError ServerError(string message = "...")
        => new(StatusCodes.Status500InternalServerError, ...);

    public static DomainError BadRequest(string message = "...")
        => new(StatusCodes.Status400BadRequest, ...);

    public static DomainError Unauthorized(string message = "...")
        => new(StatusCodes.Status401Unauthorized, ...);

    public static DomainError Forbidden(string message = "...")
        => new(StatusCodes.Status403Forbidden, ...);
}
```

### DomainSuccess (record — data olmadan):
```csharp
public record DomainSuccess(int StatusCode, string Message) : BaseDomainResponse(...)
{
    public static DomainSuccess OK(string message = "OK")
        => new(StatusCodes.Status200OK, ...);

    public static DomainSuccess Created(string message = "Created")
        => new(StatusCodes.Status201Created, ...);

    public static DomainSuccess NoContent(string message = "NoContent")
        => new(StatusCodes.Status204NoContent, ...);
}
```

### DomainSuccess<T> (record — data ilə):
```csharp
public record DomainSuccess<T>(int StatusCode, T ResponseValue, string Message) : DomainSuccess(...)
{
    public static DomainSuccess<T> OK(T responseValue, string message = "OK")
        => new(StatusCodes.Status200OK, responseValue, ...);

    public static DomainSuccess<T> Created(T responseValue, string message = "Created")
        => new(StatusCodes.Status201Created, responseValue, ...);
}
```

### Handler-də istifadə qaydası:
```csharp
// Success:
return Result.Success<DomainSuccess<GetXxxDto>, DomainError>(
    DomainSuccess<GetXxxDto>.Created(dto, _localizer[nameof(ResponseMessages.XxxCreatedSuccessfully)]));

// Failure:
return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
    DomainError.BadRequest(_localizer[nameof(ResponseMessages.XxxNameRequired)]));

// NotFound:
return Result.Failure<DomainSuccess<GetXxxDto>, DomainError>(
    DomainError.NotFound(_localizer[nameof(ResponseMessages.XxxNotFound)]));
```

### ApiResponse<T> (API layer-də response wrapper):
```csharp
// API/Controllers/Base/BaseApiController.cs
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public T? Data { get; set; }
}
```

**Success JSON:**
```json
{
  "success": true,
  "statusCode": 201,
  "message": "Şirkət uğurla yaradıldı",
  "updatedAt": null,
  "data": { "id": 5, "name": "Yeni Şirkət" }
}
```

**Failure JSON:**
```json
{
  "success": false,
  "statusCode": 400,
  "message": "Şirkət artıq mövcuddur",
  "updatedAt": null,
  "data": null
}
```

---

## 10. Repository Pattern

**Interface yeri:** `Application/Common/Interfaces/Repos/IRepository.cs`  
**Implementation yeri:** `Persistance/Repositories/EfRepository.cs`

### IRepository<TEntity, TPrimaryKey>:
```csharp
public interface IRepository<TEntity, in TPrimaryKey> : IDisposable
    where TEntity : BaseEntity<TPrimaryKey>
{
    // Get methods
    IQueryable<TEntity> GetAll();
    IQueryable<TEntity> GetAllIncluding(params Expression<Func<TEntity, object>>[] includeProperties);
    Task<List<TEntity>> GetAllListAsync();
    Task<TEntity> GetFirstAsync(TPrimaryKey id);
    Task<TEntity> GetFirstAsync(Expression<Func<TEntity, bool>> predicate);
    Task<TEntity> GetSingleAsync(TPrimaryKey id);
    Task<bool> AllAsync(Expression<Func<TEntity, bool>> predicate);

    // Find methods
    ValueTask<TEntity> Find(TPrimaryKey id);
    IQueryable<TEntity> FindBy(Expression<Func<TEntity, bool>> predicate);
    IQueryable<TEntity> FindByIncluding(Expression<Func<TEntity, bool>> predicate,
        params Expression<Func<TEntity, object>>[] includeProperties);

    // Count / Any
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate);
    Task<int> CountAsync();
    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate);

    // Write methods
    Task AddAsync(TEntity entity);
    Task AddRangeAsync(IEnumerable<TEntity> entities);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(TEntity entity);         // soft delete edir!
    Task SoftDeleteAsync(TEntity entity);     // açıq soft delete
    Task DeleteWhereAsync(Expression<Func<TEntity, bool>> predicate);
    Task CommitAsync(CancellationToken cancellationToken);  // SaveChangesAsync çağırır
}
```

### EfRepository<TEntity, TPrimaryKey> əsas davranışlar:
- `GetAll()` → `_dbContext.Set<TEntity>()` — Global soft-delete query filter avtomatik tətbiq olunur
- `DeleteAsync()` → ISoftDelete-dirsə soft delete, deyilsə fiziki silmə
- `SoftDeleteAsync()` → həmişə soft delete (IsDeleted=true, DeletedDate, DeletedUserId set olur)
- `UpdateAsync()` → `entry.State = EntityState.Modified`
- `CommitAsync()` → `await _dbContext.SaveChangesAsync(cancellationToken)`

### DI registration (open-generic):
```csharp
// Persistance/DependencyInjection.cs
services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>));
```
> ✅ **QAYDA:** Hər entity üçün ayrıca repository registration etməyə ehtiyac yoxdur. `IRepository<Company, int>` avtomatik resolved olur.

### Handler-də istifadə nümunəsi:
```csharp
// Handler constructor-unda:
private readonly IRepository<Company, int> _companyRepository;

// GetAll() ilə kompleks sorğu:
var companies = await _companyRepository.GetAll()
    .Include(c => c.Floors)
    .Where(c => c.IsActive)
    .AsNoTracking()
    .ToListAsync(cancellationToken);

// Axtarış:
var exists = await _companyRepository.GetAll()
    .AnyAsync(c => c.Name == name && !c.IsDeleted, cancellationToken);

// Include chain (navigation üçün):
var ticket = await _ticketRepository.GetAll()
    .Include(t => t.Desk)
        .ThenInclude(d => d!.Room)
            .ThenInclude(r => r!.Floor)
                .ThenInclude(f => f!.Company)
    .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
```

> ⚠️ **WARNING:** `GetAll()` global soft-delete filter ilə gəlir — `IsDeleted = false` şərti avtomatikdir. Əgər soft-deleted entity-lər lazımdırsa, `IgnoreQueryFilters()` çağırın.

---

## 11. Persistence and DbContext Architecture

**Yer:** `Persistance/`

### Qovluq strukturu:
```
Persistance/
├── Context/
│   ├── BaseDbContext.cs                         (bütün DbSet-lər)
│   ├── QueueManagementDevDbContext.cs           (Development)
│   ├── QueueManagementTestDbContext.cs          (Test/Production)
│   ├── QueueManagementTestDbContextInitializer.cs
│   └── DevDbInitializer.cs
├── Configurations/
│   ├── BaseConfiguration/
│   │   └── AuditedEntityConfiguration.cs
│   ├── CompanyConfiguration.cs
│   ├── DepartmentConfiguration.cs
│   ├── DepartmentRequestTypeConfiguration.cs
│   ├── DepartmentUserConfiguration.cs
│   ├── DeskConfiguration.cs
│   ├── DeskSessionConfiguration.cs
│   ├── DeskSessionBreakConfiguration.cs
│   ├── BreakPolicyConfiguration.cs
│   ├── FloorConfiguration.cs
│   ├── OperatorDeskConfiguration.cs
│   ├── QueueTicketConfiguration.cs
│   ├── RequestTypeConfiguration.cs
│   ├── RoleConfiguration.cs
│   ├── RoomConfiguration.cs
│   ├── UserConfiguration.cs
│   ├── UserDepartmentRequestTypeConfiguration.cs
│   └── UserRoleConfiguration.cs (?)
├── Migrations/
│   ├── 20260429074056_Mig_Init.cs              (Dev migration)
│   ├── 20260504120330_Mig_Break.cs             (Dev migration)
│   ├── QueueManagementDevDbContextModelSnapshot.cs
│   └── QueueManagementTestDb/
│       ├── 20260429060436_Mig_1.cs             (Test migration)
│       └── QueueManagementTestDbContextModelSnapshot.cs
├── Repositories/
│   └── EfRepository.cs
├── Extensions/
│   └── PaginatedExtension.cs
└── DependencyInjection.cs
```

### BaseDbContext — bütün DbSet-lər:
```csharp
public class BaseDbContext : DbContext
{
    public BaseDbContext(DbContextOptions options) : base(options) { }

    // Auth
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();

    // Physical hierarchy: Company → Floor → Room → Desk
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Desk> Desks => Set<Desk>();

    // Business hierarchy
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<RequestType> RequestTypes => Set<RequestType>();
    public DbSet<DepartmentRequestType> DepartmentRequestTypes => Set<DepartmentRequestType>();

    // User-related junctions
    public DbSet<DepartmentUser> DepartmentUsers => Set<DepartmentUser>();
    public DbSet<UserDepartmentRequestType> UserDepartmentRequestTypes => Set<UserDepartmentRequestType>();
    public DbSet<OperatorDesk> OperatorDesks => Set<OperatorDesk>();

    // Runtime / queue
    public DbSet<DeskSession> DeskSessions => Set<DeskSession>();
    public DbSet<QueueTicket> QueueTickets => Set<QueueTicket>();
    public DbSet<DeskSessionBreak> DeskSessionBreaks => Set<DeskSessionBreak>();
    public DbSet<BreakPolicy> BreakPolies => Set<BreakPolicy>();  // Typo: "Polies" (real kodda belə)

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
```
> ⚠️ **Typo:** `BreakPolies` (düzgünü `BreakPolicies` olmalıdır, lakin real kodda belə yazılıb).

---

## 12. Dev/Test/Prod DbContext Separation

### Mövcud vəziyyət (real kod):
Bu layihədə **2 DbContext** var: `QueueManagementDevDbContext` + `QueueManagementTestDbContext`.  
**ProdDbContext yoxdur.** Test context-i production üçün istifadə olunur.

### Seçim mexanizmi:
```csharp
// Persistance/DependencyInjection.cs
var useDevDb = configuration.GetValue<bool>("DatabaseSettings:UseDevDbAsDefault");

services.AddDbContext<QueueManagementTestDbContext>(...);
services.AddDbContext<QueueManagementDevDbContext>(...);

services.AddScoped<BaseDbContext>(sp =>
    useDevDb
        ? sp.GetRequiredService<QueueManagementDevDbContext>()
        : sp.GetRequiredService<QueueManagementTestDbContext>());
```

### appsettings.json fərqi:
```json
// appsettings.json (production/default):
"DatabaseSettings": { "UseDevDbAsDefault": false }  → TestDbContext istifadə olunur

// appsettings.Development.json:
"DatabaseSettings": { "UseDevDbAsDefault": true }   → DevDbContext istifadə olunur
```

### Startup-da migration axını:
```csharp
// API/Program.cs
using (var scope = app.Services.CreateScope())
{
    // Test DB initialize (həmişə, hər iki mühitdə)
    var testInitializer = services.GetRequiredService<QueueManagementTestDbContextInitializer>();
    await testInitializer.InitializeAsync();  // MigrateAsync + admin seed

    // Dev DB initialize (həmişə)
    var devContext = services.GetRequiredService<QueueManagementDevDbContext>();
    await DevDbInitializer.InitializeAsync(devContext);  // MigrateAsync + full seed
}
```
> ⚠️ **DİQQƏT:** Hər iki DB startup-da migrate olunur, eyni zamanda. Bu real sistemdəki davranışdır.

### Migration əmrləri:

**Dev migration (Persistance layerindən):**
```powershell
cd Persistance
dotnet ef migrations add Mig_<Description> `
    --context QueueManagementDevDbContext `
    --output-dir Migrations
```

**Test migration:**
```powershell
cd Persistance
dotnet ef migrations add Mig_<Description> `
    --context QueueManagementTestDbContext `
    --output-dir Migrations/QueueManagementTestDb
```

**Script çıxarmaq (idempotent):**
```powershell
dotnet ef migrations script --idempotent `
    --context QueueManagementDevDbContext `
    -o deploy/dev_migration.sql
```

### SaveChangesAsync — audit field avtomatik set:

Hər iki DbContext-in `SaveChangesAsync` override-u eyni davranışı göstərir:

```csharp
public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    foreach (var entry in ChangeTracker.Entries<IAudited>())
    {
        switch (entry.State)
        {
            case EntityState.Added:
                // CreatedDate = Now (default-dan fərqlidirsə)
                // CreatedUserId = JWT-dən alınan current user Guid
                break;
            case EntityState.Modified:
                // LastModifiedDate = Now
                // LastModifiedUserId = current user
                break;
            case EntityState.Deleted:
                // CancelDeletionForSoftDelete() → State = Modified
                // SetDeletionAuditProperties() → IsDeleted=true, DeletedDate, DeletedUserId
                break;
        }
    }
    return await base.SaveChangesAsync(cancellationToken);
}
```

### Global Soft-Delete Query Filter:
```csharp
// Her entity üçün avtomatik tətbiq olunur (ISoftDelete implementasiya edib-etməməsinə görə):
protected void ConfigureGlobalFilters<TEntity>(ModelBuilder modelBuilder, IMutableEntityType entityType)
    where TEntity : class
{
    if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
    {
        modelBuilder.Entity<TEntity>()
            .HasQueryFilter(e => !((ISoftDelete)e).IsDeleted);
    }
}
```
> Bu filter `OnModelCreating`-də reflection ilə bütün entity type-lara tətbiq olunur.

### Utilities.GetDateTimeNowByEnvironment():
```csharp
// IS_SERVER env variable "true" və ya Production environment → +4 saat (Bakı vaxtı)
// Əks halda → DateTime.Now
public static DateTime GetDateTimeNowByEnvironment()
{
    bool isServer = Environment.GetEnvironmentVariable("IS_SERVER") == "true"
                 || Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") == "Production";
    return isServer ? DateTime.Now.AddHours(4) : DateTime.Now;
}
```

### Design-time factory:
Hər iki DbContext-in migration yaratmaq üçün `IDesignTimeDbContextFactory<T>` implementation-u var:
```csharp
public class QueueManagementDevDbContextFactory : IDesignTimeDbContextFactory<QueueManagementDevDbContext>
{
    public QueueManagementDevDbContext CreateDbContext(string[] args)
    {
        // appsettings.json-u Persistance/ qovluğundan oxuyur
        // ConnectionString: "QueueSystemDevDb"
    }
}
```

---

## 13. Entity Configurations and Fluent API

**Yer:** `Persistance/Configurations/`

### AuditedEntityConfiguration<TEntity> (baza):
```csharp
public class AuditedEntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity>
    where TEntity : class
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        builder.Property<DateTime>("CreatedDate").IsRequired();
        builder.Property<Guid?>("CreatedUserId").IsRequired(false);
        builder.Property<DateTime?>("LastModifiedDate");
        builder.Property<Guid?>("LastModifiedUserId");
        builder.Property<DateTime?>("DeletedDate");
        builder.Property<Guid?>("DeletedUserId");
        builder.Property<bool>("IsDeleted").IsRequired();
    }
}
```
> Bu class hər entity configuration-ın sonunda `new AuditedEntityConfiguration<T>().Configure(builder);` ilə çağırılır.

### CompanyConfiguration nümunəsi:
```csharp
public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("Companies");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().UseIdentityColumn();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);
        builder.Property(x => x.KioskOpenTime);
        builder.Property(x => x.KioskCloseTime);

        // Filtered unique index — IsDeleted=0 şərti ilə
        builder.HasIndex(x => x.Name)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        // Relationships
        builder.HasMany(x => x.Floors)
            .WithOne(x => x.Company)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Departments)
            .WithOne(x => x.Company)
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        new AuditedEntityConfiguration<Company>().Configure(builder);
    }
}
```

### DeskConfiguration nümunəsi:
```csharp
public class DeskConfiguration : IEntityTypeConfiguration<Desk>
{
    public void Configure(EntityTypeBuilder<Desk> builder)
    {
        builder.ToTable("Desks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RoomId).IsRequired();
        builder.Property(x => x.DeskNumber).IsRequired().HasMaxLength(50);

        builder.HasOne(x => x.Room)
            .WithMany(x => x.Desks)
            .HasForeignKey(x => x.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        // Compound unique — bir otaqda eyni DeskNumber olmaz
        builder.HasIndex(x => new { x.RoomId, x.DeskNumber })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        new AuditedEntityConfiguration<Desk>().Configure(builder);
    }
}
```

### Entity configuration qaydaları:
| Qayda | Detal |
|-------|-------|
| Table adı | `builder.ToTable("TableName")` — çoxa vurulmuş ingiliscə |
| Primary key | `HasKey(x => x.Id)` + `ValueGeneratedOnAdd().UseIdentityColumn()` |
| Required string | `.IsRequired().HasMaxLength(N)` |
| Nullable | default (heç nə yazmayın) |
| Boolean default | `.HasDefaultValue(true)` |
| Delete behavior | həmişə `DeleteBehavior.Restrict` (cascade yox) |
| Unique index | `.HasFilter("[IsDeleted] = 0")` ilə filtered |
| Compound unique | `HasIndex(x => new { x.A, x.B }).IsUnique().HasFilter(...)` |
| RowVersion | `.IsRowVersion()` |
| AuditedEntity | hər configuration sonunda `new AuditedEntityConfiguration<T>().Configure(builder);` |

---

## 14. Migration Strategy

### Mövcud migration siyahısı:
```
Persistance/Migrations/
├── 20260429074056_Mig_Init.cs           — bütün entity-lər (fiziki yenidənquruluş sonrası)
└── 20260504120330_Mig_Break.cs          — DeskSession + BreakPolicy + DeskSessionBreak

Persistance/Migrations/QueueManagementTestDb/
└── 20260429060436_Mig_1.cs              — Test DB-nin ilk migrasiyası
```

### Migration naming convention:
```
Mig_<AçıqlayıcıAd>     — məs. Mig_Init, Mig_Break, Mig_AddUserImage
```

### Migration əmrləri (PowerShell, Persistance qovluğundan):
```powershell
# Dev migration əlavə et:
dotnet ef migrations add Mig_<Description> `
    --context QueueManagementDevDbContext `
    --output-dir Migrations

# Test migration əlavə et:
dotnet ef migrations add Mig_<Description> `
    --context QueueManagementTestDbContext `
    --output-dir Migrations/QueueManagementTestDb

# Dev migration apply et (development-də):
dotnet ef database update --context QueueManagementDevDbContext

# SQL script çıxar (idempotent):
dotnet ef migrations script --idempotent `
    --context QueueManagementDevDbContext `
    -o migration_script.sql

# Design-time factory appsettings.json üçün path:
# Persistance/appsettings.json yaratmaq lazım ola bilər (əgər yokdursa)
```

### Startup-da avtomatik migration:
```csharp
// Program.cs-də:
await testInitializer.InitializeAsync();         // TestDb: MigrateAsync()
await DevDbInitializer.InitializeAsync(devContext); // DevDb: MigrateAsync()
```

> ⚠️ **WARNING:** Hər iki DB startup-da migrate olunur. Production-da bu davranışı dəyişmək lazım ola bilər (yalnız migration script ilə).

---

## 15. Seed Data Strategy

### DevDbInitializer:
**Yer:** `Persistance/Context/DevDbInitializer.cs`  
**Çağırılır:** `Program.cs`-də startup-da

İki ayrı seed metodu:
1. `SeedQueueDomainAsync()` — tam business seed (Venta + Grandmart şirkətləri, floor, room, desk, department, request type, user, capability)
2. `SeedAuthAsync()` — Admin + User role-ları, admin user

**Seed duplication qoruması:**
```csharp
// Hər entity üçün "EnsureX" pattern-i:
private static async Task<Company> EnsureCompany(ctx, name, open, close)
{
    var existing = await ctx.Companies.FirstOrDefaultAsync(x => x.Name == name);
    if (existing is not null) return existing;
    // yaratıb qaytar
}
```

**Admin user credentials:**
```
Email: admin@gmail.com
Password: Pass123! (HashPassword ilə SHA-256 hash olunur)
Roles: Admin
```

**Test users (dev seed):**
```
adil@venta.az  / Pass123!  — HR + Maintenance department-lərinin üzvü
rauf@venta.az  / Pass123!  — Maintenance department üzvü
```

### QueueManagementTestDbContextInitializer:
**Yer:** `Persistance/Context/QueueManagementTestDbContextInitializer.cs`  
**Xidmət:** DI ilə `Scoped` qeydiyyat

Yalnız minimal seed:
- Admin + User role-ları
- Admin user (admin@gmail.com / Pass123!)

### Password hash:
```csharp
// Domain/Common/Utility/Utilities.cs
public static string HashPassword(string password)
{
    using var sha256 = SHA256.Create();
    var bytes = Encoding.UTF8.GetBytes(password);
    var hash = sha256.ComputeHash(bytes);
    return Convert.ToBase64String(hash);
}
```

---

## 16. Infrastructure Services

**Yer:** `Infrastructure/`

### DI registration:
```csharp
// Infrastructure/DependencyInjection.cs
services.AddSingleton<QueueConnectionManager>();     // SignalR connection tracker
services.AddScoped<IJwtTokenService, JwtTokenService>();
services.AddScoped<QueueSnapshotService>();          // WaitingSummary + CurrentCalls
services.AddScoped<IFileService, FileService>();
services.AddScoped<IQueueRoutingService, QueueRoutingService>();
services.AddScoped<IFileStorageService, FileStorageService>();
services.AddScoped<IEmailService, EmailService>();
services.AddScoped<ISmsSenderService<string>, AtlSmsService>();
services.AddHttpContextAccessor();
services.AddScoped<ICurrentUserService, CurrentUserService>();
services.AddScoped<ILocalizationService, LocalizationService>();
```

### JWT Token Service:
```csharp
// Infrastructure/Security/JWT/JwtTokenService.cs
public class JwtTokenService : IJwtTokenService
{
    // TokenOptions-u appsettings-dən oxuyur
    public AccessToken GenerateToken(User user)
    {
        // Claims: NameIdentifier (userId), Name, Email, Jti
        // Roles: user.UserRoles.Where(IsActive && Role.IsActive) → ClaimTypes.Role
        // Algorithm: HmacSha256
        // Returns: AccessToken { Token, Expiration, RefreshToken, RefreshTokenLifeTime }
    }
}
```

**TokenOptions (appsettings):**
```json
{
  "TokenOptions": {
    "SecurityKey": "minimum 32 char key",
    "Issuer": "https://...",
    "Audience": "https://...",
    "AccessTokenExpiration": 1000,
    "RefreshTokenLifeTime": 8760
  }
}
```

### CurrentUserService:
```csharp
// Infrastructure/Services/CurrentUserService.cs
public class CurrentUserService : ICurrentUserService
{
    public string? UserId        // ClaimTypes.NameIdentifier
    public string? UserName      // Identity.Name
    public string? Email         // ClaimTypes.Email
    public bool IsAuthenticated
    public List<string> Roles    // ClaimTypes.Role
    public bool HasRole(string role)
}
```

### LocalizationService:
```csharp
// Infrastructure/Services/LocalizationService.cs
// Startup-da JSON resource fayllarını yükləyir
// GetResourceString(key) → cari Culture-a görə mesaj qaytarır
// GetResourceString(key, "az") → müəyyən dil üçün
// this[key] indexer dəstəklənir: _localizer["MyKey"]
```

**Resource faylları:** `API/Resources/{az,en,ru}.json`

**Culture alınma:** `CultureInfo.CurrentCulture.TwoLetterISOLanguageName` (`az`, `en`, `ru`)

### EmailService:
- MailKit + MimeKit istifadə edir
- SMTP konfigurasiya: `appsettings.json` → `EmailSettings` section
- Interface: `IEmailService` (Application layer)
- Implementation: `Infrastructure/Services/EmailService.cs`

### AtlSmsService:
- Interface: `ISmsSenderService<string>` (Application layer)
- Implementation: `Infrastructure/Services/External/AtlSmsService.cs`

### QueueRoutingService:
- Interface: `IQueueRoutingService` (Application layer)
- Implementation: `Infrastructure/Services/Queue/QueueRoutingService.cs`
- Məqsəd: `FindNextEligibleTicketAsync` — operator capability-sinə uyğun FIFO ticket tap

### QueueSnapshotService:
- `BuildCurrentCallsAsync(companyId)` — cari çağırılan biletləri snapshot edir
- `BuildWaitingSummaryAsync(companyId)` — gözləmə sayını snapshot edir
- Handler-lərdən SignalR fan-out üçün çağırılır

### FileService / FileStorageService:
- Fayllar `wwwroot/` altında saxlanır
- Path: `{Guid}.{extension}` formatında
- `Utilities.SaveFileAsync()` / `Utilities.SaveBase64FileAsync()` static metod-lar

---

## 17. API Layer Conventions

**Yer:** `API/`

### Qovluq strukturu:
```
API/
├── Common/
│   └── InvariantDoubleModelBinderProvider.cs
├── Controllers/
│   ├── Base/
│   │   └── BaseApiController.cs
│   └── Web/
│       ├── CompaniesController.cs
│       ├── DepartmentsController.cs
│       ├── DepartmentUsersController.cs
│       ├── DesksController.cs
│       ├── DeskSessionBreaksController.cs
│       ├── BreakPoliciesController.cs
│       ├── FloorsController.cs
│       ├── QueueController.cs
│       ├── RequestTypesController.cs
│       ├── RolesController.cs
│       ├── RoomsController.cs
│       └── UsersController.cs
├── Extensions/
│   ├── AddCustomSwagger.cs
│   ├── AuthorizationExtensions.cs
│   ├── CorsExtensions.cs
│   └── UseCustomSwaggerUI.cs
├── Hubs/
│   └── QueueHub.cs
├── Resources/
│   ├── az.json
│   ├── en.json
│   └── ru.json
├── Services/
│   └── QueueRealtimeNotifier.cs   (IQueueRealtimeNotifier implementation — API-dadır!)
├── Program.cs
├── appsettings.json
└── appsettings.Development.json
```

### BaseApiController:
```csharp
[Route("api/[controller]")]
[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IMediator? Mediator => ...HttpContext.RequestServices.GetService<IMediator>();

    // Generic result mapping
    protected IActionResult Respond<T>(IResult<DomainSuccess<T>, DomainError> result)
    {
        if (result.IsSuccess)
            return StatusCode(result.Value.StatusCode, new ApiResponse<T> { ... });
        else
            return StatusCode(result.Error.StatusCode, new ApiResponse<T> { ... });
    }

    // Non-generic (data-sız) result mapping
    protected IActionResult Respond(IResult<DomainSuccess, DomainError> result) { ... }
}
```

### Controller pattern:
```csharp
[Route("api/[controller]")]
[ApiController]
public class XxxController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateXxxCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator!.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateXxxCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator!.Send(command));
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        return Respond(await Mediator!.Send(new DeleteXxxCommand { Id = id }));
    }

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
    {
        return Respond(await Mediator!.Send(new GetAllXxxQuery()));
    }

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        return Respond(await Mediator!.Send(new GetXxxByIdQuery { Id = id }));
    }

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int PageNumber = 1,
        [FromQuery] int PageSize = 10,
        [FromQuery] bool? IsActive = null,
        [FromQuery] string? SearchQuery = null)
    {
        var query = new GetAllWithPaginationXxxQuery { ... };
        return Respond(await Mediator!.Send(query));
    }
}
```

### Program.cs middleware sırası:
```
1. UseDeveloperExceptionPage (Development)
2. UseCustomExceptionHandler
3. UseRequestLocalization
4. UseHealthChecks("/health")
5. UseHttpsRedirection (HTTPS varsa)
6. UseStaticFiles
7. UseRouting
8. UseCors("AppCorsPolicy")
9. UseAuthentication
10. UseAuthorization
11. UseRateLimiter
12. MapControllers
13. MapHub<QueueHub>("/hubs/queue")
14. UseCustomSwaggerUI
```

### Rate Limiting:
```csharp
// IP-based, FixedWindow: 5 request / 10 saniyə
options.AddPolicy("ip-policy", httpContext =>
    RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromSeconds(10)
        }));
```

### JSON options:
```csharp
options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
```

### Localization:
- Default culture: `appsettings.json` → `SupportedCultures[0]` (azərbaycanca)
- `Accept-Language` header ilə dil seçilir
- Culture formatı: `"az"`, `"en"`, `"ru"` (iki hərfli ISO kodu)
- Middleware: `app.UseRequestLocalization(localizationOptions)`

---

## 18. Authentication and Authorization

### JWT konfiqurasiya:
```csharp
// Infrastructure/Security/JWT/Configuration/JwtConfiguration.cs
services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new()
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ClockSkew = TimeSpan.Zero,
            ValidAudience = configuration["TokenOptions:Audience"],
            ValidIssuer = configuration["TokenOptions:Issuer"],
            IssuerSigningKey = SecurityKeyHelper.CreateSecurityKey(...)
        };

        // SignalR üçün query string token dəstəyi:
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) &&
                    context.HttpContext.Request.Path.StartsWithSegments("/hubs/queue"))
                {
                    context.Token = token;
                }
                return Task.CompletedTask;
            }
        };
    });
```

### Claims:
- `ClaimTypes.NameIdentifier` — User.Id (Guid)
- `ClaimTypes.Name` — User.Name
- `ClaimTypes.Email` — User.Email
- `ClaimTypes.Role` — hər aktiv role üçün ayrıca claim (çoxsaylı ola bilər)
- `JwtRegisteredClaimNames.Jti` — unique token ID

### Login axını:
1. `POST /api/users/login` → `LoginUserCommand`
2. Handler: email + password yoxlama (`Utilities.HashPassword(password)`)
3. `IsEmailVerified == true` yoxlanır
4. `IsActive == true` yoxlanır
5. `JwtTokenService.GenerateToken(user)` → `AccessToken { Token, Expiration, RefreshToken }`
6. `DomainSuccess<AccessToken>.OK(token, ...)` qaytarılır

### User yaratma axını:
1. `POST /api/users/create` → `CreateUserCommand`
2. Email, FinCode, SerialNumber, PhoneNumber unique yoxlanır
3. User yaradılır (password-suz, `IsEmailVerified = false`)
4. Email verification token yaradılır
5. Verification email göndərilir
6. `POST /api/users/verify-email-and-set-password` → password set olunur

---

## 19. Localization and ResponseMessages

### ResponseMessages.cs:
**Yer:** `Application/Common/Constants/ResponseMessages.cs`

İki fərqli field tipi (eyni class-da qarışıq):

```csharp
// const string — hardcoded (namespace key üçün istifadə olunur):
public const string BreakStartedSuccessfully = nameof(BreakStartedSuccessfully);

// static string? — null ola bilir (eyni adlı JSON key-ə match olur):
public static string? CompanyCreatedSuccessfully;
public static string? CompanyNotFound;
```

> ⚠️ **Inconsistency:** Layihədə iki fərqli pattern istifadə olunur. `const string` olan-lar `nameof()` ilə key stringini özü qaytarır. `static string?` olan-lar isə null-dır — onlar yalnız JSON key adı kimi istifadə olunur. Handler-lərdə ikisi də `nameof(ResponseMessages.X)` ilə istifadə olunur, çünki `nameof()` hər iki halda field adını string kimi qaytarır.

### Handler-də mesaj istifadəsi:
```csharp
_localizer[nameof(ResponseMessages.CompanyCreatedSuccessfully)]
// → "az" dil üçün az.json-dan "CompanyCreatedSuccessfully" key-ini axtarır
```

### Yeni mesaj əlavə etmə addımları:
1. `Application/Common/Constants/ResponseMessages.cs`-ə field əlavə et:
   ```csharp
   public static string? WarehouseCreatedSuccessfully;
   ```
2. `API/Resources/az.json`-a əlavə et:
   ```json
   "WarehouseCreatedSuccessfully": "Anbar uğurla yaradıldı"
   ```
3. `API/Resources/en.json`-a əlavə et:
   ```json
   "WarehouseCreatedSuccessfully": "Warehouse created successfully"
   ```
4. `API/Resources/ru.json`-a əlavə et:
   ```json
   "WarehouseCreatedSuccessfully": "Склад успешно создан"
   ```
5. Handler-də istifadə et:
   ```csharp
   _localizer[nameof(ResponseMessages.WarehouseCreatedSuccessfully)]
   ```

---

## 20. SignalR / Realtime Architecture

### Hub:
```csharp
// API/Hubs/QueueHub.cs
public class QueueHub : Hub<IQueueHubClient>
{
    // OnConnectedAsync: JWT-dən userId alınır
    //   → Operator personal group-a qoşulur (QueueGroupNames.Operator(userId))
    //   → Bütün aktiv OperatorDesk-lərinin desk group-larına qoşulur

    // Group methods: JoinCompany/LeaveCompany, JoinDepartment/LeaveDepartment,
    //               JoinDesk/LeaveDesk, JoinMonitor/LeaveMonitor, JoinKiosk/LeaveKiosk
}
```

### Group adlandırma (QueueGroupNames.cs):
```csharp
// Infrastructure/SignalR/QueueGroupNames.cs
Company(int companyId)       → "company_{companyId}"
Department(int departmentId) → "department_{departmentId}"
Desk(int deskId)             → "desk_{deskId}"
Monitor(int companyId)       → "monitor_{companyId}"
Kiosk(int companyId)         → "kiosk_{companyId}"
Operator(Guid userId)        → "operator_{userId:N}"
```

### IQueueRealtimeNotifier (Application layer interface):
```csharp
Task NotifyTicketCreated(QueueTicketCreatedEventDto payload, CancellationToken ct);
Task NotifyTicketCalled(QueueTicketCalledEventDto payload, CancellationToken ct);
Task NotifyTicketStarted(QueueTicketStartedEventDto payload, CancellationToken ct);
Task NotifyTicketCompleted(QueueTicketCompletedEventDto payload, CancellationToken ct);
Task NotifyTicketNoShow(QueueTicketNoShowEventDto payload, CancellationToken ct);
Task NotifyTicketRedirected(QueueTicketRedirectedEventDto payload, CancellationToken ct);
Task NotifyDeskStatusChanged(DeskStatusChangedEventDto payload, CancellationToken ct);
Task NotifyWaitingSummaryUpdated(WaitingSummaryUpdatedEventDto payload, CancellationToken ct);
Task NotifyCurrentCallsUpdated(CurrentCallsUpdatedEventDto payload, CancellationToken ct);
Task NotifyCurrentTicketChanged(CurrentTicketChangedEventDto payload, CancellationToken ct);
Task NotifyKioskAvailabilityChanged(KioskAvailabilityChangedEventDto payload, CancellationToken ct);
```

### QueueRealtimeNotifier (API layer implementation):
**Yer:** `API/Services/QueueRealtimeNotifier.cs`  
`IHubContext<QueueHub, IQueueHubClient>` istifadə edir — **buna görə API layer-dədir**.

> ⚠️ **ARXİTEKTURA QEYD:** `IQueueRealtimeNotifier` interface-i Application layer-dədir, amma implementation API layer-dədir (Infrastructure yox). Çünki `IHubContext<QueueHub>` ASP.NET Core dependency-dir. Yeni layihədə bu pattern saxlanmalıdır.

### DI registration:
```csharp
// Program.cs
services.AddSignalR(options =>
{
    options.EnableDetailedErrors = env.IsDevelopment();
});
services.AddScoped<IQueueRealtimeNotifier, QueueRealtimeNotifier>();  // API layer-də

// Hub endpoint:
app.MapHub<QueueHub>("/hubs/queue");
```

### JWT ilə SignalR auth:
```javascript
// JavaScript client:
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/queue?access_token=" + jwtToken)
    .withAutomaticReconnect()
    .build();
```

### Handler-dən notifier çağırma:
```csharp
// Handler constructor-unda:
private readonly IQueueRealtimeNotifier _realtimeNotifier;

// Handler içindəki nümunə:
await _realtimeNotifier.NotifyTicketCalled(new QueueTicketCalledEventDto
{
    TicketId = ticket.Id,
    TicketCode = ticket.TicketCode,
    CompanyId = companyId,
    DeskId = session.DeskId,
    DeskNumber = session.Desk?.DeskNumber ?? string.Empty,
    CalledAt = ticket.CalledAt!.Value,
    // ... digər sahələr
}, cancellationToken);
```

---

## 21. File, Excel, PDF and Static Asset Handling

### File upload:
- `IFileService` interface (Application layer)
- `FileService` implementation (Infrastructure layer)
- Fayllar `wwwroot/` altında `uploads/{entityType}/{guid}.{ext}` formatında saxlanır
- `Utilities.SaveFileAsync(file, folder, webRootPath)` — IFormFile üçün
- `Utilities.SaveBase64FileAsync(base64, originalFileName, folder, webRootPath)` — base64 üçün

### Excel:
- `ClosedXML 0.102.2` NuGet paketi istifadə olunur (həm Application, həm API csproj-da)
- Interface: `Application` layer-də (mövcuddursa)
- Export/import əməliyyatları handler-lərdə ClosedXML ilə edilir

### Static files:
```csharp
// Program.cs
app.UseStaticFiles();  // wwwroot/ servletindən serve edilir
```

**wwwroot strukturu:**
```
API/wwwroot/
└── mockup/
    └── queue_system_mockup.html  (UI mockup — browser-da birbaşa açmaq olar)
```

---

## 22. Naming Conventions

| Artifact | Format | Nümunə |
|----------|--------|--------|
| Entity | PascalCase | `Company`, `DeskSession` |
| Entity Key tipi | `int` (ümumi), `Guid` (yalnız User) | — |
| Command | `Create/Update/Delete/Assign/Toggle + XxxCommand` | `CreateCompanyCommand` |
| Command handler | Command adı + `Handler` | `CreateCompanyCommandHandler` |
| Queue command | İş feli + `Command` | `CallNextCommand`, `IssueTicketCommand` |
| Query | `Get + X + Query` | `GetCompanyByIdQuery`, `GetAllCompaniesQuery` |
| Query with pagination | `GetAllWithPagination + XxxQuery` | `GetAllWithPaginationCompaniesQuery` |
| Query handler | Query adı + `Handler` | `GetCompanyByIdQueryHandler` |
| DTO | `Get/Create/Update + XxxDto` | `GetCompanyDto`, `CreateCompanyDto` |
| Controller | Plural + `Controller` | `CompaniesController` |
| Route (base) | `api/[controller]` | `api/companies` |
| Route (action) | kebab-case | `get-all`, `get-by-id/{id}`, `get-all-with-pagination` |
| Interface | `I` prefix | `IRepository`, `ILocalizationService` |
| Service | `XxxService` | `LocalizationService`, `JwtTokenService` |
| Configuration | `XxxConfiguration` | `CompanyConfiguration`, `DeskConfiguration` |
| Migration | `Mig_<Description>` | `Mig_Init`, `Mig_Break` |
| Response message key | `XxxCreatedSuccessfully`, `XxxNotFound` | `CompanyCreatedSuccessfully` |
| SignalR group | lowercase + underscore | `company_1`, `desk_42`, `operator_{guid}` |
| Hub method (join) | `Join/Leave + GroupType` | `JoinCompany`, `LeaveDesk` |
| Hub client event | PascalCase verb | `TicketCalled`, `DeskStatusChanged` |

---

## 23. How to Add a New Module

Yeni bir modul əlavə etmək üçün (məsələn `Warehouse`):

### Addım 1 — Domain entity yarat:
```csharp
// Domain/Entities/Warehouse.cs
public class Warehouse : BaseAuditedEntity<int>
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = default!;
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;

    public Company? Company { get; set; }
    // İzin verilən navigation property-lər
}
```

### Addım 2 — Enum varsa yarat:
```csharp
// Domain/Enums/WarehouseStatus.cs
public enum WarehouseStatus
{
    Active = 0,
    Inactive = 1,
    UnderMaintenance = 2
}
```

### Addım 3 — BaseDbContext-ə DbSet əlavə et:
```csharp
// Persistance/Context/BaseDbContext.cs
public DbSet<Warehouse> Warehouses => Set<Warehouse>();
```

### Addım 4 — Entity configuration yarat:
```csharp
// Persistance/Configurations/WarehouseConfiguration.cs
public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd().UseIdentityColumn();

        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.IsActive).IsRequired().HasDefaultValue(true);

        builder.HasIndex(x => new { x.CompanyId, x.Name })
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.HasOne(x => x.Company)
            .WithMany()  // Company-nin Warehouses navigation yoxdursa
            .HasForeignKey(x => x.CompanyId)
            .OnDelete(DeleteBehavior.Restrict);

        new AuditedEntityConfiguration<Warehouse>().Configure(builder);
    }
}
```

### Addım 5 — Migration əlavə et:
```powershell
cd Persistance
dotnet ef migrations add Mig_AddWarehouse --context QueueManagementDevDbContext --output-dir Migrations
dotnet ef migrations add Mig_AddWarehouse --context QueueManagementTestDbContext --output-dir Migrations/QueueManagementTestDb
```

### Addım 6 — DTO-lar yarat:
```csharp
// Application/Dtos/WarehouseDtos/
public class GetWarehouseDto
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; }
}

public class CreateWarehouseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public DateTime CreatedDate { get; set; }
}
```

### Addım 7 — ResponseMessages əlavə et:
```csharp
// Application/Common/Constants/ResponseMessages.cs
public static string? WarehouseNameRequired;
public static string? WarehouseAlreadyExists;
public static string? WarehouseNotFound;
public static string? WarehouseCreatedSuccessfully;
public static string? WarehouseUpdatedSuccessfully;
public static string? WarehouseDeletedSuccessfully;
public static string? WarehousesRetrievedSuccessfully;
public static string? WarehouseRetrievedSuccessfully;
```

### Addım 8 — Localization JSON-lara əlavə et:
```json
// API/Resources/az.json
"WarehouseCreatedSuccessfully": "Anbar uğurla yaradıldı",
"WarehouseNotFound": "Anbar tapılmadı",
// ...

// API/Resources/en.json
"WarehouseCreatedSuccessfully": "Warehouse created successfully",
// ...

// API/Resources/ru.json
"WarehouseCreatedSuccessfully": "Склад успешно создан",
// ...
```

### Addım 9 — Command yarat:
```csharp
// Application/Features/Commands/WarehouseCommands/CreateWarehouseCommand.cs
public class CreateWarehouseCommand : IRequest<IResult<DomainSuccess<CreateWarehouseDto>, DomainError>>
{
    public int CompanyId { get; set; }
    public string Name { get; set; } = default!;
    public string? Location { get; set; }
}

public class CreateWarehouseCommandHandler
    : IRequestHandler<CreateWarehouseCommand, IResult<DomainSuccess<CreateWarehouseDto>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _warehouseRepository;
    private readonly IRepository<Company, int> _companyRepository;
    private readonly ILocalizationService _localizer;

    public async Task<IResult<DomainSuccess<CreateWarehouseDto>, DomainError>> Handle(
        CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        // 1. User check
        var userId = Utilities.GetCurrentUserId();
        if (userId == Guid.Empty) return Result.Failure<...>(DomainError.Unauthorized(...));

        // 2. Validation
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<...>(DomainError.BadRequest(
                _localizer[nameof(ResponseMessages.WarehouseNameRequired)]));

        // 3. Company exists?
        var companyExists = await _companyRepository.AnyAsync(
            c => c.Id == request.CompanyId, cancellationToken);
        if (!companyExists) return Result.Failure<...>(DomainError.NotFound(
            _localizer[nameof(ResponseMessages.CompanyNotFound)]));

        // 4. Duplicate check
        var exists = await _warehouseRepository.GetAll()
            .AnyAsync(w => w.CompanyId == request.CompanyId
                        && w.Name == request.Name.Trim(), cancellationToken);
        if (exists) return Result.Failure<...>(DomainError.BadRequest(
            _localizer[nameof(ResponseMessages.WarehouseAlreadyExists)]));

        // 5. Create
        var warehouse = new Warehouse
        {
            CompanyId = request.CompanyId,
            Name = request.Name.Trim(),
            Location = request.Location,
            IsActive = true
        };

        await _warehouseRepository.AddAsync(warehouse);
        await _warehouseRepository.CommitAsync(cancellationToken);

        // 6. Return
        var dto = new CreateWarehouseDto
        {
            Id = warehouse.Id,
            Name = warehouse.Name,
            CreatedDate = warehouse.CreatedDate
        };

        return Result.Success<DomainSuccess<CreateWarehouseDto>, DomainError>(
            DomainSuccess<CreateWarehouseDto>.Created(dto,
                _localizer[nameof(ResponseMessages.WarehouseCreatedSuccessfully)]));
    }
}
```

### Addım 10 — Query yarat:
```csharp
// Application/Features/Queries/WarehouseQueries/GetWarehouseByIdQuery.cs
public class GetWarehouseByIdQuery : IRequest<IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetWarehouseByIdQueryHandler
    : IRequestHandler<GetWarehouseByIdQuery, IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _repository;
    private readonly ILocalizationService _localizer;

    public async Task<IResult<DomainSuccess<GetWarehouseDto>, DomainError>> Handle(
        GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(w => w.Id == request.Id)
            .Select(w => new GetWarehouseDto
            {
                Id = w.Id,
                CompanyId = w.CompanyId,
                Name = w.Name,
                IsActive = w.IsActive
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        return Result.Success<DomainSuccess<GetWarehouseDto>, DomainError>(
            DomainSuccess<GetWarehouseDto>.OK(dto,
                _localizer[nameof(ResponseMessages.WarehouseRetrievedSuccessfully)]));
    }
}
```

### Addım 11 — Controller yarat:
```csharp
// API/Controllers/Web/WarehousesController.cs
[Route("api/[controller]")]
[ApiController]
public class WarehousesController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator!.Send(command));
    }

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Respond(await Mediator!.Send(new GetWarehouseByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll()
        => Respond(await Mediator!.Send(new GetAllWarehousesQuery()));
}
```

### Addım 12 — Swagger-də test et:
```
http://localhost:7097/swagger
```

### Addım 13 — Seed data lazımdırsa:
`DevDbInitializer.SeedQueueDomainAsync()` metoduna `EnsureWarehouse(ctx, ...)` pattern-i əlavə et.

---

## 24. Checklist for Creating a New Project from this Architecture

Yeni layihə (məsələn Warehouse Management System) üçün tam checklist:

### Phase 1 — Solution yaratma:
- [ ] `dotnet new sln -n WarehouseManagementSystem`
- [ ] `dotnet new classlib -n Domain --framework net8.0`
- [ ] `dotnet new classlib -n Application --framework net8.0`
- [ ] `dotnet new classlib -n Infrastructure --framework net8.0`
- [ ] `dotnet new classlib -n Persistance --framework net8.0`
- [ ] `dotnet new webapi -n API --framework net8.0`
- [ ] Bütün project-ləri solution-a əlavə et
- [ ] Project reference-ları qurun:
  - Application → Domain
  - Infrastructure → Application, Domain
  - Persistance → Application
  - API → Application, Domain, Infrastructure, Persistance

### Phase 2 — NuGet paketləri:
**Domain:**
- [ ] `Microsoft.AspNetCore.Http.Abstractions 2.2.0` (StatusCodes üçün)

**Application:**
- [ ] `CSharpFunctionalExtensions` (ən son stable — IResult üçün **ZƏRURİ**)
- [ ] `MediatR 12.x`
- [ ] `AutoMapper 13.x`
- [ ] `FluentValidation 11.x`
- [ ] `Microsoft.EntityFrameworkCore` (EF Core interfaces üçün)

**Infrastructure:**
- [ ] `Microsoft.AspNetCore.Authentication.JwtBearer 8.x`
- [ ] `System.IdentityModel.Tokens.Jwt 8.x`
- [ ] `MailKit` (email üçün)
- [ ] `FrameworkReference: Microsoft.AspNetCore.App`

**Persistance:**
- [ ] `Microsoft.EntityFrameworkCore.SqlServer 8.x`
- [ ] `Microsoft.EntityFrameworkCore.Tools 8.x`
- [ ] `Microsoft.EntityFrameworkCore.Design 8.x`

**API:**
- [ ] `FluentValidation.AspNetCore`
- [ ] `Microsoft.AspNetCore.Authentication.JwtBearer 8.x`
- [ ] `Swashbuckle.AspNetCore`
- [ ] `Microsoft.Extensions.Localization`

### Phase 3 — Domain layer qurulması:
- [ ] `Domain/Common/Entities/IEntity.cs`
- [ ] `Domain/Common/Entities/ISoftDelete.cs`
- [ ] `Domain/Common/Entities/AuditedEntity.cs` (bütün audit interface-lər)
- [ ] `Domain/Common/Entities/BaseEntity.cs`
- [ ] `Domain/Common/Entities/BaseAuditedEntity.cs` (bütün audit field-ləri ilə)
- [ ] `Domain/Common/Entities/DomainError.cs` (DomainError + DomainSuccess + DomainSuccess<T>)
- [ ] `Domain/Common/Utility/Utilities.cs` (HashPassword, GetCurrentUserId, GetDateTimeNow)
- [ ] `Domain/Entities/User.cs` — **Guid key!**
- [ ] `Domain/Entities/Role.cs`
- [ ] `Domain/Entities/UserRole.cs`
- [ ] İlk domain entity-ləri (məsələn `Warehouse.cs`)

### Phase 4 — Application layer qurulması:
- [ ] `Application/Common/Interfaces/Repos/IRepository.cs`
- [ ] `Application/Common/Interfaces/Services/ILocalizationService.cs`
- [ ] `Application/Common/Interfaces/Services/ICurrentUserService.cs`
- [ ] `Application/Common/Interfaces/Services/IEmailService.cs`
- [ ] `Application/Common/Interfaces/Services/IJwtTokenService.cs`
- [ ] `Application/Common/Constants/ResponseMessages.cs` (ilkin mesajlarla)
- [ ] `Application/Common/Behaviors/RequestValidationBehavior.cs`
- [ ] `Application/DependencyInjectionApplication.cs`
- [ ] `Application/Features/Commands/` və `Application/Features/Queries/` qovluqları

### Phase 5 — Infrastructure layer qurulması:
- [ ] `Infrastructure/Security/JWT/TokenOptions.cs`
- [ ] `Infrastructure/Security/JWT/JwtTokenService.cs`
- [ ] `Infrastructure/Security/JWT/Configuration/JwtConfiguration.cs` (AddJwt extension)
- [ ] `Infrastructure/Security/Encryption/SecurityKeyHelper.cs`
- [ ] `Infrastructure/Services/CurrentUserService.cs`
- [ ] `Infrastructure/Services/LocalizationService.cs`
- [ ] `Infrastructure/Services/EmailService.cs`
- [ ] `Infrastructure/DependencyInjection.cs`

### Phase 6 — Persistance layer qurulması:
- [ ] `Persistance/Context/BaseDbContext.cs` (bütün DbSet-lər)
- [ ] `Persistance/Context/DevDbContext.cs` (SaveChangesAsync override, global filters, factory)
- [ ] `Persistance/Context/TestDbContext.cs` (eyni SaveChangesAsync, factory)
- [ ] `Persistance/Context/DevDbInitializer.cs` (EnsureX pattern)
- [ ] `Persistance/Context/TestDbContextInitializer.cs` (minimal seed)
- [ ] `Persistance/Repositories/EfRepository.cs`
- [ ] `Persistance/Configurations/BaseConfiguration/AuditedEntityConfiguration.cs`
- [ ] Hər entity üçün `XxxConfiguration.cs`
- [ ] `Persistance/DependencyInjection.cs` (AddPersistance, open-generic repo, DbContext seçimi)

### Phase 7 — İlk migration:
- [ ] Persistance qovluğuna `appsettings.json` köçür (connection string üçün)
- [ ] `dotnet ef migrations add Mig_Init --context DevDbContext --output-dir Migrations`
- [ ] `dotnet ef migrations add Mig_Init --context TestDbContext --output-dir Migrations/TestDb`

### Phase 8 — API layer qurulması:
- [ ] `API/Controllers/Base/BaseApiController.cs` (Respond<T> + Respond metodları + ApiResponse<T>)
- [ ] `API/Resources/az.json`, `en.json`, `ru.json`
- [ ] `API/Extensions/AddCustomSwagger.cs`
- [ ] `API/Extensions/CorsExtensions.cs`
- [ ] `API/Extensions/AuthorizationExtensions.cs`
- [ ] `API/Program.cs` (tam middleware pipeline)
- [ ] `API/appsettings.json` + `appsettings.Development.json`
- [ ] İlk controller (məsələn `UsersController.cs` — login + create)

### Phase 9 — SignalR əlavəsi (lazımdırsa):
- [ ] `Application/Common/Interfaces/Hubs/IXxxHubClient.cs`
- [ ] `Application/Common/Interfaces/Hubs/IXxxRealtimeNotifier.cs`
- [ ] `Infrastructure/SignalR/XxxGroupNames.cs`
- [ ] `Infrastructure/SignalR/XxxConnectionManager.cs`
- [ ] `API/Hubs/XxxHub.cs`
- [ ] `API/Services/XxxRealtimeNotifier.cs`
- [ ] `builder.Services.AddSignalR()`
- [ ] `app.MapHub<XxxHub>("/hubs/xxx")`

### Phase 10 — Test:
- [ ] `dotnet run` → Swagger açılır?
- [ ] Login endpoint işləyir?
- [ ] Admin user yaradıldı?
- [ ] İlk entity CRUD işləyir?

---

## 25. Instructions for Claude Opus 4.8

> **Azərbaycanca xülasə:** Bu bölmə Claude Opus 4.8 modeli üçündür. Bu modelin vəzifəsi yuxarıdakı bütün arxitektura sənədinə əsasən yeni bir layihə (məsələn Warehouse Management System) sıfırdan qurmaq və ya yeni feature əlavə etməkdir. Aşağıdakı ingiliscə instruction-lar bu agent üçün konkret iş xəritəsidir.

---

### Instructions for Claude Opus 4.8 — Building a New Project from this Architecture

#### Core Principles You Must Follow:

1. **Every entity** must extend `BaseAuditedEntity<TKey>` where TKey is `int` for most entities and `Guid` for User.
2. **Every entity** must have `IsDeleted`, `CreatedDate`, `CreatedUserId (Guid?)`, `LastModifiedDate`, `LastModifiedUserId (Guid?)`, `DeletedDate`, `DeletedUserId (Guid?)` — inherited from `BaseAuditedEntity`.
3. **Every handler** must return `IResult<DomainSuccess<TDto>, DomainError>` using `CSharpFunctionalExtensions`.
4. **Every handler** must use `_localizer[nameof(ResponseMessages.XKey)]` for all messages.
5. **Never** return raw entity from a handler — always return a DTO.
6. **Never** store denormalized foreign keys if they can be derived through navigation. Instead include the navigation chain.
7. **Soft delete** is the only delete mechanism. `DeleteAsync()` on the repository sets `IsDeleted = true`.
8. **Open-generic repository** — register once: `services.AddScoped(typeof(IRepository<,>), typeof(EfRepository<,>))`. No per-entity registration needed.
9. **Global query filter** — automatically applied to all `ISoftDelete` entities. Handlers don't need to add `!x.IsDeleted` unless they call `IgnoreQueryFilters()`.
10. **Two DbContexts** — one for Dev, one for Test/Production. Both registered and resolved via `DatabaseSettings:UseDevDbAsDefault` flag.
11. **Migration folders** — Dev migrations in `Persistance/Migrations/`, Test migrations in `Persistance/Migrations/TestDb/`.
12. **Startup** — both DbContexts are migrated at startup via their respective initializers.
13. **SignalR notifier** — the implementation lives in the API layer (not Infrastructure) because it depends on `IHubContext<THub>`.
14. **FIFO global ticket pool** — QueueTicket is created with `DeskId = NULL`. Operator pulls from pool based on their `UserDepartmentRequestType` capabilities.
15. **DeskSession** — operator must open a session on a desk before calling next ticket. Session tracks break state.

#### Step-by-Step Project Bootstrap:

```
Step 1: Create solution and projects
  dotnet new sln -n ProjectName
  dotnet new classlib -n Domain
  dotnet new classlib -n Application
  dotnet new classlib -n Infrastructure
  dotnet new classlib -n Persistance
  dotnet new webapi -n API

Step 2: Add references
  Application → Domain
  Infrastructure → Application, Domain
  Persistance → Application
  API → Application, Domain, Infrastructure, Persistance

Step 3: Add NuGet packages (see Section 2 above for complete list)
  Critical: CSharpFunctionalExtensions in Application
  Critical: MediatR in Application and Infrastructure
  Critical: Microsoft.EntityFrameworkCore.SqlServer in Persistance and Infrastructure

Step 4: Create Domain base classes (copy exactly from Section 5):
  IEntity, ISoftDelete, IAudited + audit interfaces,
  BaseEntity<T>, BaseAuditedEntity<T>, BaseTimestampedEntity<T>,
  DomainError, DomainSuccess, DomainSuccess<T>

Step 5: Create Utilities class (copy HashPassword, GetCurrentUserId, GetDateTimeNowByEnvironment)

Step 6: Create Application interfaces:
  IRepository<TEntity, TPrimaryKey>, ILocalizationService, ICurrentUserService,
  IEmailService, IJwtTokenService

Step 7: Create ResponseMessages.cs (at minimum: generic errors + first module messages)

Step 8: Create RequestValidationBehavior.cs (FluentValidation MediatR pipeline)

Step 9: Create DependencyInjectionApplication.cs

Step 10: Create Infrastructure services:
  JwtTokenService, CurrentUserService, LocalizationService, EmailService

Step 11: Create Infrastructure DependencyInjection.cs

Step 12: Create BaseDbContext with DbSets

Step 13: Create DevDbContext and TestDbContext (both with SaveChangesAsync override and global filters)

Step 14: Create AuditedEntityConfiguration<T> and first entity configurations

Step 15: Create EfRepository<TEntity, TPrimaryKey>

Step 16: Create Persistance DependencyInjection.cs (open-generic repo, both DbContexts, UseDevDb flag)

Step 17: Create DevDbInitializer and TestDbContextInitializer

Step 18: Create first migrations:
  dotnet ef migrations add Mig_Init --context DevDbContext --output-dir Migrations
  dotnet ef migrations add Mig_Init --context TestDbContext --output-dir Migrations/TestDb

Step 19: Create BaseApiController (with Respond<T> and ApiResponse<T>)

Step 20: Create Program.cs (full middleware pipeline, DI wiring, startup migration)

Step 21: Create first Controller (Users — login endpoint)

Step 22: Create az.json, en.json, ru.json resource files

Step 23: Run and test via Swagger
```

#### Warnings — Things NOT to Do:

- ❌ Do NOT use `DeleteBehavior.Cascade` — always use `DeleteBehavior.Restrict`
- ❌ Do NOT call `context.SaveChangesAsync()` directly in handlers — use `repository.CommitAsync(ct)`
- ❌ Do NOT store `FloorId` on Desk or `CompanyId` on Department if they can be navigated
- ❌ Do NOT return entity directly from handler — always project to DTO
- ❌ Do NOT register a specific `IRepository<Company, int>` explicitly — let open-generic handle it
- ❌ Do NOT forget `AuditedEntityConfiguration<T>` at the end of each entity configuration
- ❌ Do NOT use `[Authorize]` on individual actions if global authorization policy is set — use it only where needed
- ❌ Do NOT put the SignalR notifier implementation in Infrastructure — it belongs in API layer
- ❌ Do NOT hardcode messages in handlers — always use `ResponseMessages` + `ILocalizationService`
- ❌ Do NOT use `int?` for `CreatedUserId` — it is `Guid?` in this architecture

---

## 26. Differences Between Documentation and Actual Code

> Bu bölmə README_AZ.md + init.md ilə real kodun fərqlərini göstərir. Yeni layihə qurarkən **real koda** əsaslanın.

### 1. Fiziki ierarxiya fərqli:

| README/init.md yazır | Real kod nədir |
|---------------------|----------------|
| `Company → Floor → Department → Desk` | `Company → Floor → Room → Desk` (fiziki), `Company → Department` (business, ayrı) |
| Department Floor-a bağlıdır | Department birbaşa Company-yə bağlıdır (FloorId yoxdur) |
| Desk Department-a bağlıdır | Desk yalnız Room-a bağlıdır (DepartmentId yoxdur) |

### 2. Room entity — README-də yoxdur:
Real kodda `Room` entity-si var: `Floor → Room → Desk`. Bu entity README-də heç qeyd olunmayıb.

### 3. QueueStatus enum dəyərləri fərqlidir:

| README yazır | Real kod |
|-------------|----------|
| Waiting = 1 | Waiting = 0 |
| Called = 2 | Called = 1 |
| Served = 3 | Served = 2 |
| Redirected = 4 | — (Redirected yoxdur) |
| Cancelled = 5 | NoShow = 3, Cancelled = 4, Transferred = 5 |

### 4. QueueTicket dizaynı fərqlidir:

| README yazır | Real kod |
|-------------|----------|
| `DepartmentId`, `CompanyId` derived (saxlanmır) | Bu sahələr QueueTicket-də **saxlanır** (Waiting-dən əvvəl set olunur) |
| Ticket yarananda DeskId var | Ticket yarananda DeskId = NULL (global FIFO) |
| CallNext → DeskId seçilir | Yarananda DeskId yoxdur, CallNext-də set olunur |

### 5. DeskSession entity — README-də yoxdur:
Operator desk-i "aktiv" etmək üçün session açmalıdır. Bu entity README-də qeyd olunmayıb.

### 6. Break sistemi — README-də yoxdur:
`BreakPolicy`, `DeskSessionBreak`, `StartBreak`, `EndBreak` — bunların heçbiri README-də yoxdur.

### 7. UserDepartmentRequestType — README-də yoxdur:
Bu 3-yönlü capability cədvəli ticket routing üçün kritikdir, lakin README-də qeyd edilməyib. Ticket routing "uyğun operator" tapır: `UserDepartmentRequestType` bazasında.

### 8. DeskRequestType (junction) silinib:
README-də `DeskRequestType` junction-u var (masanın hansı request type-lara baxdığı). Real kodda bu yoxdur — routing `UserDepartmentRequestType` üzərindən olur.

### 9. OperatorDesk — IsPrimary yoxdur:
README-də `IsPrimary` sahəsi var. Real kodda yoxdur. Bir user yalnız bir aktiv masa assignment-inə sahib ola bilər.

### 10. CallNext command adı fərqlidir:
README-də `CallNextCustomerCommand` yazılır, real kodda `CallNextCommand`-dır. Həm də real kod həm finish, həm call next əməliyyatını bir düymədə birləşdirir.

### 11. User entity sahələri fərqlidir:
README-də olmayan sahələr real User-də var: `FinCode`, `SerialNumber`, `FatherName`, `UserImageUrl`.

### 12. appsettings.json şifahi məlumat:
README-də:
```json
"SupportedCultures": ["az-AZ", "en-US", "ru-RU"]
```
Real kodda:
```json
"SupportedCultures": ["az", "en", "ru"]
```
Localization service iki hərfli ISO kodu (`az`, `en`, `ru`) istifadə edir.

### 13. Migration qovluğu fərqlidir:
README-də `Persistance/Migrations/QueueManagementDevDb/` yazılır. Real kodda dev migration-lar birbaşa `Persistance/Migrations/`-dədir (alt qovluq yoxdur). Test migration-lar `Persistance/Migrations/QueueManagementTestDb/`-dədir.

### 14. TicketCode prefix mənbəyi:
README-dəki izahdan fərqli olaraq, real kodda `TicketPrefix` sahəsi `Department`-də deyil, **`RequestType`**-dadır.

### 15. DeskNumber tipi string:
README-də deskNumber integer kimi təqdim olunur. Real kodda `string`-dir (məs. "A12", "V1", "G1").

### 16. İki DB hər zaman startup-da migrate olunur:
README "DevDbInitializer ilk başlanğıcda tətbiq edir" deyir. Lakin real kodda həm Dev, həm Test DB hər startup-da `MigrateAsync()` çağırılır.

---

*Bu sənəd `2026-06-11` tarixinə uyğun real layihə kodu üzərindən hazırlanmışdır. Layihə dəyişsə, sənəd də yenilənməlidir.*
