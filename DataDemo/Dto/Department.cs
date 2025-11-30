namespace csharp_all.Data.Dto;

public class Department
{
    internal class Manager
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public DateTime WorksFrom { get; set; }
    }
}
