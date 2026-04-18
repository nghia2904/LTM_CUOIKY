namespace Shared.Protocol
{
    public enum MessageType
    {
        // Tu Client den Server
        Login,
        GetRooms,
        GetSlots,
        Book,
        Cancel,
        GetMyBookings,

        // Tu Server den Client
        LoginOk,
        LoginFail,
        RoomList,
        SlotList,
        BookOk,
        BookFail,
        CancelOk,
        CancelFail,
        MyBookings,
        Error
    }
}