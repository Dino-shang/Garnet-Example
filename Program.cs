using StackExchange.Redis;

namespace GarnetTest;

class Program
{
    static async Task Main(string[] args)
    {
        // 假设 Garnet 运行在本地的默认端口 6379
        // 如果您的 Garnet 实例运行在不同的主机或端口上，请修改以下连接字符串
        string connectionString = "localhost:6380";
        
        // ConnectionMultiplexer 是 StackExchange.Redis 的核心，它负责管理连接。
        // 它被设计为在整个应用程序生命周期内重复使用。
        ConnectionMultiplexer redis = null;

        try
        {
            // 连接到 Garnet 服务器。
            Console.WriteLine("--- 正在连接到 Garnet 服务器... ---");
            redis = ConnectionMultiplexer.Connect(connectionString);

            if (redis.IsConnected)
            {
                Console.WriteLine("成功连接到 Garnet 服务器！");
            }
            else
            {
                Console.WriteLine("连接失败。请确保 Garnet 服务器正在运行。");
                return;
            }

            // 获取一个数据库实例
            IDatabase db = redis.GetDatabase();

            // --- 字符串类型操作 ---
            
            // 执行 SET 命令来设置一个键值对
            Console.WriteLine("\n--- 正在执行 SET 'greeting' 'Hello, Garnet!' ---");
            bool isSet = await db.StringSetAsync("greeting", "Hello, Garnet!");
            Console.WriteLine($"SET 命令执行结果: {isSet}");

            // 执行 GET 命令来获取键的值
            Console.WriteLine("\n--- 正在执行 GET 'greeting' ---");
            RedisValue greeting = await db.StringGetAsync("greeting");
            Console.WriteLine($"GET 命令执行结果: {greeting}");
            
            // --- 数字类型操作 ---
            
            // 尝试设置并获取一个数字
            Console.WriteLine("\n--- 正在执行 SET 'user_count' 100 ---");
            await db.StringSetAsync("user_count", 100);
            
            RedisValue userCount = await db.StringGetAsync("user_count");
            Console.WriteLine($"GET 'user_count' 结果: {userCount}");

            // 使用 INCRBY 命令递增一个数字
            Console.WriteLine("\n--- 正在执行 INCRBY 'user_count' 10 ---");
            long updatedCount = await db.StringIncrementAsync("user_count", 10);
            Console.WriteLine($"INCRBY 命令执行结果 (递增后): {updatedCount}");
        }
        catch (RedisConnectionException ex)
        {
            Console.WriteLine($"连接到 Garnet 服务器失败: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"发生错误: {ex.Message}");
        }
        finally
        {
            // 确保在应用程序退出时关闭连接
            if (redis != null)
            {
                redis.Dispose();
            }
        }
    }
}