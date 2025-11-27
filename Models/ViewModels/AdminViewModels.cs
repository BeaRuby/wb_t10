using System.ComponentModel.DataAnnotations;

namespace OnlineStore.Models.ViewModels
{

    public class RoleViewModel
    {
        public string Id { get; set; }
        [Required(AllowEmptyStrings = false)]
        [Display(Name = "Role Name")]
        public string Name { get; set; }

    }


}
