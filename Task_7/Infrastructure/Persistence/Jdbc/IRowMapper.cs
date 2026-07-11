using Npgsql;

namespace Practice7.Infrastructure.Persistence.Jdbc;

public interface IRowMapper<T>
{
    T MapRow(NpgsqlDataReader row);
}