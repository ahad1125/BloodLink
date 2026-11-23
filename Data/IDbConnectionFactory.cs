using System.Data.Common;

namespace Web_Project.Data;

public interface IDbConnectionFactory
{
    DbConnection CreateConnection();
}
