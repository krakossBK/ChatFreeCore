using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatFreeCore.DAL.Configurations;

public class UserEntityConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(e => e.ContactName).HasMaxLength(255);
        builder.Property(e => e.Created);       
        builder.Property(e => e.Email).HasMaxLength(200);       
        builder.Property(e => e.LastOnline);
        builder.Property(e => e.LastOnlineDate);
        builder.Property(e => e.Password).HasMaxLength(200);
        builder.Property(e => e.SubscribeUntilDate).HasColumnType("datetime");
        builder.Property(e => e.UserLogoDate).HasColumnType("datetime");
        builder.Property(e => e.UserLogoUrl).HasMaxLength(50);
        builder.Property(e => e.VerificationCode).HasMaxLength(200);
        builder.Property(e => e.ModerateResult).HasColumnName("ModerateResultId").HasConversion<int>();
    }
}