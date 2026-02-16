using Newtonsoft.Json;

namespace Example.Project.Shared.DTOs.Responses
{
    public class CommentResponseDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("postId")]
        public string PostId { get; set; }

        [JsonProperty("text")]
        public string Text { get; init; }

        [JsonProperty("userId")]
        public string UserId { get; init; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; init; }

        [JsonProperty("warnings", NullValueHandling = NullValueHandling.Ignore)]
        public IList<string>? Warnings { get; set; }
    }
}