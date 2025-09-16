using Logic;

Console.WriteLine("Password Generator Demo");
Console.WriteLine("======================");

// Test basic password generation
Console.WriteLine("\n1. Basic password generation (minimum length 15):");
for (int i = 0; i < 3; i++)
{
    var password = PasswordGenerator.GeneratePassword(15);
    Console.WriteLine($"   {password} (length: {password.Length})");
}

// Test with special character replacement
Console.WriteLine("\n2. Password with special character replacement (minimum length 20):");
for (int i = 0; i < 3; i++)
{
    var password = PasswordGenerator.GeneratePassword(20, true);
    Console.WriteLine($"   {password} (length: {password.Length})");
}

// Test edge cases
Console.WriteLine("\n3. Testing edge cases:");
try
{
    PasswordGenerator.GeneratePassword(5);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"   Expected exception for minLength=5: {ex.Message}");
}

try
{
    PasswordGenerator.GeneratePassword(1001);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"   Expected exception for minLength=1001: {ex.Message}");
}

Console.WriteLine("\n4. Demonstrating camelCase format:");
var shortPassword = PasswordGenerator.GeneratePassword(25);
Console.WriteLine($"   {shortPassword}");
Console.WriteLine($"   First char is lowercase: {char.IsLower(shortPassword[0])}");

Console.WriteLine("\nPassword generation completed successfully!");