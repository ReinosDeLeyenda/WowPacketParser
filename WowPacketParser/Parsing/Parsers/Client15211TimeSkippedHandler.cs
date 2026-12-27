using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Bit and byte order taken from the 4.3.2.15211 client
    public static class Client15211TimeSkippedHandler
    {
        [Parser(Opcode.MSG_MOVE_TIME_SKIPPED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleMoveTimeSkipped(Packet packet)
        {
            var guid = new byte[8];
            guid[2] = packet.ReadBit();
            guid[3] = packet.ReadBit();
            guid[7] = packet.ReadBit();
            guid[4] = packet.ReadBit();
            guid[0] = packet.ReadBit();
            guid[1] = packet.ReadBit();
            guid[5] = packet.ReadBit();
            guid[6] = packet.ReadBit();
            packet.ParseBitStream(guid, 6, 5, 0, 7, 1, 2, 4, 3);
            packet.ReadUInt32("Time");
            packet.WriteGuid("GUID", guid);
        }
    }
}