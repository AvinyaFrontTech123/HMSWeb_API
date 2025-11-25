using System;
using System.ComponentModel.DataAnnotations;

namespace HMS_BusinessEntities.Models.Security_Mgmt
{
    public class UserDto
    {
        public long UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        public long? Employee_Id { get; set; }
        public bool IsActive { get; set; }
        public DateTime? Created_Date { get; set; }
        public long? Created_By { get; set; }
        public DateTime? Updated_Date { get; set; }
        public long? Updated_By { get; set; }
    }
}
