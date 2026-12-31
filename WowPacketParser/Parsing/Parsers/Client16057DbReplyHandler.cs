using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    public static class Client16057DbReplyHandler
    {
        [Parser(Opcode.SMSG_DB_REPLY, ClientVersionBuild.V5_0_5_16048, ClientVersionBuild.V5_1_0_16309)]
        public static void HandleDBReply(Packet packet)
        {
            var size = packet.ReadInt32("Size");
            if (size > 0)
                packet.ReadBytes("Data", size);
            packet.ReadTime("Hotfix date");
            packet.ReadUInt32("Type");
            packet.ReadInt32("Entry");
        }
    }
}