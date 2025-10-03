namespace VideoRentalLibrary;

public class VideoGame : Rentable
{
    internal override decimal InitialFee { get; set; } = 9.99m;
    internal override decimal LateFee { get; set; } = 0.75m;
    public VideoGame(string title, string genre) : base(title, genre)
    {
    }
}
