using BlogSite.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogSite.Service.Interfaces
{
    public interface IPostService
    {
        Task<Post> Add(Post post);
        IEnumerable<Post> GetPosts(ApplicationUser applicationUser);
        Post GetPost(int postId);
        Task<Post> Update(Post post);
        IEnumerable<Post> GetPosts(string searchString);
    }
}
