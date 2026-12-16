namespace AssetTrack.Api.Models;
public class Employee {
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}
public class Asset {
    public int Id { get; set; }
    public string AssetTag { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "Laptop";
    public string Status { get; set; } = "Available";
}
public class AssetAssignment {
    public int Id { get; set; }
    public int AssetId { get; set; }
    public Asset Asset { get; set; } = null!;
    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
    public DateTime AssignedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
}
public record AssignmentRequest(int AssetId, int EmployeeId);
