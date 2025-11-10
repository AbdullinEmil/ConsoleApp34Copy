using Hospital.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class AppointmetnConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasKey(d => d.DoctorId);

        builder.HasKey(p => p.PatientId);

        builder.Property(a => a.Date)
            .IsRequired()
            .HasColumnType("DATE");

        builder.Property(a => a.Diagnosis)
            .IsRequired()
            .HasMaxLength(200);
    }
}

