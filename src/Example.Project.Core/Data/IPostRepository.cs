using Example.Project.Core.Entities;

namespace Example.Project.Core.Data
{
     public interface IPostRepository
     {
         Task<Post> CreatePostAsync(Post post);
         Task<Post?> GetPostAsync(string postId, string userId);
         Task<IEnumerable<Post>> GetAllPostsAsync();
         Task<bool> UpdatePostCommentCountAsync(string postId, string userId, int adjustment);
     }
}
