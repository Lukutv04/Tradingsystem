namespace App;

public class User
{
    public string Email;
    public string Password; 
    public List<Item> Inventory = new List<Item>();

    public User(string email, string password)
    {
        Email = email;
        Password = password;
    }

    public bool CheckPassword(string password)
    {
        return Password == password;
    }
}
