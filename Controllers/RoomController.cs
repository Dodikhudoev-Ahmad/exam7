using Domain.Models;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]s")]
public class RoomController
{
    private readonly IRoomService _roomService;

    public RoomController(IRoomService roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<List<Room>> GetAllAsync()
    {
        return await _roomService.GetRoomsAsync();
    }

    [HttpGet("{id}")]
    public async Task<Room> GetByIdAsync(int id)
    {
        return await _roomService.GetRoomByIdAsync(id);
    }

    [HttpPost]
    public async Task<bool> CreateAsync(Room room)
    {
        return await _roomService.CreateRoomAsync(room);
    }

    [HttpPut("{id}")]
    public async Task<bool> UpdateAsync(int id, Room room)
    {
        return await _roomService.UpdateRoomAsync(id, room);
    }

    [HttpDelete("{id}")]
    public async Task<bool> DeleteAsync(int id)
    {
        return await _roomService.DeleteRoomAsync(id);
    }
}