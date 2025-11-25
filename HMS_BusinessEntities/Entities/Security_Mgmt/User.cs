using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace HMS_BusinessEntities.Entities.Security_Mgmt
{
    [Table("m_user")]
    public partial class User
    {
        [Key]
        [Column("user_id")]
        public long UserId { get; set; }

        [Column("username")]
        public string UserName { get; set; } = string.Empty;

        [Column("password_hash")]
        public string Password { get; set; }

        [Column("employee_id")]
        public long? Employee_Id { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        [Column("created_date")]
        public DateTime Created_Date { get; set; }

        [Column("created_by")]
        public long Created_By { get; set; }

        [Column("updated_date")]
        public DateTime? Updated_Date { get; set; }

        [Column("updated_by")]
        public long? Updated_By { get; set; }
    }
}
