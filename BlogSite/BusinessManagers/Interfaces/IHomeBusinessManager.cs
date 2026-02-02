using BlogSite.Models.HomeViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BlogSite.BusinessManagers.Interfaces
{
    public interface IHomeBusinessManager
    {
        ActionResult<AuthorViewModel> GetAuthorViewModel(string authorId, string searchString, int? page);
    }
}
