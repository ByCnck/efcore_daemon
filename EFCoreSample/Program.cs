// EF Core 示例程序
using EFCoreSample;
using EFCoreSample.Models;

Console.WriteLine("===== EF Core 示例程序 =====");

// 验证数据库连接
Console.WriteLine("\n1. 验证数据库连接...");
using (var context = new ApplicationDbContext())
{
    // 检查数据库连接是否正常（在使用迁移的情况下，表结构已通过迁移创建）
    context.Database.CanConnect();
    Console.WriteLine("数据库连接成功");
}

// 添加新用户
Console.WriteLine("\n2. 添加新用户...");
using (var context = new ApplicationDbContext())
{
    var newUser = new User { Name = "王五", Email = "wangwu@example.com", CreatedAt = DateTime.UtcNow };
    context.Users.Add(newUser);
    context.SaveChanges();
    Console.WriteLine($"添加用户成功: {newUser.Name} ({newUser.Email})");
}

// 查询所有用户
Console.WriteLine("\n3. 查询所有用户...");
using (var context = new ApplicationDbContext())
{
    var users = context.Users.ToList();
    Console.WriteLine($"共找到 {users.Count} 个用户:");
    foreach (var user in users)
    {
        Console.WriteLine($"- ID: {user.Id}, 姓名: {user.Name}, 邮箱: {user.Email}, 创建时间: {user.CreatedAt}");
    }
}

// 更新用户信息
Console.WriteLine("\n4. 更新用户信息...");
using (var context = new ApplicationDbContext())
{
    var userToUpdate = context.Users.FirstOrDefault(u => u.Name == "张三");
    if (userToUpdate != null)
    {
        userToUpdate.Email = "zhangsan_updated@example.com";
        context.SaveChanges();
        Console.WriteLine($"更新用户成功: {userToUpdate.Name} 的邮箱已更新为 {userToUpdate.Email}");
    }
}

// 删除用户
Console.WriteLine("\n5. 删除用户...");
using (var context = new ApplicationDbContext())
{
    var userToDelete = context.Users.FirstOrDefault(u => u.Name == "李四");
    if (userToDelete != null)
    {
        context.Users.Remove(userToDelete);
        context.SaveChanges();
        Console.WriteLine($"删除用户成功: {userToDelete.Name}");
    }
}

// 再次查询所有用户以显示结果
Console.WriteLine("\n6. 再次查询所有用户...");
using (var context = new ApplicationDbContext())
{
    var users = context.Users.ToList();
    Console.WriteLine($"共找到 {users.Count} 个用户:");
    foreach (var user in users)
    {
        Console.WriteLine($"- ID: {user.Id}, 姓名: {user.Name}, 邮箱: {user.Email}, 创建时间: {user.CreatedAt}");
    }
}

Console.WriteLine("\n===== 操作完成 =====");
