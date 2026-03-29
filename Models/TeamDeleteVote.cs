using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Clashcore.Models;

public class TeamDeleteVote
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int TeamId { get; set; }
    
    [ForeignKey("TeamId")]
    public Team Team { get; set; } = null!;

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey("UserId")]
    public ApplicationUser User { get; set; } = null!;

    public bool Approved { get; set; }
}
