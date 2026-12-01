using System.ComponentModel.Design;
using System.Security.Cryptography;
using System.Text;

Console.Write("type a password: ");
string passcode = Console.ReadLine();

string originalPassword = "9F86D081884C7D659A2FEAA0C55AD015A3BF4F1B2B0B822CD15D6C15B0F00A08";

if (Hash(passcode) == originalPassword)
{
    Console.WriteLine("true");
    
}
else
{
    Console.WriteLine("false"); 
}

string Hash(string input)
{
    var inputBytes = Encoding.UTF8.GetBytes(input);
    var inputHash = SHA256.HashData(inputBytes);
    return Convert.ToHexString(inputHash);
}