using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Layouts taken from the readers in the 4.3.2.15211 client
    public static class Client15211FixesHandler
    {
        [Parser(Opcode.SMSG_SET_PLAY_HOVER_ANIM, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandlePlayHoverAnim(Packet packet)
        {
            var guid = new byte[8];
            guid[7] = packet.ReadBit();
            guid[6] = packet.ReadBit();
            guid[4] = packet.ReadBit();
            packet.ReadBit("Play Hover Anim");
            guid[3] = packet.ReadBit();
            guid[2] = packet.ReadBit();
            guid[1] = packet.ReadBit();
            guid[0] = packet.ReadBit();
            guid[5] = packet.ReadBit();
            packet.ReadXORByte(guid, 5);
            packet.ReadXORByte(guid, 6);
            packet.ReadXORByte(guid, 7);
            packet.ReadXORByte(guid, 4);
            packet.ReadXORByte(guid, 3);
            packet.ReadXORByte(guid, 0);
            packet.ReadXORByte(guid, 1);
            packet.ReadXORByte(guid, 2);
            packet.WriteGuid("GUID", guid);
        }

        [Parser(Opcode.SMSG_MISSILE_CANCEL, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleMissileCancel(Packet packet)
        {
            var guid = new byte[8];
            packet.ReadBit("Cancel");
            guid[3] = packet.ReadBit();
            guid[2] = packet.ReadBit();
            guid[5] = packet.ReadBit();
            guid[6] = packet.ReadBit();
            guid[1] = packet.ReadBit();
            guid[0] = packet.ReadBit();
            guid[7] = packet.ReadBit();
            guid[4] = packet.ReadBit();
            packet.ReadXORByte(guid, 7);
            packet.ReadXORByte(guid, 4);
            packet.ReadXORByte(guid, 3);
            packet.ReadXORByte(guid, 6);
            packet.ReadXORByte(guid, 5);
            packet.ReadXORByte(guid, 0);
            packet.ReadXORByte(guid, 2);
            packet.ReadXORByte(guid, 1);
            packet.ReadUInt32<SpellId>("Spell ID");
            packet.WriteGuid("GUID", guid);
        }

        [Parser(Opcode.SMSG_UPDATE_CURRENCY, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleUpdateCurrency(Packet packet)
        {
            packet.ReadInt32("Currency ID");
            packet.ReadInt32("Total Count");
            packet.ReadBit("Print in log");
            var hasSeasonCount = packet.ReadBit();
            var hasWeekCount = packet.ReadBit();
            if (hasWeekCount)
                packet.ReadInt32("Week Count");
            if (hasSeasonCount)
                packet.ReadInt32("Season Total Earned");
        }

        [Parser(Opcode.SMSG_TRANSFER_PENDING, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleTransferPending(Packet packet)
        {
            packet.ReadInt32<MapId>("Map ID");
            var hasSpell = packet.ReadBit();
            var hasTransport = packet.ReadBit();
            if (hasTransport)
            {
                packet.ReadInt32("Transport Value 1");
                packet.ReadInt32("Transport Value 2");
            }
            if (hasSpell)
                packet.ReadUInt32("Unk int");
        }
    }
}