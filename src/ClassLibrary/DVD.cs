namespace VideoRentalLibrary;

public class DVD : Rentable
{
    internal override decimal LateFee { get; set; } = 0.99m;
    internal override decimal InitialFee { get; set; } = 5.99m;
    public DVD(string title, string genre) : base(title, genre)
    {
    }
}
