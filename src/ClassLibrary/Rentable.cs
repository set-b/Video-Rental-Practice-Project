namespace VideoRentalLibrary;
using System;

public abstract class Rentable
{
    protected string ProductName { get; set; } = string.Empty;
    internal DateOnly RentalDate { get; set; }
    internal DateOnly ReturnDate { get; set; }
    internal virtual decimal InitialFee { get; set; }
    internal virtual decimal LateFee { get; set; }
    protected string Genre { get; set; } = string.Empty;
    internal int Quantity { get; set; } = 1;

    protected Rentable(string title, string genre)
    {
        ProductName = title;
        Genre = genre;
    }
}
