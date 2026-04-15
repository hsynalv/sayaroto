using System;
using System.ComponentModel.DataAnnotations;

namespace sayaroto.Models
{
    public class Admin
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Kullanıcı adı gereklidir.")]
        [StringLength(50, ErrorMessage = "Kullanıcı adı en fazla 50 karakter olabilir.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Şifre gereklidir.")]
        [StringLength(255)]
        public string Password { get; set; }

        public DateTime addDateTime { get; set; }
        public DateTime? updateDateTime { get; set; }
        public bool isDelete { get; set; }
    }
}



