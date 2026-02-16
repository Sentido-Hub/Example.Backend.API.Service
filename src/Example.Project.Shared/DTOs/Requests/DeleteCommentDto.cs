using Newtonsoft.Json;

namespace Example.Project.Shared.DTOs.Requests
{
    public class DeleteCommentDto
    {
        [JsonProperty("postId")]
        public string PostId { get; set; }
        [JsonProperty("commentId")]
        public string CommentId { get; set; }
        [JsonProperty("userId")]
        public string UserId { get; init; }
        [JsonProperty("postUserId")]
        public string PostUserId { get; init; }
    }
}