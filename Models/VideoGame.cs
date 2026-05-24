namespace GameLib.Models
{
    public class VideoGame
    {
        public string? Uuid { get; set; }
        public string Name { get; set; }
        public string Publisher { get; set; }
        public string Type { get; set; }
        public bool Completed { get; set; }
        public int CompletionRate { get; set; }
        public string ImageUrl { get; set; }

        public void Update(VideoGame update)
        {
            Name = update.Name;
            Publisher = update.Publisher;
            Type = update.Type;
            Completed = update.Completed;
            CompletionRate = update.CompletionRate;
            ImageUrl = update.ImageUrl;
        }
    }
}
