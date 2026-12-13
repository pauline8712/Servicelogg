using System.ComponentModel.DataAnnotations;

namespace Servicelogg.Api.Features.Auth;

public class JwtOptions
{
    public const string Section = "Jwt";

    [Required, MinLength(32)]
    public string Key { get; set; } = "";

    [Required]
    public string Issuer { get; set; } = "";

    [Required]
    public string Audience { get; set; } = "";
}
