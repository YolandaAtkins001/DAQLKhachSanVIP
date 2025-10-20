using System.Collections.Generic;
using QLKhachSanBus.DTOs;

namespace QLKhachSanBus.Services.Interfaces
{
    public interface IRoomService
    {
        IEnumerable<string> GetFloorNames();
        IEnumerable<RoomDto> GetRoomsByFloor(string floorNameOrAll);
        string GetRoomStatusBySoPhong(string soPhong);
    }
}
