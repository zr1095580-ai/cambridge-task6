using Cambridge.Api.Enums; namespace Cambridge.Api.Entities; public class CertificateRequest {
public int Id { get; set; }
public DateTime RequestedAt { get; set; }
public int TrainingCenterId { get; set; }
public int CourseId { get; set; }
}