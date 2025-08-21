using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobCost.Concerns.Constants
{
    public class Constants
    {
        public static readonly int ConnectionTimeout = 9999999;
        public static class ConnectionStrings
        {
            public static string SqlConnectionStringKey = "DefaultConnection";
        }
        public static class Login
        {
            public const string Email = "useremail";
            public const string Name = "name";
            public const string Role = "userrole";
            public const string User = "user";


            public const string InvalidCredentials = "Invalid Credentials";
            public const string UserNotFound = "User Not Found";
            public const string UserAlreadyExists = "User Already Exists with This Email";
        }
        public static class Jwt
        {
            public const string Key = "Jwt:Key";
            public const string Issuer = "Jwt:Issuer";
            public const string Audience = "Jwt:Audience";
            public const string Subject = "Jwt:Subject";
        }
    }
}
