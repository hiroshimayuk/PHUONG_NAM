using System;
using BCrypt.Net;
var hash = BCrypt.Net.BCrypt.HashPassword("Admin@2025", workFactor: 11);
Console.WriteLine($"Hash cho Admin@2025:");
Console.WriteLine(hash);
// Verify
Console.WriteLine($"Verify: {BCrypt.Net.BCrypt.Verify("Admin@2025", hash)}");
