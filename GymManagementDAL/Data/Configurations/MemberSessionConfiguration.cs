using GymManagementDAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymManagementDAL.Data.Configurations;

internal class MemberSessionConfiguration : IEntityTypeConfiguration<MemberSession>
{
    public void Configure(EntityTypeBuilder<MemberSession> builder)
    {
        builder.Property(X => X.CreatedAt)
            .HasColumnName("BookingDate")
            .HasDefaultValueSql("GETDATE()");

        builder.HasKey(X => new { X.MemberId, X.SessionId });
        builder.Ignore(X => X.Id);
    }
}
