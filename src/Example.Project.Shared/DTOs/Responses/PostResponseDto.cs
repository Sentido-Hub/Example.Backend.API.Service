using Newtonsoft.Json;

namespace Example.Project.Shared.DTOs.Responses
{
    public class PostResponseDto
    {
        [JsonProperty("id")]
        public string Id { get; init; }

        [JsonProperty("userId")]
        public string UserId { get; init; }

        [JsonProperty("caption")]
        public string Caption { get; init; }

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; init; }
        
        [JsonProperty("commentCount")]
        public int CommentCount { get; init; }

        [JsonProperty("lastComments", NullValueHandling = NullValueHandling.Ignore)]
        public List<CommentResponseDto> LastComments { get; set; }
    }
}