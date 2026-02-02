using BlogSite.BusinessManagers.Interfaces;
using BlogSite.Data.Models;
using BlogSite.Models.HomeViewModels;
using BlogSite.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;
using PagedList.Core;

namespace BlogSite.BusinessManagers
{
    public class HomeBusinessManager : IHomeBusinessManager
    {
        private readonly IPostService postService;
        private readonly IUserService userService;

        public HomeBusinessManager(
            IPostService postService,
            IUserService service){ 
            this.postService = postService;
            this.userService = service;
            }
        
        public ActionResult<AuthorViewModel> GetAuthorViewModel(string authorId, string searchString, int? page)
        {
            if (authorId == null)
                return new BadRequestResult();

            var applicationUser = userService.Get(authorId);

            if (applicationUser == null)
                return new NotFoundResult();

            int pageSize = 20;
            int pageNumber = page ?? 1;

            var posts = postService.GetPosts(searchString ?? string.Empty)
                .Where(post => post.Published && post.Creator == applicationUser);

            return new AuthorViewModel
            {
                Author = applicationUser,
                Posts = new StaticPagedList<Post>(posts.Skip((pageNumber - 1) * pageSize).Take(pageSize), pageNumber, pageSize, posts.Count()),
                SearchString = searchString,
                PageNumber = pageNumber
            };
        }
    }
}
