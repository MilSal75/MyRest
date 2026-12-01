using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyRest.Domain.Entities;
using MyRest.Domain.ValueObjects.Validators;

namespace MyRest.Infrastructure.EntityFramework.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(employee => employee.Id);

        builder.Property(employee => employee.Status)
            .IsRequired();

        builder.OwnsOne(employee => employee.FirstName, nameBuilder =>
        {
            nameBuilder.Property(name => name.Value)
                .HasColumnName("FirstName")
                .HasMaxLength(PersonNameValidator.MAX_LENGTH)
                .IsRequired();
        });

        builder.OwnsOne(employee => employee.LastName, nameBuilder =>
        {
            nameBuilder.Property(name => name.Value)
                .HasColumnName("LastName")
                .HasMaxLength(PersonNameValidator.MAX_LENGTH)
                .IsRequired();
        });

        builder.OwnsOne(employee => employee.Phone, phoneBuilder =>
        {
            phoneBuilder.Property(phone => phone.Value)
                .HasColumnName("Phone")
                .HasMaxLength(PhoneNumberValidator.MAX_LENGTH)
                .IsRequired();
        });

        builder.HasOne(employee => employee.Manager)
            .WithMany(manager => manager.Employees)
            .HasForeignKey(employee => employee.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}