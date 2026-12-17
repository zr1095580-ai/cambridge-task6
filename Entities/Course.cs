using Cambridge.Api.Enums; namespace Cambridge.Api.Entities; public class Course {
public int Id { get; set; }
public string Title { get; set; } = string.Empty;
public string Description { get; set; } = string.Empty;
public int TrainingHours { get; set; }
public DateOnly StartDate { get; set; }
public DateOnly EndDate { get; set; }
public int TrainingCenterId { get; set; }
public int TrainerId { get; set; }
}