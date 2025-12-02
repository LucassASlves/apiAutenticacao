using System.ComponentModel.DataAnnotations;

public class AlterarSenhaDTO
{
    [Required]
    [EmailAddress]
    public string Email { get; set; }

    [Required]
    public string SenhaAtual { get; set; }

    [Required]
    [MinLength(6)]
    public string NovaSenha { get; set; }

    [Required]
    [Compare(nameof(NovaSenha), ErrorMessage = "A confirmação da nova senha não confere.")]
    public string ConfirmarNovaSenha { get; set; }
}
