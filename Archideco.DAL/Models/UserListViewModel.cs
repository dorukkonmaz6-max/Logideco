using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
     public class UserListViewModel
    {
        public  int Id { get; set; } // Genellikle UI'de gösterilir ama kullanıcı tarafından girilmez

        [Required(ErrorMessage = "User ID is required.")]
        public int UserId { get; set; }

        [Required(ErrorMessage = "List name is required.")]
        [StringLength(100, ErrorMessage = "List name cannot exceed 100 characters.")]
        public string ListName { get; set; }

        [Display(Name = "Created Time")]
        public TimeOnly? CreatedDate { get; set; }

        public List<UserListProductViewModel> Products { get; set; } = new List<UserListProductViewModel>();
    }
}
