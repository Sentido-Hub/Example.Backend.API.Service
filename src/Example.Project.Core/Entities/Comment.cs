using Example.Project.Core.Data;
using Newtonsoft.Json;

namespace Example.Project.Core.Entities
{
    public class Comment : IHasId, IHasTimestamp
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("postId")]
        public string PostId { get; set; } //partition key

        [JsonProperty("text")]
        public string Text { get; set; }

        [JsonProperty("userId")]
        public string UserId { get; set; }

        [JsonProperty("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
