using System.Text.RegularExpressions;
using Domain.DTOs;
using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class BookingController
{
    private readonly IBookingService _bookingService;

    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [HttpGet("company/{companyId}")]
    public async Task<List<Booking>> GetCompanyBookingsAsync(int companyId)
    {
        return await _bookingService.GetCompanyBookingsAsync(companyId);
    }

    [HttpPost]
    public async Task<bool> CreateBookingAsync(BookingDto dto)
    {
        return await _bookingService.CreateBookingAsync(dto);
    }

    [HttpPut("{id}/status")]
    public async Task<bool> UpdateBookingAsync(int id,Group group)
    {
        return await _bookingService.UpdateBookingAsync(id,group);
    }

    [HttpGet("daily")]
    public async Task<List<Booking>> GetBookingsByDateAsync(DateTime date)
    {
        return await _bookingService.GetBookingsByDateAsync(date);
    }

    [HttpGet("statistics")]
    public async Task<Statistics> GetStatisticsAsync()
    {
        return await _bookingService.GetStatisticsAsync();
    }
}