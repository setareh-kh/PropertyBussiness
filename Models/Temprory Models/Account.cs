namespace PropertyBusiness.Models;

public abstract class Account
{
    public int Id { get; set; }

    public required string EmailAccount { get; set; }

    public void SignIn()
    {
    }

    public void SignOut()
    {
    }
}