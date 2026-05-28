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
        private void SeedData(ModelBuilder builder)
        {
            var adminRoleId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            builder.Entity<AppRole>().HasData(new AppRole
            {
                Id = adminRoleId,
                Name = "Admin",
                NormalizedName = "ADMIN",
                ConcurrencyStamp = adminRoleId.ToString()
            });

            var adminUserId = Guid.Parse("22222222-2222-2222-2222-222222222222");
            var adminUser = new AppUser
            {
                Id = adminUserId,
                UserName = "admin@pipms.com",
                NormalizedUserName = "ADMIN@PIPMS.COM",
                Email = "admin@pipms.com",
                NormalizedEmail = "ADMIN@PIPMS.COM",
                EmailConfirmed = true,
                FullName = "System Administrator",
                SecurityStamp = "55555555-5555-5555-5555-555555555555",
                ConcurrencyStamp = "66666666-6666-6666-6666-666666666666",
                PasswordHash = "AQAAAAIAAYagAAAAEODdXfoJg9QaIh0KZuwdn5m+jzFPc7tq7ok2hEqqTSkV1L7p1DuI3ppSLI4uG/md0g==" //admin
            };

            builder.Entity<AppUser>().HasData(adminUser);
            builder.Entity<IdentityUserRole<Guid>>().HasData(new IdentityUserRole<Guid> { RoleId = adminRoleId, UserId = adminUserId });

            var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var provKoshi = Guid.Parse("A0000001-0000-0000-0000-000000000000");
            var provMadhesh = Guid.Parse("A0000002-0000-0000-0000-000000000000");
            var provBagmati = Guid.Parse("A0000003-0000-0000-0000-000000000000");
            var provGandaki = Guid.Parse("A0000004-0000-0000-0000-000000000000");
            var provLumbini = Guid.Parse("A0000005-0000-0000-0000-000000000000");
            var provKarnali = Guid.Parse("A0000006-0000-0000-0000-000000000000");
            var provSudurpashchim = Guid.Parse("A0000007-0000-0000-0000-000000000000");

            builder.Entity<Province>().HasData(
                new { Id = provKoshi, Name = "Koshi", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = provMadhesh, Name = "Madhesh", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = provBagmati, Name = "Bagmati", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = provGandaki, Name = "Gandaki", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = provLumbini, Name = "Lumbini", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = provKarnali, Name = "Karnali", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = provSudurpashchim, Name = "Sudurpashchim", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            var distJhapa = Guid.Parse("B0000001-0000-0000-0000-000000000000");
            var distMorang = Guid.Parse("B0000002-0000-0000-0000-000000000000");
            var distDhanusha = Guid.Parse("B0000003-0000-0000-0000-000000000000");
            var distKathmandu = Guid.Parse("B0000004-0000-0000-0000-000000000000");
            var distLalitpur = Guid.Parse("B0000005-0000-0000-0000-000000000000");
            var distKaski = Guid.Parse("B0000006-0000-0000-0000-000000000000");
            var distRupandehi = Guid.Parse("B0000007-0000-0000-0000-000000000000");
            var distSurkhet = Guid.Parse("B0000008-0000-0000-0000-000000000000");
            var distKailali = Guid.Parse("B0000009-0000-0000-0000-000000000000");

            builder.Entity<District>().HasData(
                new { Id = distJhapa, ProvinceId = provKoshi, Name = "Jhapa", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distMorang, ProvinceId = provKoshi, Name = "Morang", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distDhanusha, ProvinceId = provMadhesh, Name = "Dhanusha", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distKathmandu, ProvinceId = provBagmati, Name = "Kathmandu", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distLalitpur, ProvinceId = provBagmati, Name = "Lalitpur", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distKaski, ProvinceId = provGandaki, Name = "Kaski", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distRupandehi, ProvinceId = provLumbini, Name = "Rupandehi", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distSurkhet, ProvinceId = provKarnali, Name = "Surkhet", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = distKailali, ProvinceId = provSudurpashchim, Name = "Kailali", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            var munBirtamod = Guid.Parse("C0000001-0000-0000-0000-000000000000");
            var munDamak = Guid.Parse("C0000002-0000-0000-0000-000000000000");
            var munBhadrapur = Guid.Parse("C0000003-0000-0000-0000-000000000000");
            var munBiratnagar = Guid.Parse("C0000004-0000-0000-0000-000000000000");
            var munJanakpur = Guid.Parse("C0000005-0000-0000-0000-000000000000");
            var munKtmMetropolitan = Guid.Parse("C0000006-0000-0000-0000-000000000000");
            var munLalMetropolitan = Guid.Parse("C0000007-0000-0000-0000-000000000000");
            var munPokharaMetropolitan = Guid.Parse("C0000008-0000-0000-0000-000000000000");
            var munButwal = Guid.Parse("C0000009-0000-0000-0000-000000000000");
            var munBirendranagar = Guid.Parse("C0000010-0000-0000-0000-000000000000");
            var munDhangadhi = Guid.Parse("C0000011-0000-0000-0000-000000000000");

            builder.Entity<Municipality>().HasData(
                new { Id = munBirtamod, DistrictId = distJhapa, Name = "Birtamod Municipality", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munDamak, DistrictId = distJhapa, Name = "Damak Municipality", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munBhadrapur, DistrictId = distJhapa, Name = "Bhadrapur Municipality", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munBiratnagar, DistrictId = distMorang, Name = "Biratnagar Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munJanakpur, DistrictId = distDhanusha, Name = "Janakpur Sub-Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munKtmMetropolitan, DistrictId = distKathmandu, Name = "Kathmandu Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munLalMetropolitan, DistrictId = distLalitpur, Name = "Lalitpur Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munPokharaMetropolitan, DistrictId = distKaski, Name = "Pokhara Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munButwal, DistrictId = distRupandehi, Name = "Butwal Sub-Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munBirendranagar, DistrictId = distSurkhet, Name = "Birendranagar Municipality", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = munDhangadhi, DistrictId = distKailali, Name = "Dhangadhi Sub-Metropolitan", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            var propCommId = Guid.Parse("D0000001-0000-0000-0000-000000000000");
            var propResId = Guid.Parse("D0000002-0000-0000-0000-000000000000");
            var propIndId = Guid.Parse("D0000003-0000-0000-0000-000000000000");
            builder.Entity<PropertyType>().HasData(
                new { Id = propCommId, Name = "Commercial", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = propResId, Name = "Residential", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = propIndId, Name = "Industrial", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            var constRccId = Guid.Parse("E0000001-0000-0000-0000-000000000000");
            var constLbId = Guid.Parse("E0000002-0000-0000-0000-000000000000");
            var constSteelId = Guid.Parse("E0000003-0000-0000-0000-000000000000");
            builder.Entity<ConstructionType>().HasData(
                new { Id = constRccId, Name = "RCC", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = constLbId, Name = "Load Bearing", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = constSteelId, Name = "Steel Frame", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            var riskLowId = Guid.Parse("F0000001-0000-0000-0000-000000000000");
            var riskMedId = Guid.Parse("F0000002-0000-0000-0000-000000000000");
            var riskHighId = Guid.Parse("F0000003-0000-0000-0000-000000000000");
            builder.Entity<RiskType>().HasData(
                new { Id = riskLowId, Name = "Low", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = riskMedId, Name = "Medium", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = riskHighId, Name = "High", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            var polRabindraId = Guid.Parse("90000001-0000-0000-0000-000000000000");
            var polEjanId = Guid.Parse("90000002-0000-0000-0000-000000000000");
            var polKrishaId = Guid.Parse("90000003-0000-0000-0000-000000000000");
            var polPrakashId = Guid.Parse("90000004-0000-0000-0000-000000000000");
            var polSurajId = Guid.Parse("90000005-0000-0000-0000-000000000000");
            var polRameshId = Guid.Parse("90000006-0000-0000-0000-000000000000");
            var polBinodId = Guid.Parse("90000007-0000-0000-0000-000000000000");
            var polMayaId = Guid.Parse("90000008-0000-0000-0000-000000000000");
            var polHariId = Guid.Parse("90000009-0000-0000-0000-000000000000");
            var polGitaId = Guid.Parse("90000010-0000-0000-0000-000000000000");

            builder.Entity<Policy>().HasData(
                new { Id = polRabindraId, PolicyNumber = "POL-2026-KTM-01", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polEjanId, PolicyNumber = "POL-2026-LAL-02", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polKrishaId, PolicyNumber = "POL-2026-JHP-03", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polPrakashId, PolicyNumber = "POL-2026-KSK-04", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polSurajId, PolicyNumber = "POL-2026-SRK-05", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polRameshId, PolicyNumber = "POL-2026-DHN-06", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polBinodId, PolicyNumber = "POL-2026-RUP-07", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polMayaId, PolicyNumber = "POL-2026-KLL-08", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polHariId, PolicyNumber = "POL-2026-JHP-09", CreatedBy = adminUserId, CreatedAt = seedDate },
                new { Id = polGitaId, PolicyNumber = "POL-2026-MOR-10", CreatedBy = adminUserId, CreatedAt = seedDate }
            );

            builder.Entity<Policy>().OwnsOne(p => p.Risk).HasData(
                new { PolicyId = polRabindraId, RiskTypeId = riskMedId, RiskTypeName = "Medium" },
                new { PolicyId = polEjanId, RiskTypeId = riskLowId, RiskTypeName = "Low" },
                new { PolicyId = polKrishaId, RiskTypeId = riskMedId, RiskTypeName = "Medium" },
                new { PolicyId = polPrakashId, RiskTypeId = riskHighId, RiskTypeName = "High" },
                new { PolicyId = polSurajId, RiskTypeId = riskHighId, RiskTypeName = "High" },
                new { PolicyId = polRameshId, RiskTypeId = riskMedId, RiskTypeName = "Medium" },
                new { PolicyId = polBinodId, RiskTypeId = riskHighId, RiskTypeName = "High" },
                new { PolicyId = polMayaId, RiskTypeId = riskLowId, RiskTypeName = "Low" },
                new { PolicyId = polHariId, RiskTypeId = riskMedId, RiskTypeName = "Medium" },
                new { PolicyId = polGitaId, RiskTypeId = riskHighId, RiskTypeName = "High" }
            );

            builder.Entity<Policy>().OwnsOne(p => p.InsuredPerson).HasData(
                new { PolicyId = polRabindraId, Name = "Rabindra Kumar Lamicchane", ContactNumber = new PhoneNumber("9841234567"), Email = new EmailAddress("rabindra@test.com"), CitizenshipNumber = "27-01-79-111" },
                new { PolicyId = polEjanId, Name = "Ejan Shrestha", ContactNumber = new PhoneNumber("9851000000"), Email = new EmailAddress("ejan@test.com"), CitizenshipNumber = "28-02-80-222" },
                new { PolicyId = polKrishaId, Name = "Krisha Shrestha", ContactNumber = new PhoneNumber("9801234567"), Email = new EmailAddress("krisha@test.com"), CitizenshipNumber = "01-02-03-333" },
                new { PolicyId = polPrakashId, Name = "Prakash Dhakal", ContactNumber = new PhoneNumber("9861234567"), Email = new EmailAddress("prakash@test.com"), CitizenshipNumber = "04-05-06-444" },
                new { PolicyId = polSurajId, Name = "Suraj Khadka", ContactNumber = new PhoneNumber("9812345678"), Email = new EmailAddress("suraj@test.com"), CitizenshipNumber = "29-01-81-555" },
                new { PolicyId = polRameshId, Name = "Ramesh Mahato", ContactNumber = new PhoneNumber("9841000111"), Email = new EmailAddress("ramesh@test.com"), CitizenshipNumber = "30-03-82-666" },
                new { PolicyId = polBinodId, Name = "Binod Chaudhary", ContactNumber = new PhoneNumber("9851010101"), Email = new EmailAddress("binod@test.com"), CitizenshipNumber = "31-04-83-777" },
                new { PolicyId = polMayaId, Name = "Maya Bam", ContactNumber = new PhoneNumber("9862020202"), Email = new EmailAddress("maya@test.com"), CitizenshipNumber = "32-05-84-888" },
                new { PolicyId = polHariId, Name = "Hari Prasad", ContactNumber = new PhoneNumber("9813030303"), Email = new EmailAddress("hari@test.com"), CitizenshipNumber = "33-06-85-999" },
                new { PolicyId = polGitaId, Name = "Gita Thapa", ContactNumber = new PhoneNumber("9804040404"), Email = new EmailAddress("gita@test.com"), CitizenshipNumber = "34-07-86-000" }
            );

            builder.Entity<Policy>().OwnsOne(p => p.PropertyDetails).HasData(
                new { PolicyId = polRabindraId, PropertyTypeId = propResId, PropertyTypeName = "Residential", ConstructionTypeId = constRccId, ConstructionTypeName = "RCC", YearBuilt = 2021, NumberOfFloors = 3 },
                new { PolicyId = polEjanId, PropertyTypeId = propCommId, PropertyTypeName = "Commercial", ConstructionTypeId = constSteelId, ConstructionTypeName = "Steel Frame", YearBuilt = 2018, NumberOfFloors = 5 },
                new { PolicyId = polKrishaId, PropertyTypeId = propResId, PropertyTypeName = "Residential", ConstructionTypeId = constRccId, ConstructionTypeName = "RCC", YearBuilt = 2020, NumberOfFloors = 2 },
                new { PolicyId = polPrakashId, PropertyTypeId = propIndId, PropertyTypeName = "Industrial", ConstructionTypeId = constSteelId, ConstructionTypeName = "Steel Frame", YearBuilt = 2015, NumberOfFloors = 2 },
                new { PolicyId = polSurajId, PropertyTypeId = propResId, PropertyTypeName = "Residential", ConstructionTypeId = constLbId, ConstructionTypeName = "Load Bearing", YearBuilt = 2011, NumberOfFloors = 2 },
                new { PolicyId = polRameshId, PropertyTypeId = propCommId, PropertyTypeName = "Commercial", ConstructionTypeId = constRccId, ConstructionTypeName = "RCC", YearBuilt = 2019, NumberOfFloors = 4 },
                new { PolicyId = polBinodId, PropertyTypeId = propCommId, PropertyTypeName = "Commercial", ConstructionTypeId = constSteelId, ConstructionTypeName = "Steel Frame", YearBuilt = 2022, NumberOfFloors = 8 },
                new { PolicyId = polMayaId, PropertyTypeId = propResId, PropertyTypeName = "Residential", ConstructionTypeId = constLbId, ConstructionTypeName = "Load Bearing", YearBuilt = 2014, NumberOfFloors = 2 },
                new { PolicyId = polHariId, PropertyTypeId = propCommId, PropertyTypeName = "Commercial", ConstructionTypeId = constRccId, ConstructionTypeName = "RCC", YearBuilt = 2017, NumberOfFloors = 3 },
                new { PolicyId = polGitaId, PropertyTypeId = propIndId, PropertyTypeName = "Industrial", ConstructionTypeId = constSteelId, ConstructionTypeName = "Steel Frame", YearBuilt = 2016, NumberOfFloors = 3 }
            );

            builder.Entity<Policy>().OwnsOne(p => p.Address).HasData(
                new { PolicyId = polRabindraId, ProvinceId = provBagmati, ProvinceName = "Bagmati", DistrictId = distKathmandu, DistrictName = "Kathmandu", MunicipalityId = munKtmMetropolitan, MunicipalityName = "Kathmandu Metropolitan" },
                new { PolicyId = polEjanId, ProvinceId = provBagmati, ProvinceName = "Bagmati", DistrictId = distLalitpur, DistrictName = "Lalitpur", MunicipalityId = munLalMetropolitan, MunicipalityName = "Lalitpur Metropolitan" },
                new { PolicyId = polKrishaId, ProvinceId = provKoshi, ProvinceName = "Koshi", DistrictId = distJhapa, DistrictName = "Jhapa", MunicipalityId = munBirtamod, MunicipalityName = "Birtamod Municipality" },
                new { PolicyId = polPrakashId, ProvinceId = provGandaki, ProvinceName = "Gandaki", DistrictId = distKaski, DistrictName = "Kaski", MunicipalityId = munPokharaMetropolitan, MunicipalityName = "Pokhara Metropolitan" },
                new { PolicyId = polSurajId, ProvinceId = provKarnali, ProvinceName = "Karnali", DistrictId = distSurkhet, DistrictName = "Surkhet", MunicipalityId = munBirendranagar, MunicipalityName = "Birendranagar Municipality" },
                new { PolicyId = polRameshId, ProvinceId = provMadhesh, ProvinceName = "Madhesh", DistrictId = distDhanusha, DistrictName = "Dhanusha", MunicipalityId = munJanakpur, MunicipalityName = "Janakpur Sub-Metropolitan" },
                new { PolicyId = polBinodId, ProvinceId = provLumbini, ProvinceName = "Lumbini", DistrictId = distRupandehi, DistrictName = "Rupandehi", MunicipalityId = munButwal, MunicipalityName = "Butwal Sub-Metropolitan" },
                new { PolicyId = polMayaId, ProvinceId = provSudurpashchim, ProvinceName = "Sudurpashchim", DistrictId = distKailali, DistrictName = "Kailali", MunicipalityId = munDhangadhi, MunicipalityName = "Dhangadhi Sub-Metropolitan" },
                new { PolicyId = polHariId, ProvinceId = provKoshi, ProvinceName = "Koshi", DistrictId = distJhapa, DistrictName = "Jhapa", MunicipalityId = munDamak, MunicipalityName = "Damak Municipality" },
                new { PolicyId = polGitaId, ProvinceId = provKoshi, ProvinceName = "Koshi", DistrictId = distMorang, DistrictName = "Morang", MunicipalityId = munBiratnagar, MunicipalityName = "Biratnagar Metropolitan" }
            );

            builder.Entity<Policy>().OwnsOne(p => p.Location).HasData(
                new { PolicyId = polRabindraId, Latitude = 27.7120, Longitude = 85.3129 },
                new { PolicyId = polEjanId, Latitude = 27.6712, Longitude = 85.3188 },
                new { PolicyId = polKrishaId, Latitude = 26.6350, Longitude = 87.9800 },
                new { PolicyId = polPrakashId, Latitude = 28.2150, Longitude = 83.9900 },
                new { PolicyId = polSurajId, Latitude = 28.6012, Longitude = 81.6350 },
                new { PolicyId = polRameshId, Latitude = 26.7288, Longitude = 85.9250 },
                new { PolicyId = polBinodId, Latitude = 27.7020, Longitude = 83.4510 },
                new { PolicyId = polMayaId, Latitude = 28.6850, Longitude = 80.5850 },
                new { PolicyId = polHariId, Latitude = 26.6690, Longitude = 87.6850 },
                new { PolicyId = polGitaId, Latitude = 26.4530, Longitude = 87.2720 }
            );

            builder.Entity<Policy>().OwnsOne(p => p.SumInsured).HasData(
                new { PolicyId = polRabindraId, Amount = 12000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polEjanId, Amount = 8500000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polKrishaId, Amount = 9000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polPrakashId, Amount = 15000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polSurajId, Amount = 6000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polRameshId, Amount = 7500000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polBinodId, Amount = 50000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polMayaId, Amount = 5000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polHariId, Amount = 11000000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polGitaId, Amount = 14000000m, Currency = Money.DefaultCurrency }
            );

            builder.Entity<Policy>().OwnsOne(p => p.PremiumAmount).HasData(
                new { PolicyId = polRabindraId, Amount = 20000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polEjanId, Amount = 15000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polKrishaId, Amount = 18000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polPrakashId, Amount = 30000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polSurajId, Amount = 12000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polRameshId, Amount = 14000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polBinodId, Amount = 90000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polMayaId, Amount = 10000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polHariId, Amount = 22000m, Currency = Money.DefaultCurrency },
                new { PolicyId = polGitaId, Amount = 28000m, Currency = Money.DefaultCurrency }
            );

            builder.Entity<Policy>().OwnsOne(p => p.Period).HasData(
                new { PolicyId = polRabindraId, StartDate = new DateOnly(2026, 1, 15), EndDate = new DateOnly(2027, 1, 15) },
                new { PolicyId = polEjanId, StartDate = new DateOnly(2026, 2, 10), EndDate = new DateOnly(2027, 2, 10) },
                new { PolicyId = polKrishaId, StartDate = new DateOnly(2026, 3, 1), EndDate = new DateOnly(2027, 3, 1) },
                new { PolicyId = polPrakashId, StartDate = new DateOnly(2026, 4, 12), EndDate = new DateOnly(2027, 4, 12) },
                new { PolicyId = polSurajId, StartDate = new DateOnly(2026, 5, 10), EndDate = new DateOnly(2027, 5, 10) },
                new { PolicyId = polRameshId, StartDate = new DateOnly(2026, 3, 20), EndDate = new DateOnly(2027, 3, 20) },
                new { PolicyId = polBinodId, StartDate = new DateOnly(2026, 1, 1), EndDate = new DateOnly(2027, 1, 1) },
                new { PolicyId = polMayaId, StartDate = new DateOnly(2026, 6, 1), EndDate = new DateOnly(2027, 6, 1) },
                new { PolicyId = polHariId, StartDate = new DateOnly(2026, 2, 28), EndDate = new DateOnly(2027, 2, 28) },
                new { PolicyId = polGitaId, StartDate = new DateOnly(2026, 5, 15), EndDate = new DateOnly(2027, 5, 15) }
            );
        }
    }
}