using System.Collections.Generic;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Layouts probed from the readers in the 4.3.2.15211 client.
    // M = GUID mask (bit order), 0-7 = GUID byte, I = 32 bit value, B = byte
    public static class Client15211SimpleHandler
    {
        private static readonly Dictionary<Opcode, string> Layouts = new Dictionary<Opcode, string>
        {
            { Opcode.SMSG_XP_GAIN_ABORTED, "M61750423 5 I 0 2 4 I 7 I 6 1 3" },
            { Opcode.SMSG_MOVE_SET_RUN_SPEED, "M40351726 2 7 4 I 0 5 3 6 I 1" },
            { Opcode.SMSG_MOVE_UNROOT, "M30245716 0 1 7 6 3 4 2 5 I" },
            { Opcode.SMSG_MOVE_SPLINE_DISABLE_GRAVITY, "M46572301 2 7 6 0 5 3 4 1" },
            { Opcode.SMSG_MOVE_SPLINE_SET_RUN_BACK_SPEED, "M23645170 2 1 I 7 5 0 4 3 6" },
            { Opcode.SMSG_AURA_POINTS_DEPLETED, "M02475631 0 B 2 1 7 4 B 6 5 3" },
            { Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED, "M20514376 5 7 3 1 4 6 2 0" },
            { Opcode.SMSG_MOVE_KNOCK_BACK, "M65237410 0 4 I 3 6 I I 1 I 7 5 2 I" },
            { Opcode.SMSG_MOVE_SPLINE_SET_WALK_BACK_SPEED, "M40235176 I 7 3 4 1 2 5 6 0" },
            { Opcode.SMSG_GUILD_REPUTATION_REACTION_CHANGED, "M17254063 7 5 1 6 4 2 3 0" },
            { Opcode.SMSG_MOVE_SPLINE_UNSET_HOVER, "M47621530 7 6 4 3 2 0 5 1" },
            { Opcode.SMSG_MOVE_SET_WALK_SPEED, "M65234017 I 4 5 1 6 0 3 7 I 2" },
            { Opcode.SMSG_MOVE_SPLINE_UNROOT, "M31245607 5 6 3 0 4 2 7 1" },
            { Opcode.SMSG_PLAY_SPELL_VISUAL_KIT, "M74362015 I I 7 1 5 4 6 I 2 0 3" },
            { Opcode.SMSG_MOVE_SET_RUN_BACK_SPEED, "I I M35610742 5 1 6 4 2 3 7 0" },
            { Opcode.SMSG_MOVE_SPLINE_SET_LAND_WALK, "M47623150 4 0 1 6 2 5 7 3" },
            { Opcode.SMSG_MOVE_SPLINE_SET_WATER_WALK, "M04317256 6 4 1 3 7 5 0 2" },
        };

        [Parser(Opcode.SMSG_XP_GAIN_ABORTED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SET_RUN_SPEED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_UNROOT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_DISABLE_GRAVITY, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_RUN_BACK_SPEED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_AURA_POINTS_DEPLETED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_BATTLEGROUND_PLAYER_JOINED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_KNOCK_BACK, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_WALK_BACK_SPEED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_GUILD_REPUTATION_REACTION_CHANGED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_UNSET_HOVER, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SET_WALK_SPEED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_UNROOT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_PLAY_SPELL_VISUAL_KIT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SET_RUN_BACK_SPEED, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_LAND_WALK, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_WATER_WALK, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleSimple(Packet packet)
        {
            var opcode = Opcodes.GetOpcode(packet.Opcode, Direction.ServerToClient);
            var isSpeed = opcode.ToString().EndsWith("_SPEED");
            var guid = new byte[8];
            var index = 0;

            foreach (var token in Layouts[opcode].Split(' '))
            {
                switch (token[0])
                {
                    case 'M':
                        for (var i = 1; i < token.Length; ++i)
                            guid[token[i] - '0'] = packet.ReadBit();
                        break;
                    case 'I':
                        if (isSpeed)
                            packet.ReadSingle("Speed");
                        else
                            packet.ReadInt32("Value", index++);
                        break;
                    case 'B':
                        packet.ReadByte("Byte", index++);
                        break;
                    default:
                        packet.ReadXORByte(guid, (byte)(token[0] - '0'));
                        break;
                }
            }

            packet.WriteGuid("GUID", guid);
        }
    }
}