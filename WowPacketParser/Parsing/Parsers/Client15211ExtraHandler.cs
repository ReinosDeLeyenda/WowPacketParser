using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Layouts taken from the 4.3.2.15211 client
    public static class Client15211ExtraHandler
    {
        [Parser(Opcode.CMSG_SET_PRIMARY_TALENT_TREE)]
        public static void HandleSetPrimaryTalentTree(Packet packet)
        {
            packet.ReadUInt32("Tree Index");
        }

        [Parser(Opcode.CMSG_SIGN_PETITION)]
        public static void HandleSignPetition(Packet packet)
        {
            packet.ReadGuid("Petition GUID");
            packet.ReadByte("Choice");
        }

        [Parser(Opcode.CMSG_OPENING_CINEMATIC)]
        public static void HandleOpeningCinematic(Packet packet)
        {
        }
    }
}