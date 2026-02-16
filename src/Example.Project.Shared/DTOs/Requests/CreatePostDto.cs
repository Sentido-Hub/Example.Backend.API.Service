using Newtonsoft.Json;

namespace Example.Project.Shared.DTOs.Requests
{
    public class CreatePostDto
    {
        [JsonProperty("userId")]
        public string UserId { get; init; }
        
        [JsonProperty("caption")]
        public string Caption { get; init; }
        
        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }
    }
}