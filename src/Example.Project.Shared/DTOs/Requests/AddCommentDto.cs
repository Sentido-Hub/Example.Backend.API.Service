using Newtonsoft.Json;

namespace Example.Project.Shared.DTOs.Requests
{
    public class AddCommentDto
    {
        [JsonProperty("postId")]
        public string PostId { get; set; }
        
        [JsonProperty("text")]
        public string Text { get; init; }
        
        [JsonProperty("postUserId")]
        public string PostUserId { get; init; }
        
        [JsonProperty("userId")]
        public string UserId { get; init; }
    }
}