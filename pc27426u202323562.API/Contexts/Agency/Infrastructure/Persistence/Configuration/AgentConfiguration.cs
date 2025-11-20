using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using pc27426u202323562.API.Contexts.Agency.Domain.Model.Entities;

namespace pc27426u202323562.API.Contexts.Agency.Infrastructure.Persistence.Configuration;

public class AgentConfiguration : IEntityTypeConfiguration<Agent>
{
    public void Configure(EntityTypeBuilder<Agent> builder)
    {
        builder.ToTable("agents");

        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(a => a.CreatedDate).HasColumnName("created_at").IsRequired();
        builder.Property(a => a.UpdatedDate).HasColumnName("updated_at").IsRequired(false);
        builder.Property(a => a.IsDeleted).HasColumnName("is_deleted").HasDefaultValue(0);

        builder.OwnsOne(a => a.AgentId, agentId =>
        {
            agentId.Property(v => v.Value)
                .HasColumnName("agent_id")
                .IsRequired();
        });

        builder.Property(a => a.RepresentativeFirstName).HasColumnName("first_name").IsRequired().HasMaxLength(100);
        builder.Property(a => a.RepresentativeLastName).HasColumnName("last_name").IsRequired().HasMaxLength(100);
        builder.Property(a => a.CompanyName).HasColumnName("company_name").IsRequired().HasMaxLength(100);
        builder.Property(a => a.City).HasColumnName("city").IsRequired().HasMaxLength(100);
        builder.Property(a => a.ProvinceOrState).HasColumnName("province_or_state").IsRequired(false).HasMaxLength(100);
        builder.Property(a => a.CountryOrRegion).HasColumnName("country_or_region").IsRequired().HasMaxLength(100);

        builder.OwnsOne(a => a.ContactPhone,
            phone => { phone.Property(v => v.Value).HasColumnName("contact_phone").IsRequired().HasMaxLength(20); });

        builder.OwnsOne(a => a.ContactEmail,
            email => { email.Property(v => v.Value).HasColumnName("contact_email").IsRequired().HasMaxLength(255); });

        // Uniqueness check (first name + last name + company + region)
        builder.HasIndex(a => new
                { a.RepresentativeFirstName, a.RepresentativeLastName, a.CompanyName, a.CountryOrRegion })
            .IsUnique()
            .HasDatabaseName("ix_agent_contact_uniqueness");

        builder.HasIndex(a => new { a.ContactPhone.Value, a.CompanyName });
        builder.HasIndex(a => new { a.CompanyName, a.CountryOrRegion });
    }
}