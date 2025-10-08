namespace PlanetaChistoti.Services
{
    public static class LoginService
    {
        public static bool ValidateUser(string username, string password)
        {
            const string testUsername = "login";
            const string testPassword = "pass";

            return username == testUsername && password == testPassword;
        }
    }
}
