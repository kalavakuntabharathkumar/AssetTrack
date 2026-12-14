using AssetTrack.Api.Data;
using AssetTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connection = builder.Configuration.GetConnectionString("Assets")
    ?? "server=localhost;database=assettrack;user=root;password=change-me";
builder.Services.AddDbContext<AssetDbContext>(options =>
    options.UseMySql(connection, ServerVersion.AutoDetect(connection)));
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins("http://localhost:4200").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();
app.UseCors();

app.MapGet("/api/employees", async (AssetDbContext db) =>
    await db.Employees.AsNoTracking().OrderBy(e => e.Name).ToListAsync());
app.MapPost("/api/employees", async (Employee input, AssetDbContext db) => {
    if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Email))
        return Results.BadRequest(new { error = "Name and email are required." });
    db.Employees.Add(new Employee { Name = input.Name.Trim(), Email = input.Email.Trim() });
    await db.SaveChangesAsync();
    return Results.Created($"/api/employees/{input.Id}", input);
});
app.MapGet("/api/employees/{id:int}", async (int id, AssetDbContext db) =>
    await db.Employees.FindAsync(id) is Employee employee ? Results.Ok(employee) : Results.NotFound());
app.MapPut("/api/employees/{id:int}", async (int id, Employee input, AssetDbContext db) => {
    var employee = await db.Employees.FindAsync(id);
    if (employee is null) return Results.NotFound();
    employee.Name = input.Name.Trim(); employee.Email = input.Email.Trim();
    await db.SaveChangesAsync(); return Results.Ok(employee);
});
app.MapDelete("/api/employees/{id:int}", async (int id, AssetDbContext db) => {
    var employee = await db.Employees.FindAsync(id);
    if (employee is null) return Results.NotFound();
    db.Employees.Remove(employee); await db.SaveChangesAsync(); return Results.NoContent();
});
app.MapGet("/api/assets", async (int page, int pageSize, AssetDbContext db) => {
    page = Math.Max(1, page); pageSize = Math.Clamp(pageSize == 0 ? 20 : pageSize, 1, 100);
    var query = db.Assets.AsNoTracking().OrderBy(x => x.AssetTag);
    var total = await query.CountAsync();
    var rows = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
    return Results.Ok(new { page, pageSize, total, items = rows });
});
app.MapPost("/api/assets", async (Asset input, AssetDbContext db) => {
    if (string.IsNullOrWhiteSpace(input.AssetTag) || string.IsNullOrWhiteSpace(input.Name))
        return Results.BadRequest(new { error = "Asset tag and name are required." });
    db.Assets.Add(new Asset { AssetTag = input.AssetTag.Trim(), Name = input.Name.Trim(), Category = input.Category, Status = "Available" });
    await db.SaveChangesAsync(); return Results.Created($"/api/assets/{input.Id}", input);
});
app.MapGet("/api/assets/{id:int}", async (int id, AssetDbContext db) =>
    await db.Assets.FindAsync(id) is Asset asset ? Results.Ok(asset) : Results.NotFound());
app.MapPut("/api/assets/{id:int}", async (int id, Asset input, AssetDbContext db) => {
    var asset = await db.Assets.FindAsync(id);
    if (asset is null) return Results.NotFound();
    asset.Name = input.Name.Trim(); asset.Category = input.Category;
    await db.SaveChangesAsync(); return Results.Ok(asset);
});
app.MapDelete("/api/assets/{id:int}", async (int id, AssetDbContext db) => {
    var asset = await db.Assets.FindAsync(id);
    if (asset is null) return Results.NotFound();
    db.Assets.Remove(asset); await db.SaveChangesAsync(); return Results.NoContent();
});
app.MapPost("/api/assignments", async (AssignmentRequest input, AssetDbContext db) => {
    var asset = await db.Assets.FindAsync(input.AssetId);
    var employee = await db.Employees.FindAsync(input.EmployeeId);
    if (asset is null || employee is null) return Results.NotFound(new { error = "Employee or asset not found." });
    if (asset.Status == "Assigned") return Results.Conflict(new { error = "Asset is already assigned." });
    asset.Status = "Assigned";
    var assignment = new AssetAssignment { AssetId = asset.Id, EmployeeId = employee.Id, AssignedAt = DateTime.UtcNow };
    db.Assignments.Add(assignment); await db.SaveChangesAsync();
    return Results.Created($"/api/assignments/{assignment.Id}", assignment);
});
app.MapPost("/api/assignments/{id:int}/return", async (int id, AssetDbContext db) => {
    var assignment = await db.Assignments.Include(x => x.Asset).FirstOrDefaultAsync(x => x.Id == id);
    if (assignment is null) return Results.NotFound();
    if (assignment.ReturnedAt is not null) return Results.Conflict(new { error = "Asset was already returned." });
    assignment.ReturnedAt = DateTime.UtcNow; assignment.Asset.Status = "Available";
    await db.SaveChangesAsync(); return Results.Ok(assignment);
});
app.MapGet("/api/assignments", async (int page, int pageSize, AssetDbContext db) => {
    page = Math.Max(1, page); pageSize = Math.Clamp(pageSize == 0 ? 20 : pageSize, 1, 100);
    var query = db.Assignments.AsNoTracking().Include(x => x.Asset).Include(x => x.Employee).OrderByDescending(x => x.AssignedAt);
    var total = await query.CountAsync();
    return Results.Ok(new { page, pageSize, total, items = await query.Skip((page-1)*pageSize).Take(pageSize).ToListAsync() });
});
app.Run();
