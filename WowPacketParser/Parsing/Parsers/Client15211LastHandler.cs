using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Layouts taken from the 4.3.2.15211 client
    public static class Client15211LastHandler
    {
        [Parser(Opcode.CMSG_CALENDAR_CONTEXT_EVENT_SIGNUP)]
        public static void HandleCalendarContextEventSignUp(Packet packet)
        {
            packet.ReadUInt64("Event ID");
            packet.ReadBool("Tentative");
        }

        [Parser(Opcode.CMSG_SET_PLAYER_DECLINED_NAMES)]
        public static void HandleSetPlayerDeclinedNames(Packet packet)
        {
            packet.ReadGuid("GUID");
            packet.ReadCString("Name");
            for (var i = 0; i < 5; ++i)
                packet.ReadCString("Declined Name", i);
        }
    }
}