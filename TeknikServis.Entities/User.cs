namespace TeknikServis.Entities;

public class User : BaseEntity
{
    public string FullName {get; set;} = string.Empty;
    public string Email {get; set;} = string.Empty;
    public string PasswordHash {get; set;} = string.Empty;
    public string Role {get; set;} = "Customer";
    public bool IsPrivacyPolicyAccepted {get; set;}
    public bool IsTermsAccepted {get; set;}
    public ICollection<Device> Devices {get; set;} = new List<Device>();
}