using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Surveillance.Domain.Entities
{
    public class BmcLocality
    {
        public int SlNo { get; set; }

        [Required]
        [StringLength(150)]
        public string LocalityName { get; set; } = string.Empty;

        public int WardNo { get; set; }

        [Required]
        [StringLength(50)]
        public string ZoneName { get; set; } = string.Empty;
    }
}
