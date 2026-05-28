using System.Threading.Tasks;
using Testcontainers.MsSql;
using Xunit;

namespace Tests.Infrastructure
{
    public class SqlServerFixture : IAsyncLifetime
    {
        public MsSqlContainer Container { get; } = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        public async Task InitializeAsync() => await Container.StartAsync();

        public async Task DisposeAsync() => await Container.DisposeAsync();
    }

    [CollectionDefinition("DatabaseCollection")]
    public class DatabaseCollection : ICollectionFixture<SqlServerFixture>
    {
    }
}