using System.Net;
using Example.Project.Core.Data;
using Example.Project.Core.Entities;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace Example.Project.Infrastructure.Repositories
{
    public class CosmosDbCommentRepository : ICommentRepository
    {
        private readonly Container _commentContainer;
        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly ILogger<CosmosDbCommentRepository> _logger;

        public CosmosDbCommentRepository(CosmosClient cosmosClient, string databaseName, string containerName, ILogger<CosmosDbCommentRepository> logger)
        {
            _logger = logger;
            _commentContainer = cosmosClient.GetContainer(databaseName, containerName);

            _retryPolicy = Policy
                .Handle<Exception>() // Handle transient exceptions
                .WaitAndRetryAsync(3, retryAttempt
                    => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))); // 2, 4, 8 seconds
        }

        public async Task<Comment> AddCommentAsync(Comment comment)
        {
            var addedComment = await _retryPolicy.ExecuteAsync(() =>
                _commentContainer.CreateItemAsync(comment, new PartitionKey(comment.PostId)));

            _logger.LogDebug("Successfully added comment for PostId: {PostId}", comment.PostId);

            return addedComment;
        }

        public async Task<bool> DeleteCommentAsync(Comment deleteComment)
        {
            return await _retryPolicy.ExecuteAsync(async () =>
            {
                try
                {
                    var response = await _commentContainer.ReadItemAsync<Comment>(deleteComment.Id, new PartitionKey(deleteComment.PostId));
                    var comment = response.Resource;

                    if (comment.UserId != deleteComment.UserId)
                    {
                        _logger.LogDebug("UserId mismatch for CommentId: {CommentId}, deletion not authorized", deleteComment.Id);
                        return false; // User is not authorized
                    }

                    await _commentContainer.DeleteItemAsync<Comment>(deleteComment.Id, new PartitionKey(deleteComment.PostId));
                    _logger.LogDebug("Successfully deleted comment with Id: {CommentId} for PostId: {PostId}", deleteComment.Id, deleteComment.PostId);
                    return true;
                }
                catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
                {
                    _logger.LogDebug("Comment with Id: {CommentId} not found for deletion in PostId: {PostId}", deleteComment.Id, deleteComment.PostId);
                    return false;
                }
            });
        }

        public async Task<IEnumerable<Comment>> GetCommentsForPostAsync(string postId, int commentCount)
        {
            var query = new QueryDefinition(
                    $"SELECT TOP {commentCount} * FROM Comments c WHERE c.postId = @postId ORDER BY c.createdAt DESC")
                .WithParameter("@postId", postId);

            var iterator = _commentContainer.GetItemQueryIterator<Comment>(query);
            var comments = new List<Comment>();

            await _retryPolicy.ExecuteAsync(async () =>
            {
                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    comments.AddRange(response);
                }
            });
            return comments;
        }
    }
}