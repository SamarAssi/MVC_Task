using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVC;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [MinLength(3, ErrorMessage = "MinLenght is 3")]
    [MaxLength(20, ErrorMessage = "MaxLenght is 20")]
    [Column(TypeName = "varchar(20)")]
    public string Name { get; set; } = string.Empty;

    [Range(20, 80, ErrorMessage = "Age range should be between 20 and 80")]
    public int Age { get; set; }

    [Column(TypeName = "varchar(168)")]
    public string City { get; set; } = string.Empty;
}
