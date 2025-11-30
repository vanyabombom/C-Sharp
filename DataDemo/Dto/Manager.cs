namespace csharp_all.Data.Dto;

internal class Manager
{
    public Guid Id { get; set; }
    public Guid DepartmentId { get; set; }
    public string Name { get; set; } = null!;
    public DateTime WorksFrom { get; set; }
}