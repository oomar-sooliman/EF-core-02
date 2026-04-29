using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class RegistrationConfig : IEntityTypeConfiguration<Registration>
{
    public void Configure(EntityTypeBuilder<Registration> builder)
    {
        builder.HasKey(r => new { r.AttendeeId, r.EventId });

        builder.Property(r => r.RegistrationDate)
               .HasDefaultValueSql("GETDATE()");
    }

}
