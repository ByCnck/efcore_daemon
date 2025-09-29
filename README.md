# .NET 8 + EF Core 环境搭建与示例项目

## 环境搭建

### 1. 系统要求
- Ubuntu 24.04.3 LTS
- 互联网连接
- PostgreSQL 17 数据库服务器

### 2. 安装 .NET 8 SDK

执行以下命令安装 .NET 8 SDK：

```bash
# 更新软件包列表
sudo apt update

# 安装必要的依赖包
sudo apt install -y wget apt-transport-https software-properties-common

# 下载微软的配置包
wget https://packages.microsoft.com/config/ubuntu/24.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb

# 安装配置包
sudo dpkg -i packages-microsoft-prod.deb

# 再次更新软件包列表
sudo apt update

# 安装 .NET 8 SDK
sudo apt install -y dotnet-sdk-8.0

# 验证安装是否成功
dotnet --version
```

### 3. 安装 PostgreSQL 17

如果尚未安装 PostgreSQL 17，请执行以下命令：

```bash
# 添加 PostgreSQL 17 仓库
sudo sh -c 'echo "deb http://apt.postgresql.org/pub/repos/apt $(lsb_release -cs)-pgdg main" > /etc/apt/sources.list.d/pgdg.list'

# 导入仓库密钥
wget --quiet -O - https://www.postgresql.org/media/keys/ACCC4CF8.asc | sudo apt-key add -

# 更新软件包列表
sudo apt update

# 安装 PostgreSQL 17
sudo apt install -y postgresql-17

# 启动 PostgreSQL 服务
sudo systemctl start postgresql.service

# 设置 PostgreSQL 服务开机自启
sudo systemctl enable postgresql.service
```

### 4. 创建数据库和用户

```bash
# 切换到 postgres 用户
sudo -i -u postgres

# 进入 PostgreSQL 命令行
psql

# 创建数据库
CREATE DATABASE "EFCoreSample";

# 创建用户（请替换为您的密码）
CREATE USER postgres WITH PASSWORD 'postgres';

# 授予权限
GRANT ALL PRIVILEGES ON DATABASE "EFCoreSample" TO postgres;

# 退出 PostgreSQL 命令行
\q

# 退出 postgres 用户
exit
```

## 示例项目

本项目是一个使用 EF Core 的简单控制台应用程序，演示了基本的数据库操作，包括创建数据库、添加数据、查询数据、更新数据和删除数据。

### 项目结构

```
EFCoreSample/
├── Models/
│   └── User.cs         # 用户模型类
├── ApplicationDbContext.cs  # 数据库上下文类
├── Program.cs          # 主程序，包含所有操作示例
├── EFCoreSample.csproj # 项目文件
├── appsettings.json    # 配置文件，包含数据库连接字符串
└── README.md           # 项目文档
```

### 依赖包

项目使用了以下 NuGet 包：
- `Microsoft.EntityFrameworkCore` - EF Core 核心包
- `Microsoft.EntityFrameworkCore.Design` - EF Core 设计工具
- `Npgsql.EntityFrameworkCore.PostgreSQL` - PostgreSQL 数据库提供者
- `Microsoft.Extensions.Configuration` - 配置管理
- `Microsoft.Extensions.Configuration.Json` - JSON 配置提供者

### 运行项目

1. 进入项目目录：
   ```bash
   cd EFCoreSample
   ```

2. 配置数据库连接字符串：
   编辑 `appsettings.json` 文件，根据您的 PostgreSQL 配置修改连接字符串：
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=EFCoreSample;Username=postgres;Password=postgres"
     }
   }
   ```

3. 还原项目依赖：
   ```bash
   dotnet restore
   ```
   
   或者手动安装依赖包：
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore --version 9.0.9
   dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.9
   dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.2
   dotnet add package Microsoft.Extensions.Configuration --version 8.0.0
   dotnet add package Microsoft.Extensions.Configuration.Json --version 8.0.0
   ```

4. 构建并运行项目：
   ```bash
   dotnet run
   ```

### 功能说明

项目演示了以下数据库操作：
1. **验证数据库连接** - 检查与PostgreSQL数据库的连接是否正常
2. **添加新用户** - 向数据库中添加新的用户记录
3. **查询所有用户** - 从数据库中查询并显示所有用户信息
4. **更新用户信息** - 修改现有用户的邮箱地址
5. **删除用户** - 从数据库中删除指定用户
6. **再次查询** - 显示操作后的所有用户信息

> 注意：项目使用EF Core迁移功能来创建和管理数据库表结构，而不是通过EnsureCreated()方法。

### 数据库信息

项目使用 PostgreSQL 数据库，数据库连接信息配置在 `appsettings.json` 文件中。

表结构通过EF Core迁移功能创建和管理。在运行应用程序前，确保已执行迁移命令来初始化数据库。

默认连接字符串格式：
```
Host=localhost;Database=EFCoreSample;Username=postgres;Password=postgres
```

连接字符串参数说明：
- `Host`: 数据库服务器地址
- `Database`: 数据库名称
- `Username`: 数据库用户名
- `Password`: 数据库密码
- 可选参数：`Port`（默认5432）、`Pooling`、`Timeout` 等

## 扩展学习

### EF Core 迁移

项目使用EF Core迁移功能来管理数据库结构，这是推荐的方式。在首次运行应用程序前，需要执行以下命令初始化数据库：

```bash
# 安装 EF Core 工具
# 注意：该命令需要在项目目录外执行
dotnet tool install --global dotnet-ef

# 在项目目录内初始化迁移
cd EFCoreSample
dotnet ef migrations add InitialCreate

# 应用迁移到数据库
dotnet ef database update
```

### 全局索引名称自动小写配置

本项目实现了一种全局配置机制，可以自动将EF Core默认生成的索引名称转换为小写格式，无需为每个索引手动指定名称。

#### 实现原理

在`ApplicationDbContext.cs`文件中，我们通过优化`OnModelCreating`方法实现了这一功能：

1. **分离配置逻辑**：将实体配置和全局命名约定分离到不同的方法中，确保执行顺序正确
2. **特殊处理索引名称**：专门处理EF Core默认生成的`IX_`前缀索引名称，将其转换为`ix_`小写格式

核心实现代码如下：

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    // 先配置实体，然后再应用全局命名约定
    ConfigureEntities(modelBuilder);

    // 配置全局命名约定
    foreach (var entityType in modelBuilder.Model.GetEntityTypes())
    {
        // ...其他全局配置（表名、列名等）...

        // 将索引名转换为小写
        foreach (var index in entityType.GetIndexes())
        {
            string indexName = index.GetDatabaseName();
            if (indexName != null)
            {
                // 特别处理EF Core默认的IX_前缀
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
    // 实体配置代码...
}
```

#### 优势

- **完全自动化**：无需为每个索引手动指定`.HasDatabaseName()`
- **统一命名规范**：确保所有索引名称遵循小写命名约定
- **扩展性强**：新添加的实体和索引自动应用相同的命名规则
- **代码整洁**：分离了实体配置和全局命名约定，提高了代码可维护性

使用此功能后，所有通过`.HasIndex()`定义的索引（不指定显式名称）都会自动生成小写格式的名称，例如`ix_users_name`。

### 常见问题解决

1. **无法找到 dotnet 命令**
   - 确认 .NET 8 SDK 安装成功
   - 检查 PATH 环境变量是否包含 .NET 的安装路径

2. **NuGet 包还原失败**
   - 确认互联网连接正常
   - 尝试使用 `dotnet restore` 命令手动还原包

3. **项目依赖包缺失**
   - 运行 `dotnet restore` 命令还原项目所需的 NuGet 包
   - 或者手动安装依赖包：
     ```bash
     dotnet add package Microsoft.EntityFrameworkCore --version 9.0.9
     dotnet add package Microsoft.EntityFrameworkCore.Design --version 9.0.9
     dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 9.0.2
     dotnet add package Microsoft.Extensions.Configuration --version 8.0.0
     dotnet add package Microsoft.Extensions.Configuration.Json --version 8.0.0
     ```
   - 确保能够访问 NuGet 包源

3. **数据库连接错误**
   - 检查 PostgreSQL 服务是否正在运行：`sudo systemctl status postgresql.service`
   - 确认 `appsettings.json` 中的连接字符串正确
   - 验证数据库用户是否有足够的权限
   - 检查防火墙设置是否允许连接到 PostgreSQL 端口（默认5432）

## 参考资源

- [.NET 官方文档](https://docs.microsoft.com/zh-cn/dotnet/)
- [EF Core 官方文档](https://docs.microsoft.com/zh-cn/ef/core/)
- [Npgsql EF Core 文档](https://www.npgsql.org/efcore/)