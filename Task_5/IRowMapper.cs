using Npgsql;

namespace ru.itis.shop.infrastructure.persistence.jdbc;

public interface IRowMapper<T>
{
    T MapRow(NpgsqlDataReader row);
}