namespace TeknikServis.Entities;

public class Device : BaseEntity
{
    public string Brand {get; set;} = string.Empty;
    public string Model {get; set;} = string.Empty;
    public string SerialNumber {get; set;} = string.Empty;

    public int UserId {get; set;}
    public User? User {get; set;}
}