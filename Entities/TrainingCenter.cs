using Cambridge.Api.Enums; namespace Cambridge.Api.Entities; public class TrainingCenter {
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Location { get; set; } = string.Empty;
public string Description { get; set; } = string.Empty;
public AccreditationStatus AccreditationStatus { get; set; }
public DateOnly AccreditationDate { get; set; }
}