using Cambridge.Api.Enums; namespace Cambridge.Api.Entities; public class Certificate {
public int Id { get; set; }
public CertificateStatus Status { get; set; }
public DateTime CreatedAt { get; set; }
public int CertificateRequestId { get; set; }
public int StudentId { get; set; }
}