using System;

namespace YoudemyBackend.DTOs.YouTube
{
    public class YouTubeMetadataRequest
    {
        public string Url { get; set; } = string.Empty;
    }

    public class YouTubeMetadataResponse
    {
        public string VideoId { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string? ThumbnailUrl { get; set; }
        public string? ChannelName { get; set; }
        public int? DurationSeconds { get; set; }
    }
}
