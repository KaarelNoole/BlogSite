using BlogSite.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace BlogSite.Models.PostViewModels
{
    public class CreateViewModel
    {
        [Required, Display(Name = "Header Image")]
        public IFormFile HeaderImage { get; set; }
        public Post Post { get; set; }
    }
}
