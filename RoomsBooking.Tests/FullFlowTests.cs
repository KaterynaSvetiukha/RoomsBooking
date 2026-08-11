using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RoomsBooking.Requests;
using RoomsBooking.Responses;
using RoomsBooking.Responses.Analytics;
using Xunit;

namespace RoomsBooking.Tests;

public class FullFlowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public FullFlowTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CompleteSystemFlow_FullEndToEndTest_ShouldPassAllSteps()
    {
        var initialRooms = await _client.GetFromJsonAsync<List<RoomResponse>>("/api/rooms");
        Assert.NotNull(initialRooms);
        Assert.True(initialRooms.Count >= 3, "База повинна містити щонайменше 3 початкові зали (А, B, C)");

        var hallA = initialRooms.FirstOrDefault(r => r.Name == "Зал А");
        Assert.NotNull(hallA);
        Assert.Equal(50, hallA.Capacity);

        var createRoomReq = new CreateRoomRequest
        {
            Name = "Зал Executive",
            Capacity = 45,
            HourlyRate = 2500,
            Services =
            [
                new CreateServiceRequest { Name = "Проєктор 4K", Price = 600 },
                new CreateServiceRequest { Name = "Кава-брейк", Price = 1200 }
            ]
        };

        var createRoomResp = await _client.PostAsJsonAsync("/api/rooms", createRoomReq);
        Assert.Equal(HttpStatusCode.Created, createRoomResp.StatusCode);

        var createdRoom = await createRoomResp.Content.ReadFromJsonAsync<RoomResponse>();
        Assert.NotNull(createdRoom);
        Assert.Equal("Зал Executive", createdRoom.Name);
        Assert.Equal(2, createdRoom.Services.Count);

        var tomorrow = DateTime.UtcNow.Date.AddDays(1);
        var startSearch = tomorrow.AddHours(10);
        var endSearch = tomorrow.AddHours(14);

        var searchUrl = $"/api/rooms/available?start={startSearch:o}&end={endSearch:o}&minCapacity=40";
        var availableRooms = await _client.GetFromJsonAsync<List<RoomResponse>>(searchUrl);

        Assert.NotNull(availableRooms);
        Assert.Contains(availableRooms, r => r.Id == createdRoom.Id);

        var serviceIdToBook = createdRoom.Services.First(s => s.Name == "Проєктор 4K").Id;

        var createBookingReq = new CreateBookingRequest
        {
            RoomId = createdRoom.Id,
            StartTime = startSearch,
            EndTime = endSearch,
            ServiceIds = [serviceIdToBook]
        };

        var bookingResp = await _client.PostAsJsonAsync("/api/bookings", createBookingReq);
        Assert.Equal(HttpStatusCode.Created, bookingResp.StatusCode);

        var bookingData = await bookingResp.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.NotNull(bookingData);
        Assert.Equal(createdRoom.Id, bookingData.RoomId);
        Assert.Equal(4, bookingData.DurationHours);
        Assert.True(bookingData.TotalCost > 0);
        Assert.NotEmpty(bookingData.Breakdown);

        var conflictBookingReq = new CreateBookingRequest
        {
            RoomId = createdRoom.Id,
            StartTime = tomorrow.AddHours(11),
            EndTime = tomorrow.AddHours(13),
            ServiceIds = []
        };

        var conflictResp = await _client.PostAsJsonAsync("/api/bookings", conflictBookingReq);
        Assert.Equal(HttpStatusCode.Conflict, conflictResp.StatusCode);

        var cancelResp = await _client.PatchAsync($"/api/bookings/{bookingData.Id}/cancel", null);
        Assert.Equal(HttpStatusCode.OK, cancelResp.StatusCode);

        var cancelledBooking = await cancelResp.Content.ReadFromJsonAsync<BookingResponse>();
        Assert.NotNull(cancelledBooking);
        Assert.Equal(Models.BookingStatus.Cancelled, cancelledBooking.Status);

        var revenueUrl = $"/api/analytics/revenue?from={tomorrow:o}&to={tomorrow.AddDays(1):o}";
        var revenue = await _client.GetFromJsonAsync<RevenueResponse>(revenueUrl);
        Assert.NotNull(revenue);

        var statsUrl = $"/api/analytics/rooms?from={tomorrow:o}&to={tomorrow.AddDays(1):o}";
        var stats = await _client.GetFromJsonAsync<List<RoomStatsResponse>>(statsUrl);
        Assert.NotNull(stats);
        Assert.NotEmpty(stats);

        var peakHours = await _client.GetFromJsonAsync<PeakHoursResponse>("/api/analytics/peak-hours");
        Assert.NotNull(peakHours);
        Assert.NotEmpty(peakHours.Hours);
    }
}
