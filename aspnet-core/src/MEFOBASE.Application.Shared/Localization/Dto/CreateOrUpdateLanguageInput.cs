using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Localization.Dto
{
    public class CreateOrUpdateLanguageInput
    {
        [Required]
        public ApplicationLanguageEditDto Language { get; set; }
    }
}