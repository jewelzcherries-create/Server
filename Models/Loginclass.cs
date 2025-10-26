namespace Server.Models
{
    public class LoginClass
    {
        public int userid { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string fname { get; set; }
        public string lastname { get; set; }
        public bool isactive { get; set; }
        public DateTime createdat { get; set; }
    }

    public class Loginrequest
    {
        public string username { get; set; }
        public string password { get; set; }
    }

    public class Loginresponse
    {
        public bool success { get; set; }
        public string message { get; set; } = string.Empty;
        public LoginClass? loginclass { get; set; }
        public string? Token { get; set; }
    }
}
