using System;

namespace Oopprinciples;

public class User
{
    private string passsword = "";
    public string Username { get; }
    // Konstruktor
    public User(string Username)
    {
        this.Username = Username;
    }
    public void Setpassword(string newPassword)
    {
        if (newPassword.Length >= 6)
        {
            passsword = newPassword;
            Console.WriteLine("Lösenord uppdaterat");
        }
        else
        {
            Console.WriteLine("Lösenordet måste vara minst 6 tecken långt");
        }

    }
    public bool CheckPassword(string passwordToCheck)
    {
        return passsword == passwordToCheck;
    }
}





