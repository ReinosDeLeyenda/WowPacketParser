using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Layouts taken from the 4.3.2.15211 client
    public static class Client15211Handler
    {
        [Parser(Opcode.CMSG_CHAR_FACTION_CHANGE)]
        [Parser(Opcode.CMSG_CHAR_RACE_CHANGE)]
        public static void HandleCharRaceOrFactionChange(Packet packet)
        {
            packet.ReadGuid("GUID");
            packet.ReadCString("New Name");
            packet.ReadByteE<Gender>("Gender");
            packet.ReadByte("Skin");
            packet.ReadByte("Hair Color");
            packet.ReadByte("Hair Style");
            packet.ReadByte("Facial Hair");
            packet.ReadByte("Face");
            packet.ReadByteE<Race>("Race");
        }

        [Parser(Opcode.CMSG_CLEAR_CHANNEL_WATCH)]
        public static void HandleClearChannelWatch(Packet packet)
        {
        }

        [Parser(Opcode.CMSG_UNLEARN_SKILL)]
        public static void HandleUnlearnSkill(Packet packet)
        {
            packet.ReadUInt32("Skill ID");
        }
    }
}