using GymManagementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDAL.Data.Configurations;

internal class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
{
    public void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(X => X.Name)
            .HasColumnType("VarChar")
            .HasMaxLength(50);

        builder.Property(X => X.Email)
            .HasColumnType("VarChar")
            .HasMaxLength(100);

        builder.Property(X => X.Phone)
          .HasColumnType("VarChar")
          .HasMaxLength(11);

        builder.ToTable(Tb =>
        {
            Tb.HasCheckConstraint("GymUserVaildEmailCheck", "Email Like '_%@_%._%' ");
            Tb.HasCheckConstraint("GymUserVaildPhoneCheck", "Phone Like '01%' and Phone Not Like '%[^0-9]%' ");
        });

        builder.HasIndex(X => X.Email).IsUnique();
        builder.HasIndex(X => X.Phone).IsUnique();

        builder.OwnsOne(X => X.Address, AddressBuilder =>
        {
            AddressBuilder.Property(X => X.Street)
            .HasColumnName("Street")
            .HasColumnType("VarChar")
            .HasMaxLength(30);

            AddressBuilder.Property(X => X.City)
            .HasColumnName("City")
            .HasColumnType("VarChar")
            .HasMaxLength(30);

            AddressBuilder.Property(X => X.BuildingNumber)
             .HasColumnName("BuildingNumber");
        });


    }
}
