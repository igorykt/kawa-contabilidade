using Kawa.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kawa.Infrastructure.Data.Configurations;

public sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id");

        builder.Property(c => c.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(c => c.EmailValue).HasColumnName("email").HasMaxLength(254).IsRequired();
        builder.Property(c => c.PhoneValue).HasColumnName("phone").HasMaxLength(11).IsRequired();
        builder.Property(c => c.Cpf).HasColumnName("cpf").HasMaxLength(11).IsRequired();
        builder.Property(c => c.ClientType).HasColumnName("client_type").IsRequired();
        builder.Property(c => c.Status).HasColumnName("status").IsRequired();
        builder.Property(c => c.SelectedPlan).HasColumnName("selected_plan").HasMaxLength(50).IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");

        builder.Property(c => c.DesiredBusinessName).HasColumnName("desired_business_name").HasMaxLength(200);
        builder.Property(c => c.DesiredBusinessType).HasColumnName("desired_business_type");
        builder.Property(c => c.MainActivity).HasColumnName("main_activity").HasMaxLength(500);
        builder.Property(c => c.City).HasColumnName("city").HasMaxLength(100);
        builder.Property(c => c.State).HasColumnName("state").HasMaxLength(2);

        builder.Property(c => c.CnpjValue).HasColumnName("cnpj").HasMaxLength(14);
        builder.Property(c => c.CompanyName).HasColumnName("company_name").HasMaxLength(200);
        builder.Property(c => c.CurrentTaxRegime).HasColumnName("current_tax_regime");
        builder.Property(c => c.CurrentAccountant).HasColumnName("current_accountant").HasMaxLength(200);
        builder.Property(c => c.EmployeeCount).HasColumnName("employee_count");

        builder.HasIndex(c => c.EmailValue).IsUnique().HasDatabaseName("ix_clients_email");
        builder.HasIndex(c => c.CnpjValue).HasDatabaseName("ix_clients_cnpj");

        builder.Ignore(c => c.DomainEvents);
    }
}
