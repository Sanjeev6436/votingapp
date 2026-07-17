using StackExchange.Redis;
using Npgsql;

class Program {
    static void Main() {
        var redis = ConnectionMultiplexer.Connect("redis:6379");
        var db = redis.GetDatabase();
        var connString = "Host=postgres;Username=postgres;Password=postgres;Database=votes";
        using var conn = new NpgsqlConnection(connString);
        conn.Open();

        while (true) {
            var vote = db.ListLeftPop("votes");
            if (!vote.IsNull) {
                using var cmd = new NpgsqlCommand("UPDATE results SET count = count + 1 WHERE option = @opt", conn);
                cmd.Parameters.AddWithValue("opt", vote.ToString());
                cmd.ExecuteNonQuery();
            }
            System.Threading.Thread.Sleep(1000);
        }
    }
}
