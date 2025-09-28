using EFCoreSample.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace EFCoreSample;

public class ApplicationDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    
    private readonly IConfiguration? _configuration;
    
    public ApplicationDbContext()
    {
        // 默认构造函数
    }
    
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    
    public ApplicationDbContext(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            // 构建配置对象，用于读取appsettings.json
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .Build();
            
            // 使用PostgreSQL数据库
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            optionsBuilder.UseNpgsql(connectionString);
        }
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // 先配置实体，然后再应用全局命名约定
        ConfigureEntities(modelBuilder);

        // 配置全局命名约定：将所有表名、列名、键名和索引名转换为小写
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            // 将表名转换为小写
            entityType.SetTableName(entityType.GetTableName()?.ToLowerInvariant());

            // 将列名转换为小写
            foreach (var property in entityType.GetProperties())
            {
                property.SetColumnName(property.GetColumnName().ToLowerInvariant());
            }

            // 将主键名转换为小写
            foreach (var key in entityType.GetKeys())
            {
                key.SetName(key.GetName()?.ToLowerInvariant());
            }

            // 将外键约束名转换为小写
            foreach (var foreignKey in entityType.GetForeignKeys())
            {
                foreignKey.SetConstraintName(foreignKey.GetConstraintName()?.ToLowerInvariant());
            }

            // 将索引名转换为小写
            foreach (var index in entityType.GetIndexes())
            {
                string indexName = index.GetDatabaseName();
                if (indexName != null)
                {
                    // 如果索引名以IX_开头（EF Core默认格式），则替换为ix_
                    if (indexName.StartsWith("IX_"))
                    {
                        indexName = "ix_" + indexName.Substring(3);
                    }
                    index.SetDatabaseName(indexName.ToLowerInvariant());
                }
            }
        }
    }

    private void ConfigureEntities(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasKey(u => u.Id);
            
        modelBuilder.Entity<User>()
            .Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(100);
            
        modelBuilder.Entity<User>()
            .Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(255);
            
        modelBuilder.Entity<User>()
            .Property(u => u.CreatedAt)
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        // 为Name字段添加索引（不指定显式名称）
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Name);
            
        // 添加一些种子数据
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, Name = "张三", Email = "zhangsan@example.com", CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new User { Id = 2, Name = "李四", Email = "lisi@example.com", CreatedAt = new DateTime(2024, 1, 2, 0, 0, 0, DateTimeKind.Utc) }
        );
    }
}