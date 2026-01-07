namespace BusinessCardAPI.Dto
{
    public class QRCodeDto
    {
        public string Id { get; set; }
        public string QRCodeImage { get; set; }
        public BusinessCardDto BusinessCard { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
