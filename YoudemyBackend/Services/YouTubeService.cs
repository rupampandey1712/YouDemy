using System;
using System.Net.Http.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using YoudemyBackend.DTOs.YouTube;

namespace YoudemyBackend.Services
{
    public class YouTubeService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _http;

        public YouTubeService(IConfiguration config, HttpClient http)
        {
            _config = config;
            _http = http;
        }

        public async Task<YouTubeMetadataResponse> GetMetadataAsync(YouTubeMetadataRequest req)
        {
            // Extract video id
            var match = Regex.Match(req.Url, @"(?:youtube\.com/(?:watch\?v=|embed/|shorts/)|youtu\.be/)([0-9A-Za-z_-]{11})", RegexOptions.IgnoreCase);
            var id = match.Success ? match.Groups[1].Value : string.Empty;
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ArgumentException("A valid YouTube URL is required.");
            }

            var res = new YouTubeMetadataResponse
            {
                VideoId = id,
                ThumbnailUrl = $"https://i.ytimg.com/vi/{id}/hqdefault.jpg"
            };

            var apiKey = _config["YouTube:ApiKey"];
            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                var url = $"https://www.googleapis.com/youtube/v3/videos?part=snippet,contentDetails&id={id}&key={apiKey}";
                var payload = await _http.GetFromJsonAsync<YouTubeApiVideosResponse>(url);
                var item = payload?.Items?.FirstOrDefault();
                if (item is not null)
                {
                    res.Title = item.Snippet?.Title;
                    res.ChannelName = item.Snippet?.ChannelTitle;
                    res.ThumbnailUrl = item.Snippet?.Thumbnails?.High?.Url ?? res.ThumbnailUrl;
                    res.DurationSeconds = ParseIsoDuration(item.ContentDetails?.Duration);
                }
            }

            return res;
        }

        private static int? ParseIsoDuration(string? iso)
        {
            if (string.IsNullOrWhiteSpace(iso)) return null;
            var match = Regex.Match(iso, @"PT(?:(\d+)H)?(?:(\d+)M)?(?:(\d+)S)?");
            if (!match.Success) return null;
            var hours = int.TryParse(match.Groups[1].Value, out var h) ? h : 0;
            var minutes = int.TryParse(match.Groups[2].Value, out var m) ? m : 0;
            var seconds = int.TryParse(match.Groups[3].Value, out var s) ? s : 0;
            return hours * 3600 + minutes * 60 + seconds;
        }

        private class YouTubeApiVideosResponse
        {
            public List<YouTubeApiItem> Items { get; set; } = new();
        }

        private class YouTubeApiItem
        {
            public YouTubeSnippet? Snippet { get; set; }
            public YouTubeContentDetails? ContentDetails { get; set; }
        }

        private class YouTubeSnippet
        {
            public string? Title { get; set; }
            public string? ChannelTitle { get; set; }
            public YouTubeThumbnails? Thumbnails { get; set; }
        }

        private class YouTubeContentDetails
        {
            public string? Duration { get; set; }
        }

        private class YouTubeThumbnails
        {
            public YouTubeThumbnail? High { get; set; }
        }

        private class YouTubeThumbnail
        {
            public string? Url { get; set; }
        }
    }
}
