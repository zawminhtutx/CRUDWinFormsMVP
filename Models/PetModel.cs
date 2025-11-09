using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
namespace CRUDWinFormsMVP.Models
{
    public class PetModel
    {
        //Fields
        private int id;
        private string name = string.Empty;
        private string type = string.Empty;
        private string colour = string.Empty;

        //Properties - Valitation is not implemented in this example
        [DisplayName("Pet ID")]
        public int Id { 
            get => id; 
            set => id = value; 
        }
        [DisplayName("Pet Name")]
        [Required(ErrorMessage = "Pet name is required.")]
        [StringLength(50,MinimumLength =3, ErrorMessage = "Pet name must be between 3 and 50 characters.")]
        public string Name { 
            get => name; 
            set => name = value; 
        }
        [DisplayName("Pet Type")]
        [Required(ErrorMessage = "Pet type is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Pet type must be between 3 and 50 characters.")]
        public string Type { 
            get => type; 
            set => type = value; 
        }
        [DisplayName("Pet colour")]
        [Required(ErrorMessage = "Pet color is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Pet color must be between 3 and 50 characters.")]
        public string Colour { 
            get => colour; 
            set => colour = value; 
        }
    }
}
