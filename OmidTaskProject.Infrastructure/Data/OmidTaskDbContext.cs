using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using OmidTaskProject.Core.Entities;
using System.Collections.Generic;
using System.Text.Json;

namespace OmidTaskProject.Infrastructure.Data
{

        public class OmidTaskDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
        {
            public OmidTaskDbContext(DbContextOptions<OmidTaskDbContext> options) : base(options) { }

            public DbSet<Merchant> Merchants => Set<Merchant>();
            public DbSet<MerchantApiKey> MerchantApiKeys => Set<MerchantApiKey>();
            public DbSet<Category> Categories => Set<Category>();
            public DbSet<MerchantCategory> MerchantCategories => Set<MerchantCategory>();
            public DbSet<RequestType> RequestTypes => Set<RequestType>();
            public DbSet<Request> Requests => Set<Request>();
            public DbSet<RequestEvent> RequestEvents => Set<RequestEvent>();

            protected override void OnModelCreating(ModelBuilder builder)
            {
                base.OnModelCreating(builder);

                // Composite key for MerchantCategory
                builder.Entity<MerchantCategory>()
                    .HasKey(mc => new { mc.MerchantId, mc.CategoryId });

                builder.ApplyConfiguration(new MerchantConfiguration());
                builder.ApplyConfiguration(new MerchantApiKeyConfiguration());
                builder.ApplyConfiguration(new CategoryConfiguration());
                builder.ApplyConfiguration(new MerchantCategoryConfiguration());
                builder.ApplyConfiguration(new RequestTypeConfiguration());
                builder.ApplyConfiguration(new RequestConfiguration());
                builder.ApplyConfiguration(new RequestEventConfiguration());
            }
        }

    #region Configurations
    //   این بخش هم باید جدا میشد و میرفت توی پوشه  Configurations برای هر کلاس ولی ازونجا که پروژه تستی هست همینجا مینویسم
        public class MerchantConfiguration : IEntityTypeConfiguration<Merchant>
        {
            public void Configure(EntityTypeBuilder<Merchant> builder)
            {
                builder.ToTable("Merchants");
                builder.Property(m => m.Title).IsRequired().HasMaxLength(250);
                builder.Property(m => m.Website).HasMaxLength(500);
                builder.Property(m => m.GeoLocation).HasMaxLength(200);
                builder.Property(m => m.PhoneNumber).HasMaxLength(50);
                builder.Property(m => m.Address).HasMaxLength(1000);
            }
        }

        public class MerchantApiKeyConfiguration : IEntityTypeConfiguration<MerchantApiKey>
        {
            public void Configure(EntityTypeBuilder<MerchantApiKey> builder)
            {
                builder.ToTable("MerchantApiKeys");
                builder.Property(a => a.AccessKey).IsRequired().HasMaxLength(400);
                builder.Property(a => a.UniqueTitle).IsRequired().HasMaxLength(250);

                builder.HasOne(a => a.Merchant)
                       .WithMany(m => m.ApiKeys)
                       .HasForeignKey(a => a.MerchantId);
            }
        }

        public class CategoryConfiguration : IEntityTypeConfiguration<Category>
        {
            public void Configure(EntityTypeBuilder<Category> builder)
            {
                builder.ToTable("Categories");
                builder.Property(c => c.Title).IsRequired().HasMaxLength(200);
            }
        }

        public class MerchantCategoryConfiguration : IEntityTypeConfiguration<MerchantCategory>
        {
            public void Configure(EntityTypeBuilder<MerchantCategory> builder)
            {
                builder.ToTable("MerchantCategories");
                builder.HasKey(mc => new { mc.MerchantId, mc.CategoryId });
                builder.Property(mc => mc.Priority).HasDefaultValue(0);

                builder.HasOne(mc => mc.Merchant)
                       .WithMany(m => m.MerchantCategories)
                       .HasForeignKey(mc => mc.MerchantId);

                builder.HasOne(mc => mc.Category)
                       .WithMany(c => c.MerchantCategories)
                       .HasForeignKey(mc => mc.CategoryId);
            }
        }

        public class RequestTypeConfiguration : IEntityTypeConfiguration<RequestType>
        {
            public void Configure(EntityTypeBuilder<RequestType> builder)
            {
                builder.ToTable("RequestTypes");
                builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
                builder.Property(r => r.Description).HasMaxLength(1000);
            }
        }

        public class RequestConfiguration : IEntityTypeConfiguration<Request>
        {
            public void Configure(EntityTypeBuilder<Request> builder)
            {
                builder.ToTable("Requests");

                builder.Property(r => r.Content).IsRequired();
                builder.Property(r => r.Description).HasMaxLength(2000);

                var converter = new ValueConverter<Dictionary<string, MetadataValue>, string>(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Dictionary<string, MetadataValue>>(v, (JsonSerializerOptions)null) ?? new Dictionary<string, MetadataValue>()
                );

                builder.Property(r => r.MetadataJson)
                       .HasColumnName("MetadataJson")
                       .HasColumnType("nvarchar(max)")
                       .HasConversion(converter);
            }
        }

        public class RequestEventConfiguration : IEntityTypeConfiguration<RequestEvent>
        {
            public void Configure(EntityTypeBuilder<RequestEvent> builder)
            {
                builder.ToTable("RequestEvents");
                builder.Property(e => e.Description).IsRequired().HasMaxLength(1000);

                builder.HasOne(e => e.Request)
                       .WithMany(r => r.Events)
                       .HasForeignKey(e => e.RequestId);
            }
        }

        #endregion

}
