namespace CarAggregator.Api.Data;

public static class ConnectionStrings
{
    public static string Resolve(IConfiguration configuration)
    {
        var raw = configuration.GetConnectionString("Default");
        if (string.IsNullOrWhiteSpace(raw))
            raw = configuration["DATABASE_URL"];

        if (string.IsNullOrWhiteSpace(raw))
            return "";

        if (raw.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
            || raw.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return FromPostgresUri(raw);
        }

        return raw;
    }

    // Supabase hands out a libpq URI. Npgsql wants a keyword string.
    private static string FromPostgresUri(string raw)
    {
        var uri = new Uri(raw);
        var userInfo = uri.UserInfo.Split(':', 2);
        var username = Uri.UnescapeDataString(userInfo[0]);
        var password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "";
        var database = uri.AbsolutePath.Trim('/');

        return string.Join(';',
            $"Host={uri.Host}",
            $"Port={(uri.Port > 0 ? uri.Port : 5432)}",
            $"Database={database}",
            $"Username={username}",
            $"Password={password}",
            "SSL Mode=Require",
            "Trust Server Certificate=true");
    }
}
