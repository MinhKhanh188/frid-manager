using System.ComponentModel.DataAnnotations;

namespace MEFOBASE.Authorization.Users.Dto
{
    public class ChangeUserLanguageDto
    {
        [Required]
        public string LanguageName { get; set; }
    }
}
