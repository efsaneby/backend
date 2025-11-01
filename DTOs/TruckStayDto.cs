public class TruckStayDto
{
    // Kullanıcı ID'si (token'dan alınabilir ama DTO'da tutmak esneklik sağlar)
    public int UserId { get; set; }

    // Konaklamanın başlangıç tarihi ve saati
    public DateTime StayStart { get; set; }

    // Konaklamanın bitiş tarihi ve saati
    public DateTime StayEnd { get; set; }
}
