using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ZombieParty.Models
{
    public class Zombie
    {
        public int Id { get; set; }

        // S24 Labo 1 : Remplacé [DisplayName] par [Display(Name = "...")] en conservant
        // les clés existantes de Models.Zombie.(en|fr).resx (ex. ForceLevel)
        [Display(Name = "Name")]
        [StringLength(20, MinimumLength = 5)]
        public string Name { get; set; }

        [Display(Name = "ShortDesc")]
        [StringLength(255)]
        public string ShortDesc { get; set; }

        [Display(Name = "Point")]
        [Range(1, 20, ErrorMessage = "ValidationRange")]
        public int Point { get; set; }

        [Display(Name = "ForceLevel")]
        public int Force { get; set; }

        [Display(Name = "Image")]
        [ValidateNever]
        public string Image { get; set; }

        // FACULTATIF on peut formellement identifier le champ lien
        // sinon le champ de foreignKey sera auto généré dans la BD
        [Display(Name = "ZombieType")]
        [ForeignKey("ZombieType")]
        public int ZombieTypeId { get; set; }
        [ValidateNever]
        public virtual ZombieType? ZombieType { get; set; }

        [Display(Name = "HuntingLogs")]
        [ValidateNever]
        public virtual List<HuntingLog> HuntingLogs { get; set; }
    }
}
