using Cambridge.Api.Enums; namespace Cambridge.Api.Entities; public class Trainer {
public int Id { get; set; }
public string Name { get; set; } = string.Empty;
public string Specialization { get; set; } = string.Empty;
public int TrainingCenterId { get; set; }
public AccreditationStatus AccreditationStatus { get; set; }
public DateOnly AccreditationDate { get; set; }
}