using Awesome.Models.Base;
using System.ComponentModel.DataAnnotations.Schema;

namespace Awesome.Models
{
    public class Team : BaseEntity
    {
        public string Name { get; set; }
        public string Job { get; set; }
        public string Description { get; set; }
        public string Image { get; set; }

        [NotMapped]
        public IFormFile  Photo { get; set; }
    }
}
