using Microsoft.EntityFrameworkCore; using Cambridge.Api.Entities; namespace Cambridge.Api.Data; public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):DbContext(options) {
public DbSet<TrainingCenter> TrainingCenters => Set<TrainingCenter>();
public DbSet<Trainer> Trainers => Set<Trainer>();
public DbSet<Student> Students => Set<Student>();
public DbSet<Course> Courses => Set<Course>();
public DbSet<CertificateRequest> CertificateRequests => Set<CertificateRequest>();
public DbSet<Certificate> Certificates => Set<Certificate>();
public DbSet<CertificateStatusHistory> CertificateStatusHistories => Set<CertificateStatusHistory>();
public DbSet<PointsConfiguration> PointsConfigurations => Set<PointsConfiguration>();
protected override void OnModelCreating(ModelBuilder b) { Configure(b); }
public static void Configure(ModelBuilder b) {
b.Entity<TrainingCenter>(e => { e.ToTable("TrainingCenters", t => {t.HasCheckConstraint("CK_TrainingCenter_0", "\"AccreditationStatus\" IN ('Active', 'Inactive')");}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.Property(x=>x.AccreditationStatus).HasConversion<string>();
});
b.Entity<Trainer>(e => { e.ToTable("Trainers", t => {t.HasCheckConstraint("CK_Trainer_0", "\"AccreditationStatus\" IN ('Active', 'Inactive')");}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.Property(x=>x.AccreditationStatus).HasConversion<string>();
e.HasOne<TrainingCenter>().WithMany().HasForeignKey(x=>x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
});
b.Entity<Student>(e => { e.ToTable("Students", t => {}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.HasOne<TrainingCenter>().WithMany().HasForeignKey(x=>x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
});
b.Entity<Course>(e => { e.ToTable("Courses", t => {t.HasCheckConstraint("CK_Course_0", "\"TrainingHours\" > 0");t.HasCheckConstraint("CK_Course_1", "\"EndDate\" >= \"StartDate\"");}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.HasOne<TrainingCenter>().WithMany().HasForeignKey(x=>x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
e.HasOne<Trainer>().WithMany().HasForeignKey(x=>x.TrainerId).OnDelete(DeleteBehavior.Restrict);
});
b.Entity<CertificateRequest>(e => { e.ToTable("CertificateRequests", t => {}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.HasOne<TrainingCenter>().WithMany().HasForeignKey(x=>x.TrainingCenterId).OnDelete(DeleteBehavior.Restrict);
e.HasOne<Course>().WithMany().HasForeignKey(x=>x.CourseId).OnDelete(DeleteBehavior.Restrict);
});
b.Entity<Certificate>(e => { e.ToTable("Certificates", t => {t.HasCheckConstraint("CK_Certificate_0", "\"Status\" IN ('Submitted', 'Received', 'Preparing', 'ReadyForCollection', 'Collected', 'Completed')");}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.Property(x=>x.Status).HasConversion<string>();
e.HasOne<CertificateRequest>().WithMany().HasForeignKey(x=>x.CertificateRequestId).OnDelete(DeleteBehavior.Restrict);
e.HasOne<Student>().WithMany().HasForeignKey(x=>x.StudentId).OnDelete(DeleteBehavior.Restrict);
e.HasIndex(x=>new {x.CertificateRequestId,x.StudentId}).IsUnique();
});
b.Entity<CertificateStatusHistory>(e => { e.ToTable("CertificateStatusHistories", t => {t.HasCheckConstraint("CK_CertificateStatusHistory_0", "\"ActorType\" IN ('Admin', 'TrainingCenter')");t.HasCheckConstraint("CK_CertificateStatusHistory_1", "\"PreviousStatus\" IN ('Submitted', 'Received', 'Preparing', 'ReadyForCollection', 'Collected', 'Completed')");t.HasCheckConstraint("CK_CertificateStatusHistory_2", "\"NewStatus\" IN ('Submitted', 'Received', 'Preparing', 'ReadyForCollection', 'Collected', 'Completed')");}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.Property(x=>x.ActorType).HasConversion<string>();
e.Property(x=>x.PreviousStatus).HasConversion<string>();
e.Property(x=>x.NewStatus).HasConversion<string>();
e.HasOne<Certificate>().WithMany().HasForeignKey(x=>x.CertificateId).OnDelete(DeleteBehavior.Restrict);
});
b.Entity<PointsConfiguration>(e => { e.ToTable("PointsConfigurations", t => {t.HasCheckConstraint("CK_PointsConfiguration_0", "\"Id\" = 1");t.HasCheckConstraint("CK_PointsConfiguration_1", "\"CertificateWeight\" >= 0 AND \"HourWeight\" >= 0");}); e.HasKey(x=>x.Id); e.Property(x=>x.Id).ValueGeneratedOnAdd();
e.Property(x=>x.Id).ValueGeneratedNever();
e.Property(x=>x.CertificateWeight).HasPrecision(18,4);
e.Property(x=>x.HourWeight).HasPrecision(18,4);
});
}}