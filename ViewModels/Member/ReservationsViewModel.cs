namespace library.ViewModels.Member
{
    public class ReservationViewModel
    {
        public int ReservationId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = "";
        public DateTime ReservedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public int? CopyId { get; set; }           
        public string Status { get; set; } = "";   
        public string StatusLabel { get; set; } = "";  
    }
}
