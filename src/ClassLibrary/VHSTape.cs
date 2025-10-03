namespace VideoRentalLibrary;

public class VHSTape : Rentable
{
    internal override decimal InitialFee { get; set; } = 2.99m;
    internal override decimal LateFee { get; set; } = 0.25m;

    public VHSTape(string title, string genre) : base(title, genre)
    {
    }
}
