using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

namespace Project06.Models
{
        public class FriendModel
        {
            [Key]
            public int Id { get; set; }
            [Required, MinLength(3)]
            public string Name { get; set; }
            [Required]
            public string Number {  get; set; }
        }
}
