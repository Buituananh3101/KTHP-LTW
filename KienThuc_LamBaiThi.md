# TỔNG HỢP KIẾN THỨC & PHƯƠNG PHÁP LÀM BÀI THI LẬP TRÌNH WEB (ASP.NET CORE MVC)

Tài liệu này được tổng hợp từ 6 bài thực hành (`Lab1.pdf` – `Lab6.pdf`), đóng vai trò là cẩm nang hướng dẫn từng bước để giải quyết trọn vẹn các dạng bài thi kết thúc học phần Lập trình Web.

---

## MỤC LỤC NHANH (QUY TRÌNH LÀM BÀI THI CHUẨN)
1. **Phần 1: Khởi tạo Project & Kết nối CSDL (EF Core - Lab 4)**
2. **Phần 2: Tích hợp Template Layout, Partial View & ViewComponent (Lab 2)**
3. **Phần 3: Hiển thị dữ liệu, Routing & Tag Helpers (Lab 1 & Lab 4)**
4. **Phần 4: CRUD (Create, Edit, Delete) & Validation (Lab 1, Lab 3, Lab 4)**
5. **Phần 5: Lọc dữ liệu đồng bộ & AJAX (Lab 5)**
6. **Phần 6: Phân trang kết hợp Lọc & Tìm kiếm với AJAX (Lab 6)**
7. **Checklist các lỗi hay gặp khi đi thi**

---

## PHẦN 1: KẾT NỐI CSDL VỚI ENTITY FRAMEWORK CORE (LAB 4)

Trong bài thi thực tế, thường sẽ có sẵn file `.sql` để chạy tạo Database (Database First), hoặc yêu cầu tạo Model sinh Database (Code First).

### 1.1. Các gói NuGet cần cài đặt
Cài qua Package Manager Console (PMC) hoặc Manage NuGet Packages (chọn phiên bản khớp với .NET của project, ví dụ .NET 6 -> `6.0.x`, .NET 8 -> `8.0.x`, .NET 10 -> `10.0.x`):
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.Design` (bắt buộc nếu dùng Database First / Scaffolding)
- `Microsoft.EntityFrameworkCore.Tools` (để dùng lệnh `Scaffold-DbContext` trong PMC)

### 1.2. Cách 1: Database First (Phổ biến nhất khi đề cho sẵn file `.sql`)
1. Mở SQL Server Management Studio (SSMS), chạy file `.sql` để tạo CSDL.
2. Mở **Package Manager Console** (`Tools -> NuGet Package Manager -> Package Manager Console`), chạy lệnh:
   ```powershell
   Scaffold-DbContext "Data Source=TEN_SERVER;Initial Catalog=TEN_DB;Integrated Security=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Force
   ```
   *(Nếu dùng SQL Authentication với `sa`: thay `Integrated Security=True;` bằng `User ID=sa;Password=MAT_KHAU;`)*
   *(Nếu muốn chỉ định project: thêm `-Project TenProject`)*
3. Lưu Connection String vào `appsettings.json`:
   ```json
   "ConnectionStrings": {
     "SchoolContext": "Data Source=TEN_SERVER;Initial Catalog=TEN_DB;Integrated Security=True;TrustServerCertificate=True;"
   }
   ```
4. Đăng ký `DbContext` trong `Program.cs` (trước `builder.Build()`):
   ```csharp
   builder.Services.AddDbContext<SchoolContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("SchoolContext")));
   ```

### 1.3. Cách 2: Code First (Từ Model sinh Database)
1. **Tạo Model**:
   - Khai báo khóa chính (`<Class>ID` hoặc `Id`). Nếu khóa chính không tự tăng, thêm `[DatabaseGenerated(DatabaseGeneratedOption.None)]`.
   - Khai báo khóa ngoại (vd: `public int MajorID { get; set; }`) và Navigation Property (`public virtual Major? Major { get; set; }`).
   - Phía bảng "1" khởi tạo `ICollection`:
     ```csharp
     public Major() { Learners = new HashSet<Learner>(); }
     public virtual ICollection<Learner> Learners { get; set; }
     ```
2. **Tạo `DbContext`** (trong thư mục `Data/SchoolContext.cs`):
   ```csharp
   public class SchoolContext : DbContext
   {
       public SchoolContext(DbContextOptions<SchoolContext> options) : base(options) { }
       public virtual DbSet<Course> Courses { get; set; }
       public virtual DbSet<Learner> Learners { get; set; }
       public virtual DbSet<Enrollment> Enrollments { get; set; }
       public virtual DbSet<Major> Majors { get; set; }

       protected override void OnModelCreating(ModelBuilder modelBuilder)
       {
           modelBuilder.Entity<Major>().ToTable(nameof(Major));
           modelBuilder.Entity<Course>().ToTable(nameof(Course));
           modelBuilder.Entity<Learner>().ToTable(nameof(Learner));
           modelBuilder.Entity<Enrollment>().ToTable(nameof(Enrollment));
       }
   }
   ```
3. **Tạo dữ liệu mẫu (`Data/DbInitializer.cs`)** (nếu đề yêu cầu):
   - Dùng `context.Database.EnsureCreated();` và kiểm tra `if (context.Majors.Any()) return;` trước khi `Add` và `SaveChanges()`.
   - Gọi trong `Program.cs` sau `var app = builder.Build();`:
     ```csharp
     using (var scope = app.Services.CreateScope())
     {
         var services = scope.ServiceProvider;
         DbInitializer.Initialize(services);
     }
     ```

---

## PHẦN 2: TÍCH HỢP TEMPLATE LAYOUT, PARTIAL VIEW & VIEWCOMPONENT (LAB 2)

### 2.1. Đưa Web Template vào làm Layout
1. Copy toàn bộ thư mục `css`, `js`, `images`/`assets` của template vào thư mục `wwwroot/`.
2. Trong `Views/Shared/`, tạo file `MyLayout.cshtml` (Razor View - Empty).
3. Copy toàn bộ HTML từ `index.html` của template vào `MyLayout.cshtml`.
4. **Sửa đường dẫn tài nguyên** trong `<head>` và cuối `<body>` thêm `~/` ở đầu:
   - `href="css/styles.css"` $\rightarrow$ `href="~/css/styles.css"`
   - `src="js/scripts.js"` $\rightarrow$ `src="~/js/scripts.js"`
5. Sửa `<title>@ViewData["Title"] - Management System</title>`.
6. Đặt `@RenderBody()` vào vị trí nội dung chính (thường là bên trong thẻ `<main>`).
7. Cuối thẻ `<body>` (sau thẻ `<script>` của jQuery và `scripts.js`), thêm:
   ```cshtml
   <script src="~/lib/jquery/dist/jquery.min.js"></script>
   @RenderSection("Scripts", required: false)
   ```
   *(Lưu ý: Phải import `jquery.min.js` trước `@RenderSection("Scripts", required: false)` thì các script AJAX ở View con mới chạy được!)*

### 2.2. Tách Partial View tĩnh
1. Trong `Views/Shared/`, tạo các Razor View (tick **Create as a partial view**): ví dụ `TopNav.cshtml`, `LeftMenu.cshtml`, `Footer.cshtml`.
2. Cắt (Cut) từng khối HTML tương ứng từ `MyLayout.cshtml` dán vào các file Partial View đó.
3. Trong `MyLayout.cshtml`, gọi lại bằng Tag Helper:
   ```cshtml
   <partial name="TopNav" />
   <partial name="LeftMenu" />
   <partial name="Footer" />
   ```

### 2.3. Cấu hình Layout cho View con
Trong View (ví dụ `Index.cshtml`) hoặc trong `Views/_ViewStart.cshtml`:
```cshtml
@{
    ViewData["Title"] = "Student List";
    Layout = "~/Views/Shared/MyLayout.cshtml";
}
```

### 2.4. Sử dụng `@section` trong View con
```cshtml
@section Scripts {
    <script>
        // Code JS/jQuery riêng cho View này
    </script>
}
```

### 2.5. Sử dụng `ViewComponent` (Strongly Typed PartialView - Render Menu/Danh mục động từ CSDL)
Dùng khi cần hiển thị một thành phần giao diện có dữ liệu riêng (ví dụ: Menu bên trái, Thanh lọc chuyên ngành `Major`, Danh mục sản phẩm...).
1. Tạo thư mục `ViewComponents` (ngang cấp `Models`, `Views`, `Controllers`).
2. Tạo class có hậu tố `ViewComponent` và kế thừa `ViewComponent`, ví dụ `MajorViewComponent.cs`:
   ```csharp
   using Microsoft.AspNetCore.Mvc;
   using MyWebApp.Data;
   using MyWebApp.Models;

   namespace MyWebApp.ViewComponents
   {
       public class MajorViewComponent : ViewComponent
       {
           private readonly SchoolContext db;
           public MajorViewComponent(SchoolContext _context)
           {
               db = _context;
           }

           public async Task<IViewComponentResult> InvokeAsync()
           {
               var majors = db.Majors.ToList();
               return View("RenderMajor", majors);
           }
       }
   }
   ```
3. **Tạo View cho ViewComponent (Đúng chuẩn thư mục bắt buộc)**:
   - Đường dẫn: `Views/Shared/Components/<Tên_Class_Bỏ_ViewComponent>/<Tên_View>.cshtml`
   - Ví dụ với `MajorViewComponent`: `Views/Shared/Components/Major/RenderMajor.cshtml`
   - Đầu file khai báo `@model IEnumerable<Major>` và dùng `@foreach` để render.
4. **Gọi ViewComponent** trong Layout hoặc View:
   ```cshtml
   @await Component.InvokeAsync("Major")
   ```

---

## PHẦN 3: HIỂN THỊ DỮ LIỆU, ROUTING & RAZOR TAG HELPERS (LAB 1 & LAB 4)

### 3.1. Controller lấy danh sách (kèm bảng liên kết)
```csharp
public class LearnerController : Controller
{
    private readonly SchoolContext db;
    public LearnerController(SchoolContext context)
    {
        db = context;
    }

    public IActionResult Index()
    {
        // Luôn dùng .Include() nếu cần hiển thị tên từ bảng khóa ngoại (vd: s.Major.MajorName)
        var learners = db.Learners.Include(m => m.Major).ToList();
        return View(learners);
    }
}
```

### 3.2. Hiển thị bảng trên View (`Index.cshtml`)
- Khai báo `@model IEnumerable<Learner>`
- Dùng `@foreach (var s in Model)` để render từng `<tr>`.
- Xử lý giá trị Enum hoặc Bool:
  - Toán tử 3 ngôi: `@(s.Gender == Gender.Male ? "Nam" : "Nữ")` hoặc `@(s.IsRegular ? "Chính quy" : "Phi chính quy")`.
  - Hoặc `switch-case` trong khối `@{ ... }` cho Enum có nhiều giá trị.
- Link chức năng dùng Tag Helper:
  ```cshtml
  <a asp-action="Edit" asp-route-id="@s.LearnerID">Edit</a> |
  <a asp-action="Delete" asp-route-id="@s.LearnerID">Delete</a>
  <a asp-action="Create" class="btn btn-primary">Create New</a>
  ```

### 3.3. Cấu hình Route (Lab 1)
- Dùng Attribute Routing trên Action hoặc Controller:
  ```csharp
  [Route("Admin/Student/List")]
  public IActionResult Index() { ... }
  ```
- Hoặc cấu hình trong `Program.cs`:
  ```csharp
  app.MapControllerRoute(
      name: "default",
      pattern: "{controller=Home}/{action=Index}/{id?}");
  ```

---

## PHẦN 4: CRUD & VALIDATION (LAB 1, LAB 3, LAB 4)

### 4.1. Validation với Data Annotations trong Model (Lab 3)
Import `using System.ComponentModel.DataAnnotations;`:
```csharp
[Display(Name = "Họ tên")]
[Required(ErrorMessage = "Họ tên bắt buộc phải nhập")]
[StringLength(100, MinimumLength = 4, ErrorMessage = "Tên từ 4 đến 100 ký tự")]
public string? Name { get; set; }

[Required(ErrorMessage = "Email bắt buộc phải được nhập")]
[RegularExpression(@"[A-Za-z0-9._%+-]+@gmail\.com", ErrorMessage = "Email phải có đuôi gmail.com")]
public string? Email { get; set; }

[Required(ErrorMessage = "Mật khẩu bắt buộc nhập")]
[StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu tối thiểu 8 ký tự")]
[RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$", ErrorMessage = "Phải có chữ hoa, chữ thường, số và ký tự đặc biệt")]
public string? Password { get; set; }

[Required(ErrorMessage = "Điểm bắt buộc nhập")]
[Range(0.0, 10.0, ErrorMessage = "Điểm phải từ 0.0 đến 10.0")]
public float? Score { get; set; }

[DataType(DataType.Date)]
[Range(typeof(DateTime), "1/1/1963", "12/31/2005", ErrorMessage = "Ngày sinh không hợp lệ")]
[Required]
public DateTime DateOfBirth { get; set; }
```

### 4.2. Form Create / Edit & Hiển thị lỗi trên View
- Hiển thị tổng hợp lỗi: `<div asp-validation-summary="All" class="text-danger"></div>`
- Hiển thị lỗi từng trường: `<span asp-validation-for="FirstMidName" class="text-danger"></span>`
- Dropdown khóa ngoại: `<select asp-for="MajorID" class="form-control" asp-items="@ViewBag.MajorID"></select>`
- Dropdown từ Enum: `<select asp-for="Branch" class="form-control" asp-items="Html.GetEnumSelectList<Branch>()"></select>`
- Radio button:
  ```cshtml
  @foreach (var gender in ViewBag.AllGenders)
  {
      <label class="radio-inline">
          <input type="radio" asp-for="Gender" value="@gender" id="Gender@(gender)" /> @gender
      </label>
  }
  ```

### 4.3. Action Create (GET & POST)
```csharp
public IActionResult Create()
{
    ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName");
    return View();
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create([Bind("FirstMidName,LastName,MajorID,EnrollmentDate")] Learner learner)
{
    if (ModelState.IsValid)
    {
        db.Learners.Add(learner);
        db.SaveChanges();
        return RedirectToAction(nameof(Index));
    }
    // Bắt buộc nạp lại ViewBag khi ModelState không hợp lệ
    ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName");
    return View(learner);
}
```

### 4.4. Action Edit (GET & POST)
- **Lưu ý ở View `Edit.cshtml`**: Phải có `<input type="hidden" asp-for="LearnerID" />` và `asp-route-id="@Model.LearnerID"` ở thẻ `<form>`.
```csharp
public IActionResult Edit(int? id)
{
    if (id == null || db.Learners == null) return NotFound();
    var learner = db.Learners.Find(id);
    if (learner == null) return NotFound();
    ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName", learner.MajorID);
    return View(learner);
}

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Edit(int id, [Bind("LearnerID,FirstMidName,LastName,MajorID,EnrollmentDate")] Learner learner)
{
    if (id != learner.LearnerID) return NotFound();
    if (ModelState.IsValid)
    {
        try
        {
            db.Update(learner);
            db.SaveChanges();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!LearnerExists(learner.LearnerID)) return NotFound();
            else throw;
        }
        return RedirectToAction(nameof(Index));
    }
    ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName", learner.MajorID);
    return View(learner);
}

private bool LearnerExists(int id)
{
    return (db.Learners?.Any(e => e.LearnerID == id)).GetValueOrDefault();
}
```

### 4.5. Action Delete (GET & POST)
- Kiểm tra ràng buộc khóa ngoại ở bảng con trước khi cho phép xóa:
```csharp
public IActionResult Delete(int? id)
{
    if (id == null || db.Learners == null) return NotFound();
    var learner = db.Learners.Include(l => l.Major)
                             .Include(e => e.Enrollments)
                             .FirstOrDefault(m => m.LearnerID == id);
    if (learner == null) return NotFound();
    if (learner.Enrollments.Count() > 0)
    {
        return Content("This learner has some enrollments, can't delete!");
    }
    return View(learner);
}

[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public IActionResult DeleteConfirmed(int id)
{
    if (db.Learners == null) return Problem("Entity set 'Learners' is null.");
    var learner = db.Learners.Find(id);
    if (learner != null)
    {
        db.Learners.Remove(learner);
    }
    db.SaveChanges();
    return RedirectToAction(nameof(Index));
}
```
*(Mẹo nhanh: Trong Visual Studio, có thể chuột phải `Controllers -> Add -> Controller -> MVC Controller with views, using Entity Framework` để Scaffold tự động toàn bộ CRUD, sau đó chỉnh sửa lại theo yêu cầu đề bài!)*

---

## PHẦN 5: LỌC DỮ LIỆU ĐỒNG BỘ & KHÔNG ĐỒNG BỘ VỚI AJAX (LAB 5)

### 5.1. Lọc đồng bộ (Load lại cả trang)
1. Tạo `MajorViewComponent` lấy danh sách `Major`.
2. Trong `RenderMajor.cshtml`:
   ```cshtml
   @model IEnumerable<Major>
   <ul class="nav">
       @foreach (var m in Model)
       {
           <li class="nav-item">
               <a asp-controller="Learner" asp-action="Index" asp-route-mid="@m.MajorID" class="nav-link">@m.MajorName</a>
           </li>
       }
   </ul>
   ```
3. Trong `LearnerController`:
   ```csharp
   public IActionResult Index(int? mid)
   {
       var learners = mid == null
           ? db.Learners.Include(m => m.Major).ToList()
           : db.Learners.Where(l => l.MajorID == mid).Include(m => m.Major).ToList();
       return View(learners);
   }
   ```

### 5.2. Lọc không đồng bộ với AJAX (Chỉ load lại bảng)
1. **Sửa `RenderMajor.cshtml`**: Gắn `id="@m.MajorID"` vào `<li>`, bỏ `asp-controller`, `asp-action`, `asp-route-mid`:
   ```cshtml
   <li class="nav-item" id="@m.MajorID">
       <a class="nav-link" style="cursor:pointer">@m.MajorName</a>
   </li>
   ```
2. **Tạo Action trả về `PartialView`** trong `LearnerController`:
   ```csharp
   public IActionResult LearnerByMajorID(int mid)
   {
       var learners = db.Learners.Where(l => l.MajorID == mid).Include(m => m.Major).ToList();
       return PartialView("LearnerTable", learners);
   }
   ```
3. **Tạo PartialView `Views/Learner/LearnerTable.cshtml`**: Chứa `@model IEnumerable<Learner>` và toàn bộ thẻ `<table>...</table>`.
4. **Sửa `Index.cshtml`**:
   - Bọc thẻ `<table>` trong `<div id="content"> ... </div>`.
   - Thêm `@section Scripts`:
     ```cshtml
     @section Scripts {
         <script>
             $(".nav li").click(function (e) {
                 var id = $(this).attr("id");
                 $.ajax({
                     url: "LearnerByMajorID", // Hoặc "@Url.Action("LearnerByMajorID", "Learner")"
                     data: { mid: id },
                     success: function (response) {
                         $("div#content").html(response);
                     }
                 });
             });
         </script>
     }
     ```

---

## PHẦN 6: PHÂN TRANG KẾT HỢP LỌC & TÌM KIẾM VỚI AJAX (LAB 6)

Đây là phần nâng cao thường xuất hiện ở câu điểm cao trong đề thi.

### 6.1. Controller (`LearnerController.cs`)
1. Khai báo biến kích thước trang: `private int pageSize = 3;`
2. Sửa `Index(int? mid)` để trả về trang 1 và tổng số trang `ViewBag.pageNum`:
   ```csharp
   public IActionResult Index(int? mid)
   {
       var learners = (IQueryable<Learner>)db.Learners.Include(m => m.Major);
       if (mid != null)
       {
           learners = db.Learners.Where(l => l.MajorID == mid).Include(m => m.Major);
       }
       int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
       ViewBag.pageNum = pageNum;
       var result = learners.Take(pageSize).ToList();
       return View(result);
   }
   ```
3. Viết Action `LearnerFilter(int? mid, string? keyword, int? pageIndex)`:
   ```csharp
   public IActionResult LearnerFilter(int? mid, string? keyword, int? pageIndex)
   {
       var learners = (IQueryable<Learner>)db.Learners;
       int page = (int)(pageIndex == null || pageIndex <= 0 ? 1 : pageIndex);

       if (mid != null)
       {
           learners = learners.Where(l => l.MajorID == mid);
           ViewBag.mid = mid;
       }
       if (!string.IsNullOrEmpty(keyword))
       {
           learners = learners.Where(l => l.FirstMidName.ToLower().Contains(keyword.ToLower()));
           ViewBag.keyword = keyword;
       }

       int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
       ViewBag.pageNum = pageNum;

       var result = learners.Skip(pageSize * (page - 1))
                            .Take(pageSize)
                            .Include(m => m.Major)
                            .ToList();
       return PartialView("LearnerTable", result);
   }
   ```

### 6.2. PartialView `LearnerTable.cshtml` & View `Index.cshtml`
1. **Form tìm kiếm** (đặt ở `Index.cshtml`, ngoài `div#content`):
   ```cshtml
   <form class="d-none d-md-inline-block form-inline ms-auto me-0 me-md-3 my-2 my-md-0">
       <div class="input-group">
           <input id="keyword" class="form-control" name="keyword" type="text" placeholder="Search learner" />
           <button id="btnSearch" class="btn btn-primary" type="button">
               <i class="fas fa-search"></i>
           </button>
       </div>
   </form>
   ```
2. **Nội dung bên trong `<div id="content">` (và trong file `LearnerTable.cshtml`)**:
   Phải chứa **cả `<table>` VÀ thanh phân trang `<ul class="pagination">`**:
   ```cshtml
   <table class="table table-striped">
       <!-- thead & tbody -->
   </table>

   <ul class="pagination">
       @for (int i = 1; i <= ViewBag.pageNum; i++)
       {
           <li class="page-item" page="@i"
               @(ViewBag.mid != null ? $"mid={ViewBag.mid}" : "")
               @(ViewBag.keyword != null ? $"keyword={ViewBag.keyword}" : "")>
               <a class="page-link" style="cursor:pointer">@i</a>
           </li>
       }
   </ul>
   ```
   *(Lưu ý: Dùng `@(ViewBag.mid != null ? $"mid={ViewBag.mid}" : "")` hoặc `'@ViewBag.keyword'` có nháy đơn nếu keyword có khoảng trắng!)*

3. **Script AJAX trong `@section Scripts` của `Index.cshtml`**:
   ```cshtml
   @section Scripts {
       <script>
           // 1. Click chuyển trang (BẮT BUỘC dùng $('body').on('click', ...) vì li.page-item được render lại qua AJAX)
           $('body').on('click', 'li.page-item', function (e) {
               var page = $(this).attr("page");
               var mid = $(this).attr("mid");
               var keyword = $(this).attr("keyword");
               var data = { mid: mid, keyword: keyword, pageIndex: page };
               $.ajax({
                   url: "@Url.Action("LearnerFilter", "Learner")",
                   data: data,
                   success: function (response) {
                       $("div#content").html(response);
                   }
               });
           });

           // 2. Click lọc theo Major
           $(".nav li").click(function (e) {
               var id = $(this).attr("id");
               var data = { mid: id };
               $.ajax({
                   url: "@Url.Action("LearnerFilter", "Learner")",
                   data: data,
                   success: function (response) {
                       $("div#content").html(response);
                   }
               });
           });

           // 3. Click nút tìm kiếm
           $("button#btnSearch").click(function (e) {
               var keyword = $("#keyword").val();
               var data = { keyword: keyword };
               $.ajax({
                   url: "@Url.Action("LearnerFilter", "Learner")",
                   data: data,
                   success: function (response) {
                       $("div#content").html(response);
                   }
               });
           });
       </script>
   }
   ```

---

## PHẦN 7: CHECKLIST CÁC LỖI HAY GẶP KHI ĐI THI

1. **Lỗi `NullReferenceException` ở View khi hiển thị tên bảng liên kết** (vd: `@s.Major.MajorName`):
   - *Nguyên nhân*: Quên `.Include(m => m.Major)` trong Controller.
2. **Lỗi Validation luôn `ModelState.IsValid == false` ở `Create`/`Edit`**:
   - *Nguyên nhân*: Navigation property trong Model (vd: `public virtual Major? Major { get; set; }`) không có dấu `?` (nullable) khiến .NET 6/8/10 tự động bắt buộc nhập `Major` khi submit form.
   - *Khắc phục*: Thêm `?` thành `Major?` hoặc dùng `[Bind("...")]` chỉ bind các trường từ form, hoặc thêm `[ValidateNever]` trên navigation property.
3. **Lỗi mất dữ liệu Dropdown (`ViewBag.MajorID`) khi submit form bị lỗi validation**:
   - *Nguyên nhân*: Trong `[HttpPost] Create` / `Edit`, khi `ModelState.IsValid == false`, quên gán lại `ViewBag.MajorID = new SelectList(...)` trước khi `return View(model)`.
4. **Lỗi click nút phân trang (trang 2, 3...) chỉ chạy được lần đầu, sau khi lọc/chuyển trang thì bấm không ăn**:
   - *Nguyên nhân*: Dùng `$("li.page-item").click(...)` thay vì `$('body').on('click', 'li.page-item', ...)`.
5. **Lỗi `$ is not defined` khi chạy AJAX**:
   - *Nguyên nhân*: Trong `MyLayout.cshtml`, thiếu `<script src="~/lib/jquery/dist/jquery.min.js"></script>` hoặc đặt nó **sau** `@RenderSection("Scripts", required: false)`.
6. **Lỗi không tìm thấy View của `ViewComponent`**:
   - *Nguyên nhân*: Đặt sai đường dẫn. Bắt buộc phải là `Views/Shared/Components/<Tên_ViewComponent_bỏ_chữ_ViewComponent>/<Tên_View>.cshtml`.
7. **Lỗi đường dẫn `url: "LearnerFilter"` bị 404 khi đang ở route khác (vd: `/Learner/Index`)**:
   - *Khắc phục*: Luôn dùng `@Url.Action("LearnerFilter", "Learner")` trong `$.ajax({ url: ... })` để ASP.NET Core tự sinh đúng URL tuyệt đối.
