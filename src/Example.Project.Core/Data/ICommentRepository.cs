using Example.Project.Core.Entities;

namespace Example.Project.Core.Data
{
     public interface ICommentRepository
     {
         Task<Comment> AddCommentAsync(Comment comment);
         Task<bool> DeleteCommentAsync(Comment comment);
         Task<IEnumerable<Comment>> GetCommentsForPostAsync(string postId, int commentCount);
     }
}
