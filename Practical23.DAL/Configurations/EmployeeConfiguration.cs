namespace Practical23.DAL.Configurations;

public class EmployeeConfiguration
    : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> entity)
    {
        entity.ToTable("Employees");

        entity.HasKey(e => e.Id);

        entity.Property(e => e.Id)
              .ValueGeneratedOnAdd();

        entity.Property(e => e.Name)
              .IsRequired()
              .HasMaxLength(100);

        entity.Property(e => e.Salary)
              .HasColumnType("decimal(18,2)");

        entity.Property(e => e.EmailId)
              .IsRequired()
              .HasMaxLength(150);

        entity.Property(e => e.JoiningDate)
              .IsRequired();

        entity.Property(e => e.Status)
              .HasDefaultValue(true);
    }
}