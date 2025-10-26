namespace Server.Data
{
    public class Dbconnection
    {
        public IConfiguration Configuration { get; }
        public String GetConnection() => Configuration.GetSection("ConnectionStrings").GetSection("dbconstring").Value;
        public Dbconnection(IConfiguration configuration)
        {
            Configuration = configuration;
        }

    }
}
