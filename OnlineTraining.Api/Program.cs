using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using OnlineTraining.Api;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Konfigurasi Servis ---

// Tambahkan layanan CORS agar Blazor App bisa memanggil API ini
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// Tambahkan konfigurasi batas maksimal upload file (20 MB)
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 20 * 1024 * 1024; // 20 MB
});


var app = builder.Build();

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "uploads")
    ),
    RequestPath = "/uploads"
});


// --- 2. Konfigurasi Middleware ---

// Gunakan CORS
app.UseCors("AllowAll");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- 3. Database In-Memory Sederhana ---
// Kita gunakan ConcurrentBag agar aman untuk akses multi-thread sederhana
var _trainers = new ConcurrentBag<Trainer>(new List<Trainer>
{
    new Trainer { Id = 1, Name = "Marvictus Steve", Expertise = "Web Developer", Bio = "Pengajar senior Web" },
    new Trainer { Id = 2, Name = "Madelyn Chloe", Expertise = "Data Science & AI", Bio = "Data scientist @ TopCorp" }
});
var _trainerIdCounter = _trainers.Count;

var _courses = new ConcurrentBag<Course>(new List<Course>
{
    new Course { Id = 1, Title = "Pemrograman Web Native", Description = "Belajar membangun web", TrainerId = 1, Category = "Programming" },
    new Course { Id = 2, Title = "Pengenalan Machine Learning", Description = "Memahami konsep dasar AI.", TrainerId = 2, Category = "Data Science" },
    new Course { Id = 3, Title = "Pemrograman Web Framework", Description = "Tips & trik optimasi.", TrainerId = 1, Category = "Programming" }
});
var _courseIdCounter = _courses.Count;




// --- Helper untuk mengisi TrainerName pada Course ---
List<Course> GetCoursesWithTrainerNames()
{
    var trainers = _trainers.ToDictionary(t => t.Id, t => t.Name);
    return _courses.Select(c =>
    {
        c.TrainerName = trainers.TryGetValue(c.TrainerId, out var name) ? name : "N/A";
        return c;
    }).ToList();
}

// --- 4. Endpoints untuk Trainers ---
var trainerApi = app.MapGroup("/api/trainers");

// GET all
trainerApi.MapGet("/", () => Results.Ok(_trainers.OrderBy(t => t.Name)));

// GET by ID
trainerApi.MapGet("/{id:int}", (int id) =>
{
    var trainer = _trainers.FirstOrDefault(t => t.Id == id);
    return trainer == null ? Results.NotFound() : Results.Ok(trainer);
});

// GET Search
trainerApi.MapGet("/search", (string q) =>
{
    if (string.IsNullOrWhiteSpace(q))
    {
        return Results.Ok(_trainers.OrderBy(t => t.Name));
    }
    var query = q.ToLower();
    var results = _trainers
        .Where(t => t.Name.ToLower().Contains(query) ||
                    t.Expertise.ToLower().Contains(query) ||
                    t.Bio.ToLower().Contains(query))
        .OrderBy(t => t.Name);
    return Results.Ok(results);
});

// POST (Create)
trainerApi.MapPost("/", (Trainer trainer) =>
{
    trainer.Id = Interlocked.Increment(ref _trainerIdCounter);
    _trainers.Add(trainer);
    return Results.Created($"/api/trainers/{trainer.Id}", trainer);
});

// PUT (Update)
trainerApi.MapPut("/{id:int}", (int id, Trainer updatedTrainer) =>
{
    var existing = _trainers.FirstOrDefault(t => t.Id == id);
    if (existing == null) return Results.NotFound();

    existing.Name = updatedTrainer.Name;
    existing.Expertise = updatedTrainer.Expertise;
    existing.Bio = updatedTrainer.Bio;

    return Results.Ok(existing);
});

// DELETE
trainerApi.MapDelete("/{id:int}", (int id) =>
{
    var existing = _trainers.FirstOrDefault(t => t.Id == id);
    if (existing == null) return Results.NotFound();

    // Hapus trainer. Dalam aplikasi nyata, Anda harus validasi
    // apakah trainer ini masih mengajar kelas.
    _trainers = new ConcurrentBag<Trainer>(_trainers.Where(t => t.Id != id));

    return Results.NoContent();
});


// --- 5. Endpoints untuk Courses ---
var courseApi = app.MapGroup("/api/courses");

// GET all (dengan nama trainer)
courseApi.MapGet("/", () => Results.Ok(GetCoursesWithTrainerNames().OrderBy(c => c.Title)));

// GET by ID
courseApi.MapGet("/{id:int}", (int id) =>
{
    var course = _courses.FirstOrDefault(c => c.Id == id);
    return course == null ? Results.NotFound() : Results.Ok(course);
});

// GET Search
courseApi.MapGet("/search", (string q) =>
{
    var allCourses = GetCoursesWithTrainerNames();
    if (string.IsNullOrWhiteSpace(q))
    {
        return Results.Ok(allCourses.OrderBy(c => c.Title));
    }

    var query = q.ToLower();
    var results = allCourses
        .Where(c => c.Title.ToLower().Contains(query) ||
                    c.Description.ToLower().Contains(query) ||
                    c.Category.ToLower().Contains(query) ||
                    c.TrainerName.ToLower().Contains(query))
        .OrderBy(c => c.Title);
    return Results.Ok(results);
});

// POST (Create)
courseApi.MapPost("/", (Course course) =>
{
    // Pastikan trainerId valid
    if (!_trainers.Any(t => t.Id == course.TrainerId))
    {
        return Results.BadRequest("TrainerId tidak valid.");
    }
    course.Id = Interlocked.Increment(ref _courseIdCounter);
    _courses.Add(course);
    return Results.Created($"/api/courses/{course.Id}", course);
});

// PUT (Update)
courseApi.MapPut("/{id:int}", (int id, Course updatedCourse) =>
{
    var existing = _courses.FirstOrDefault(c => c.Id == id);
    if (existing == null) return Results.NotFound();

    // Pastikan trainerId valid
    if (!_trainers.Any(t => t.Id == updatedCourse.TrainerId))
    {
        return Results.BadRequest("TrainerId tidak valid.");
    }

    existing.Title = updatedCourse.Title;
    existing.Description = updatedCourse.Description;
    existing.Category = updatedCourse.Category;
    existing.TrainerId = updatedCourse.TrainerId;

    return Results.Ok(existing);
});

// DELETE
courseApi.MapDelete("/{id:int}", (int id) =>
{
    var existing = _courses.FirstOrDefault(c => c.Id == id);
    if (existing == null) return Results.NotFound();

    _courses = new ConcurrentBag<Course>(_courses.Where(c => c.Id != id));

    return Results.NoContent();
});

// --- 6. Endpoint Upload File ---
var uploadApi = app.MapGroup("/api/upload");

uploadApi.MapPost("/file", async (IFormFile file) =>
{
    if (file == null || file.Length == 0)
        return Results.BadRequest("Tidak ada file yang diunggah.");

    var validExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf", ".webp" };
    var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

    if (!validExtensions.Contains(extension))
        return Results.BadRequest($"Ekstensi tidak valid.");

    const long maxFileSize = 20 * 1024 * 1024;
    if (file.Length > maxFileSize)
        return Results.BadRequest("Ukuran file terlalu besar.");

    var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads");
    if (!Directory.Exists(uploadPath))
        Directory.CreateDirectory(uploadPath);

    var fileName = $"{Guid.NewGuid()}{extension}";
    var filePath = Path.Combine(uploadPath, fileName);

    using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
    await file.CopyToAsync(stream);

    return Results.Ok(new
    {
        fileName,
        path = $"/uploads/{fileName}"
    });
})
.DisableAntiforgery();   // <-- TAMBAHKAN INI



app.Run();