namespace AutoParking.Application.DTOs
{
    public class ExistingImageDto
    {
        public string Id { get; set; }
        public string Url { get; set; }
        public string Name { get; set; }
        public bool IsMain { get; set; }
        public int Order { get; set; }
    }
}