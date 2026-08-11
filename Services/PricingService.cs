using RoomsBooking.Models;
using RoomsBooking.Responses;

namespace RoomsBooking.Services;

public class PricingService
{
    private static readonly List<(string Name, TimeOnly Start, TimeOnly End, decimal Multiplier)> PriceZones =
    [
        ("Ранкова знижка (10%)",   new TimeOnly(6, 0),  new TimeOnly(9, 0),  0.90m),
        ("Стандартний тариф",      new TimeOnly(9, 0),  new TimeOnly(12, 0), 1.00m),
        ("Пікове навантаження (15%)", new TimeOnly(12, 0), new TimeOnly(14, 0), 1.15m),
        ("Стандартний тариф",      new TimeOnly(14, 0), new TimeOnly(18, 0), 1.00m),
        ("Вечірня знижка (20%)",   new TimeOnly(18, 0), new TimeOnly(23, 0), 0.80m),
    ];

    public (decimal RoomCost, decimal ServicesCost, decimal TotalCost, List<PriceBreakdownItem> Breakdown)
        Calculate(Room room, DateTime startTime, DateTime endTime, List<Service> selectedServices)
    {
        var breakdown = new List<PriceBreakdownItem>();
        decimal roomCost = 0;

        var currentDay = startTime.Date;
        var lastDay = endTime.Date;

        while (currentDay <= lastDay)
        {
            var dayStart = currentDay == startTime.Date ? startTime : currentDay;
            var dayEnd = currentDay == lastDay ? endTime : currentDay.AddDays(1);

            foreach (var zone in PriceZones)
            {
                var zoneStart = currentDay.Add(zone.Start.ToTimeSpan());
                var zoneEnd = currentDay.Add(zone.End.ToTimeSpan());

                var overlap = GetOverlap(zoneStart, zoneEnd, dayStart, dayEnd);
                if (overlap is null) continue;

                var (from, to) = overlap.Value;
                var hours = (decimal)(to - from).TotalHours;
                var cost = hours * room.HourlyRate * zone.Multiplier;
                roomCost += cost;

                breakdown.Add(new PriceBreakdownItem
                {
                    Zone = zone.Name,
                    From = from,
                    To = to,
                    Hours = (double)hours,
                    Rate = room.HourlyRate,
                    Multiplier = zone.Multiplier,
                    Cost = Math.Round(cost, 2)
                });
            }

            currentDay = currentDay.AddDays(1);
        }

        decimal servicesCost = selectedServices.Sum(s => s.Price);
        decimal totalCost = roomCost + servicesCost;

        return (Math.Round(roomCost, 2), Math.Round(servicesCost, 2), Math.Round(totalCost, 2), breakdown);
    }

    private static (DateTime From, DateTime To)? GetOverlap(DateTime s1, DateTime e1, DateTime s2, DateTime e2)
    {
        var start = s1 > s2 ? s1 : s2;
        var end = e1 < e2 ? e1 : e2;
        return start < end ? (start, end) : null;
    }
}
