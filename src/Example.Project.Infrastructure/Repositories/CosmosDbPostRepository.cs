using System.Net;
using Example.Project.Core.Data;
using Example.Project.Core.Entities;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;

namespace Example.Project.Infrastructure.Repositories
{
    public class CosmosDbPostRepository : IPostRepository
    {
        private readonly Container _postContainer;
        private readonly AsyncRetryPolicy _retryPolicy;
        private readonly ILogger<CosmosDbPostRepository> _logger;

        public CosmosDbPostRepository(CosmosClient cosmosClient, string databaseName, string containerName, ILogger<CosmosDbPostRepository> logger)
        {
            _logger = logger;
            _postContainer = cosmosClient.GetContainer(databaseName, containerName);

            _retryPolicy = Policy
                .Handle<Exception>() // Handle transient exceptions
                .WaitAndRetryAsync(3, retryAttempt
                    => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))); // 2, 4, 8 seconds
        }

        public async Task<Post> CreatePostAsync(Post post)
        {
            _logger.LogDebug("Creating a new post for UserId: {UserId}", post.UserId);

            var createdPost = await _retryPolicy.ExecuteAsync(() =>
                _postContainer.CreateItemAsync(post, new PartitionKey(post.UserId)));

            _logger.LogDebug("Post created successfully with Id: {PostId} for UserId: {UserId}", post.Id, post.UserId);

            return createdPost;
        }

        public async Task<Post?> GetPostAsync(string postId, string userId)
        {
            var post = await _retryPolicy.ExecuteAsync(async () =>
            {
                try
                {
                    var response = await _postContainer.ReadItemAsync<Post>(postId, new PartitionKey(userId));
                    return response.Resource;
                }
                catch (CosmosException ex) when (ex.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }
            });

            if (post == null)
            {
                _logger.LogDebug("No post found with Id: {PostId} for UserId: {UserId}", postId, userId);
            }
            else
            {
                _logger.LogDebug("Post retrieved successfully with Id: {PostId} for UserId: {UserId}", postId, userId);
            }

            return post;
        }

        public async Task<IEnumerable<Post>> GetAllPostsAsync()
        {
            _logger.LogDebug("Fetching all posts ordered by comment count");

            var query = new QueryDefinition("SELECT * FROM Posts p ORDER BY p.commentCount DESC");

            var posts = await _retryPolicy.ExecuteAsync(async () =>
            {
                var iterator = _postContainer.GetItemQueryIterator<Post>(query);
                var postsList = new List<Post>();

                while (iterator.HasMoreResults)
                {
                    var response = await iterator.ReadNextAsync();
                    postsList.AddRange(response);
                }

                return postsList;
            });

            _logger.LogDebug("Successfully fetched {PostCount} posts", posts.Count());

            return posts;
        }

        public async Task<bool> UpdatePostCommentCountAsync(string postId, string userId, int adjustment)
        {
            var result = await _retryPolicy.ExecuteAsync(async () =>
            {
                var post = await GetPostAsync(postId, userId);

                if (post == null)
                {
                    _logger.LogDebug("Post with Id: {PostId} for UserId: {UserId} not found, update aborted", postId, userId);
                    return false;
                }

                post.CommentCount += adjustment;

                await _postContainer.ReplaceItemAsync(post, post.Id, new PartitionKey(post.UserId));
                _logger.LogDebug("Comment count updated successfully for PostId: {PostId}, new count: {CommentCount}", post.Id, post.CommentCount);

                return true;
            });

            return result;
        }
    }
}