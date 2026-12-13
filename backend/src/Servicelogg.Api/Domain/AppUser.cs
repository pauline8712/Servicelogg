using Microsoft.AspNetCore.Identity;

namespace Servicelogg.Api.Domain;

public class AppUser : IdentityUser
{
    public string Namn { get; set; } = "";
    public int? FartygId { get; set; }
    public int? TerminalId { get; set; }
    public int? RuttId { get; set; }
}
