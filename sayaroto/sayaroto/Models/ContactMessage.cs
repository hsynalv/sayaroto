using System;
using System.ComponentModel.DataAnnotations;

namespace sayaroto.Models
{
    /// <summary>
    /// İletişim formundan gelen mesajlar için model
    /// </summary>
    public class ContactMessage
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(100)]
        public string LastName { get; set; }

        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        [StringLength(255)]
        public string Email { get; set; }

        [Required]
        public string Message { get; set; }

        public bool IsRead { get; set; }
        public DateTime? ReadDateTime { get; set; }

        public DateTime addDateTime { get; set; }
        public DateTime? updateDateTime { get; set; }
        public bool isDelete { get; set; }
    }
}




