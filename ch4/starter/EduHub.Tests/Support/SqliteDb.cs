using EduHub.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Tests.Support;

public sealed class SqliteDb : IDisposable
{
    private readonly SqliteConnection _conn = new("DataSource=:memory:");
    public EduHubDbContext Db { get; }

    public SqliteDb()
    {
        _conn.Open();
        Db = new EduHubDbContext(new DbContextOptionsBuilder<EduHubDbContext>().UseSqlite(_conn).Options);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _conn.Dispose();
    }
}
