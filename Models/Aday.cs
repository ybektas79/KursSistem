using System.ComponentModel.DataAnnotations;

namespace KursSistem.Models
{
    public class Aday
    {
        [Required(ErrorMessage ="E-Mail girşi zorunludur.")]
        public String? Email{get;set;} =string.Empty;
        
        [Required(ErrorMessage ="İsim girşi zorunludur.")]
        public String? FirstName{get;set;} =string.Empty;
        
        [Required(ErrorMessage ="Soyisim girşi zorunludur.")]
        public String? LastName{get;set;} =string.Empty;
        public int? Age{get;set;}
        public String? SecilenKurs{get;set;} =string.Empty;
        public DateTime KayitTar{get;set;}

        public Aday()
        {
            KayitTar = DateTime.Now;
        }


    }
}