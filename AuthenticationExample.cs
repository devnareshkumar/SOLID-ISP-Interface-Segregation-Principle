using System;

namespace SOLID_ISP.AuthenticationExample
{
    public class User
    {
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
    }

    // ❌ BAD: Monolithic authentication interface
    namespace BadExample
    {
        public interface IAuthenticationService
        {
            bool Login(string username, string password);
            void Logout(string sessionId);
            bool ResetPassword(string email);
            bool ChangePassword(string oldPassword, string newPassword);
            bool ValidateToken(string token);
            string GenerateToken(User user);
            bool IsAuthorized(User user, string permission);
            void SendPasswordResetEmail(string email);
            void LogAuthenticationAttempt(string username, bool success);
            User GetCurrentUser();
        }
    }

    // ✅ GOOD: Segregated authentication interfaces
    namespace GoodExample
    {
        public interface ILoginService
        {
            bool Login(string username, string password);
            void Logout(string sessionId);
        }

        public interface IPasswordService
        {
            bool ResetPassword(string email);
            bool ChangePassword(string oldPassword, string newPassword);
            void SendPasswordResetEmail(string email);
        }

        public interface ITokenService
        {
            bool ValidateToken(string token);
            string GenerateToken(User user);
        }

        public interface IAuthorizationService
        {
            bool IsAuthorized(User user, string permission);
        }

        public interface IUserService
        {
            User GetCurrentUser();
        }

        public interface IAuditService
        {
            void LogAuthenticationAttempt(string username, bool success);
        }

        // Login controller only needs login and password services
        public class LoginController
        {
            private readonly ILoginService _loginService;
            private readonly IPasswordService _passwordService;

            public LoginController(ILoginService loginService, IPasswordService passwordService)
            {
                _loginService = loginService;
                _passwordService = passwordService;
            }

            public void HandleLogin(string username, string password)
            {
                Console.WriteLine($"  → Attempting login for: {username}");
                var success = _loginService.Login(username, password);
                Console.WriteLine(success ? "  ✓ Login successful" : "  ✗ Login failed");
            }

            public void HandlePasswordReset(string email)
            {
                Console.WriteLine($"  → Sending password reset to: {email}");
                _passwordService.SendPasswordResetEmail(email);
                Console.WriteLine("  ✓ Password reset email sent");
            }
        }

        // API middleware only needs token and authorization services
        public class ApiAuthenticationMiddleware
        {
            private readonly ITokenService _tokenService;
            private readonly IAuthorizationService _authService;

            public ApiAuthenticationMiddleware(ITokenService tokenService, IAuthorizationService authService)
            {
                _tokenService = tokenService;
                _authService = authService;
            }

            public bool ValidateRequest(string token, User user, string permission)
            {
                Console.WriteLine("  → Validating API request...");
                var tokenValid = _tokenService.ValidateToken(token);
                var authorized = _authService.IsAuthorized(user, permission);
                var result = tokenValid && authorized;
                Console.WriteLine(result ? "  ✓ Request authorized" : "  ✗ Request denied");
                return result;
            }
        }

        // Simple implementations
        public class LoginService : ILoginService
        {
            public bool Login(string username, string password) => true; // Simulated
            public void Logout(string sessionId) { }
        }

        public class PasswordService : IPasswordService
        {
            public bool ResetPassword(string email) => true;
            public bool ChangePassword(string oldPassword, string newPassword) => true;
            public void SendPasswordResetEmail(string email) { }
        }

        public class TokenService : ITokenService
        {
            public bool ValidateToken(string token) => true; // Simulated
            public string GenerateToken(User user) => "token_123";
        }

        public class AuthorizationService : IAuthorizationService
        {
            public bool IsAuthorized(User user, string permission) => true; // Simulated
        }
    }

    public static class AuthenticationDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - Monolithic Interface:");
            Console.WriteLine("Every component depends on all authentication methods");
            Console.WriteLine("even if it only needs a few\n");
            Console.WriteLine("  ⚠️  LoginController depends on all 10 methods");
            Console.WriteLine("  ⚠️  API Middleware depends on all 10 methods");
            Console.WriteLine("  ⚠️  Password Reset depends on all 10 methods");
            Console.WriteLine("\n⚠️  Problem: Tight coupling and unnecessary dependencies!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - Segregated Interfaces:");
            Console.WriteLine("Each component depends only on what it needs\n");

            var loginService = new GoodExample.LoginService();
            var passwordService = new GoodExample.PasswordService();
            var tokenService = new GoodExample.TokenService();
            var authService = new GoodExample.AuthorizationService();

            Console.WriteLine("Login Controller (needs ILoginService + IPasswordService):");
            var loginController = new GoodExample.LoginController(loginService, passwordService);
            loginController.HandleLogin("naresh", "password123");
            loginController.HandlePasswordReset("naresh@example.com");

            Console.WriteLine("\nAPI Middleware (needs ITokenService + IAuthorizationService):");
            var apiMiddleware = new GoodExample.ApiAuthenticationMiddleware(tokenService, authService);
            var user = new User { Username = "naresh", Email = "naresh@example.com" };
            apiMiddleware.ValidateRequest("token_123", user, "read:data");

            Console.WriteLine("\n✓ Each component depends only on the interfaces it needs!");
            Console.WriteLine("✓ Better testability with fewer mock dependencies!");
        }
    }
}
