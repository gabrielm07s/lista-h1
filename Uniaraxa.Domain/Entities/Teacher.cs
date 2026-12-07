using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Uniaraxa.Domain.Entities;

public class Teacher
{
    public int Id { get; set; }

    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(320)]
    [JsonPropertyName("eMail")]
    public string Email { get; set; } = string.Empty;

    [Required, Url, StringLength(500)]
    public string UrlLattes { get; set; } = string.Empty;

    public DateOnly DataAdmissao { get; set; }
}
