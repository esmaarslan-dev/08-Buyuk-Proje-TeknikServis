using System.ComponentModel.DataAnnotations;

namespace TeknikServis.Entities.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [MinLength(3, ErrorMessage = "Ad Soyad en az 3 karakter olamlıdır.")]
    public string FullName {get; set;} = string.Empty;

    [Required(ErrorMessage = "E-posta alanı zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    public string Email {get; set;} = string.Empty;

    [Required(ErrorMessage = "Şifre alanı zorunludur.")]
    [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olamlıdır.")]
    public string Password {get; set;} = string.Empty;

    [Range(typeof(bool), "true", "true", ErrorMessage = "Gizlilik politaksını onaylamanız zorunludur. ")]
    public bool IsPrivacyPolicyAccepted {get; set;}

    [Range(typeof(bool), "true", "true", ErrorMessage = "Kullanım şartlarını onaylamanız zorunludur.")]
    public bool IsTermsAccepted {get; set;}


}