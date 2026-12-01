using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyRest.Domain.Entities;
using MyRest.Domain.ValueObjects.Validators;

namespace MyRest.Infrastructure.EntityFramework.Configurations;

public class ManagerConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers");

        builder.HasKey(manager => manager.Id);

        builder.OwnsOne(manager => manager.FirstName, nameBuilder =>
        {
            nameBuilder.Property(name => name.Value)
                .HasColumnName("FirstName")
                .HasMaxLength(PersonNameValidator.MAX_LENGTH)
                .IsRequired();
        });

        builder.OwnsOne(manager => manager.LastName, nameBuilder =>
        {
            nameBuilder.Property(name => name.Value)
                .HasColumnName("LastName")
                .HasMaxLength(PersonNameValidator.MAX_LENGTH)
                .IsRequired();
        });

        builder.OwnsOne(manager => manager.Phone, phoneBuilder =>
        {
            phoneBuilder.Property(phone => phone.Value)
                .HasColumnName("Phone")
                .HasMaxLength(PhoneNumberValidator.MAX_LENGTH)
                .IsRequired();
        });

        builder.HasMany(manager => manager.Employees)
            .WithOne(employee => employee.Manager)
            .HasForeignKey(employee => employee.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}