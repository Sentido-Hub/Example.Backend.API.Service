using Newtonsoft.Json;

namespace Example.Project.Shared.DTOs.Responses
{
    public class ValidationResponseDto
    {
        [JsonProperty("errors")]
        public IList<string> Errors { get; set; } = new List<string>();
        
        [JsonProperty("warnings")]
        public IList<string> Warnings { get; set; } = new List<string>();
    }
}