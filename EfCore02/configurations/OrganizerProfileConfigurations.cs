using EfCore02.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace EfCore02.configurations
{
    internal class OrganizerProfileConfigurations : IEntityTypeConfiguration<OrganizerProfile>
    {
        public void Configure(EntityTypeBuilder<OrganizerProfile> builder)
        {
            builder.ToTable("OrganizerProfiles");
            builder.HasKey(op => op.Id);
            builder.Property(op => op.Biography).HasMaxLength(1000).IsRequired();
            builder.Property(op => op.WebsiteUrl).HasMaxLength(200).IsRequired();
            builder.Property(op => op.Logo).HasMaxLength(200).IsRequired(false);

            builder.HasOne(op => op.Organizer)
                   .WithOne(o => o.Profile)
                   .HasForeignKey<OrganizerProfile>(op => op.OrganizerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
