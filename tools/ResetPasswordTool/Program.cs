using Microsoft.AspNetCore.Identity;

if (args.Length < 2)
{
    Console.Error.WriteLine("Usage: ResetPasswordTool <email> <password>");
    return 1;
}

var email = args[0];
var password = args[1];

var hasher = new PasswordHasher<ApplicationUser>();
var user = new ApplicationUser
{
    Email = email,
    UserName = email,
    MustChangePassword = true
};

var passwordHash = hasher.HashPassword(user, password);
var securityStamp = Guid.NewGuid().ToString();
var concurrencyStamp = Guid.NewGuid().ToString();

Console.WriteLine(passwordHash);
Console.WriteLine(securityStamp);
Console.WriteLine(concurrencyStamp);
return 0;
