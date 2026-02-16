using Example.Project.Core.Data;
using Newtonsoft.Json;

namespace Example.Project.Core.Entities
{
    public class Post : IHasId, IHasTimestamp
    {
        [JsonProperty("id")]
        public string Id { get; init; } 
        [JsonProperty("userId")]
        public string UserId { get; set; } // Partition Key

        [JsonProperty("caption")]
        public string Caption { get; set; } 

        [JsonProperty("imageUrl")]
        public string ImageUrl { get; set; }

        [JsonProperty("commentCount")]
        public int CommentCount { get; set; } = 0;

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
