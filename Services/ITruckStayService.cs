namespace backend.Services
{
    public interface ITruckStayService
    {
        TruckStayResult Calculate(TruckStayDto dto);
    }
}
