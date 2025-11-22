using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Archideco.DAL.Models
{
    public class UserListProductViewModel
    {
        [Key]
        public int Id { get; set; }

        public int? UserListId { get; set; }

        public int? ProductId { get; set; }

        [Column(TypeName = "timestamp without time zone")]
        public DateTime? AddedDate { get; set; }
    }
}
