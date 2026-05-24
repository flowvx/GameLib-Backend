namespace GameLib.Models
{
    public class GamingDevice
    {
        public string? Uuid { get; set; }
        public string Name { get; set; }
        public string Constructor { get; set; }
        public double PowerTFlops { get; set; }
        public int ReleaseYear { get; set; }
        public string ImgUrl { get; set; }
        public string Description { get; set; }

        public void Update(GamingDevice update)
        {
            Name = update.Name;
            Constructor = update.Constructor;
            PowerTFlops = update.PowerTFlops;
            ReleaseYear = update.ReleaseYear;
            ImgUrl = update.ImgUrl;
            Description = update.Description;
        }
    }
}
