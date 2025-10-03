namespace VideoRentalLibrary;
using System;

public static class RentalExtensions
{
    public static Rentable Rent(this Rentable rentable)
    {
        rentable.Quantity--;
        if (rentable.Quantity < 0)
        {
            throw new Exception("Sorry. We're out of stock right now.");
        }
        rentable.RentalDate = new DateOnly();
        rentable.ReturnDate = new DateOnly().AddDays(14);

        return rentable;
    }

    public static decimal ReturnAndCalculateFee(this Rentable rentable, DateOnly dateReturned)
    {
        rentable.Quantity++;
        int numberOfDaysLate = dateReturned.Day - rentable.ReturnDate.Day;
        decimal additionalLateFee = 0;

        if (numberOfDaysLate > 0)
        {
            additionalLateFee = rentable.LateFee * numberOfDaysLate;
        }
        decimal totalFee = additionalLateFee + rentable.InitialFee;

        return totalFee;
    }
}