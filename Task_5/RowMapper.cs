using Npgsql;

namespace ru.itis.shop.infrastructure.persistence.jdbc;

public class RowMapper<T> : IRowMapper<T>
{
    private readonly Func<NpgsqlDataReader, T> _mapFunction;

    public RowMapper(Func<NpgsqlDataReader, T> mapFunction)
    {
        _mapFunction = mapFunction;
    }

    public T MapRow(NpgsqlDataReader row)
    {
        return _mapFunction(row);
    }
}