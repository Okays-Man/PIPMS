using Domain.Common;
using Domain.Entities;
using Domain.Entities.Lookups;
using Domain.ValueObjects;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;

namespace Infrastructure.Data
{
    public partial class AppDbContext
    {
        private void ConfigureFluentApi(ModelBuilder builder)
        {
            builder.Entity<AppUser>().ToTable("Users");
            builder.Entity<AppRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<Guid>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<Guid>>().ToTable("UserTokens");

            foreach (var entityType in builder.Model.GetEntityTypes())
            {
                if (typeof(Entity).IsAssignableFrom(entityType.ClrType))
                {
                    builder.Entity(entityType.ClrType).Property(nameof(Entity.CreatedBy)).IsRequired();
                    builder.Entity(entityType.ClrType).Property(nameof(Entity.CreatedAt)).IsRequired();
                    builder.Entity(entityType.ClrType).Property(nameof(Entity.UpdatedBy)).IsRequired(false);
                    builder.Entity(entityType.ClrType).Property(nameof(Entity.UpdatedAt)).IsRequired(false);
                    builder.Entity(entityType.ClrType).Property(nameof(Entity.RowVersion)).IsRowVersion();
                }
            }

            builder.Entity<OutboxMessage>(entity =>
            {
                entity.ToTable("OutboxMessages");
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.ProcessedOn, e.LockedOn, e.OccurredOn });
            });

            builder.Entity<Province>().ToTable("Provinces");

            builder.Entity<District>(entity =>
            {
                entity.ToTable("Districts");
                entity.HasOne(d => d.Province)
                      .WithMany()
                      .HasForeignKey(d => d.ProvinceId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(d => d.ProvinceId);
            });

            builder.Entity<Municipality>(entity =>
            {
                entity.ToTable("Municipalities");
                entity.HasOne(m => m.District)
                      .WithMany()
                      .HasForeignKey(m => m.DistrictId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasIndex(m => m.DistrictId);
            });

            builder.Entity<PropertyType>().ToTable("PropertyTypes");
            builder.Entity<ConstructionType>().ToTable("ConstructionTypes");
            builder.Entity<RiskType>().ToTable("RiskTypes");

            builder.Entity<Policy>(entity =>
            {
                entity.ToTable("Policies");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.PolicyNumber)
                      .IsRequired()
                      .HasMaxLength(50);
                entity.HasIndex(e => e.PolicyNumber).IsUnique();

                entity.OwnsOne(e => e.Risk, r =>
                {
                    r.Property(p => p.RiskTypeId).IsRequired().HasColumnName("RiskTypeId");
                    r.Property(p => p.RiskTypeName).IsRequired().HasMaxLength(50).HasColumnName("RiskTypeName");
                    r.HasIndex(p => p.RiskTypeId);
                });

                entity.OwnsOne(e => e.InsuredPerson, ip =>
                {
                    ip.Property(p => p.Name).IsRequired().HasMaxLength(150).HasColumnName("InsuredName");

                    ip.Property(p => p.ContactNumber)
                      .HasConversion(v => v.Value, v => new PhoneNumber(v))
                      .IsRequired()
                      .HasMaxLength(20)
                      .HasColumnName("ContactNumber");

                    ip.Property(p => p.Email)
                      .HasConversion(v => v.Value, v => new EmailAddress(v))
                      .IsRequired()
                      .HasMaxLength(150)
                      .HasColumnName("EmailAddress");

                    ip.Property(p => p.CitizenshipNumber).IsRequired().HasMaxLength(50).HasColumnName("CitizenshipNumber");
                    ip.HasIndex(p => p.Name);
                });

                entity.OwnsOne(e => e.PropertyDetails, pd =>
                {
                    pd.Property(p => p.PropertyTypeId).IsRequired().HasColumnName("PropertyTypeId");
                    pd.Property(p => p.PropertyTypeName).IsRequired().HasMaxLength(100).HasColumnName("PropertyTypeName");
                    pd.Property(p => p.ConstructionTypeId).IsRequired().HasColumnName("ConstructionTypeId");
                    pd.Property(p => p.ConstructionTypeName).IsRequired().HasMaxLength(100).HasColumnName("ConstructionTypeName");
                    pd.Property(p => p.YearBuilt).IsRequired().HasColumnName("YearBuilt");
                    pd.Property(p => p.NumberOfFloors).IsRequired().HasColumnName("NumberOfFloors");
                });

                entity.OwnsOne(e => e.Address, a =>
                {
                    a.Property(p => p.ProvinceId).IsRequired().HasColumnName("ProvinceId");
                    a.Property(p => p.ProvinceName).IsRequired().HasMaxLength(100).HasColumnName("ProvinceName");
                    a.Property(p => p.DistrictId).IsRequired().HasColumnName("DistrictId");
                    a.Property(p => p.DistrictName).IsRequired().HasMaxLength(100).HasColumnName("DistrictName");
                    a.Property(p => p.MunicipalityId).IsRequired().HasColumnName("MunicipalityId");
                    a.Property(p => p.MunicipalityName).IsRequired().HasMaxLength(100).HasColumnName("MunicipalityName");

                    a.HasIndex(p => new { p.ProvinceId, p.DistrictId });
                });

                entity.OwnsOne(e => e.Location, l =>
                {
                    l.Property(p => p.Latitude).IsRequired().HasColumnName("Latitude");
                    l.Property(p => p.Longitude).IsRequired().HasColumnName("Longitude");
                });

                entity.OwnsOne(e => e.SumInsured, si =>
                {
                    si.Property(p => p.Amount).IsRequired().HasPrecision(18, 2).HasColumnName("SumInsuredAmount");
                    si.Property(p => p.Currency).IsRequired().HasMaxLength(5).HasColumnName("SumInsuredCurrency");
                });

                entity.OwnsOne(e => e.PremiumAmount, pa =>
                {
                    pa.Property(p => p.Amount).IsRequired().HasPrecision(18, 2).HasColumnName("PremiumAmount");
                    pa.Property(p => p.Currency).IsRequired().HasMaxLength(5).HasColumnName("PremiumCurrency");
                });

                entity.OwnsOne(e => e.Period, pp =>
                {
                    pp.Property(p => p.StartDate).IsRequired().HasColumnName("StartDate");
                    pp.Property(p => p.EndDate).IsRequired().HasColumnName("EndDate");

                    pp.HasIndex(p => p.StartDate);
                });

                entity.Ignore(e => e.DomainEvents);
            });
        }
    }
}