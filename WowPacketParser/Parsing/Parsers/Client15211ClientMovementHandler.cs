using System.Collections.Generic;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Field order extracted from the writers in the 4.3.2.15211 client.
    // b/n = presence bit (normal/inverted), x = GUID byte, f = float, u = uint32,
    // c = byte, F = movement flags, E = extra flags, ?a,b = only if a and b are present
    public static class Client15211ClientMovementHandler
    {
        private static readonly Dictionary<Opcode, string> Layouts = new Dictionary<Opcode, string>
        {
            { Opcode.CMSG_MOVE_HEARTBEAT, "f24 f28 f2c b16 b12 n20 b11 b74 b17 b15 n30 n90 b10 n70 b95 b38 n1c b13 b94 b14 n18 b43?38 b60?38 b44?38 b41?38 b68?38 b42?38 b40?38 b45?38 b46?38 b47?38 E1c?1c F18?18 b80?74 x14?14 x16?16 x13?13 x15?15 x12?12 x11?11 x17?17 x10?10 x43?38,43 x41?38,41 f48?38 x42?38,42 x44?38,44 u6c?38,68 x47?38,47 x40?38,40 u5c?38 x46?38,46 u64?38,60 f4c?38 f50?38 x45?38,45 f54?38 c58?38 f8c?74,80 f88?74,80 f84?74,80 u78?74 f7c?74 u20?20 f70?70 f90?90 f30?30" },
            { Opcode.CMSG_MOVE_SET_FACING, "f2c f28 f24 b14 b95 b17 b12 b15 b74 b11 b38 n1c b16 n18 n30 b94 b10 n90 n20 n70 b13 F18?18 b47?38 b45?38 b68?38 b40?38 b60?38 b46?38 b44?38 b41?38 b43?38 b42?38 E1c?1c b80?74 x15?15 x10?10 x12?12 x17?17 x16?16 x14?14 x13?13 x11?11 u20?20 x41?38,41 f50?38 x45?38,45 c58?38 u64?38,60 x47?38,47 x44?38,44 f54?38 x42?38,42 f4c?38 x46?38,46 x40?38,40 f48?38 u6c?38,68 u5c?38 x43?38,43 f8c?74,80 f84?74,80 f88?74,80 u78?74 f7c?74 f30?30 f90?90 f70?70" },
            { Opcode.CMSG_MOVE_START_FORWARD, "f28 f2c f24 b10 b17 n1c b12 n20 n90 b13 b16 b14 n30 b94 b38 b15 b74 b95 n18 b11 n70 b41?38 b45?38 b68?38 b47?38 b42?38 b44?38 b60?38 b40?38 b43?38 b46?38 F18?18 E1c?1c b80?74 x15?15 x11?11 x14?14 x16?16 x10?10 x13?13 x12?12 x17?17 f8c?74,80 f84?74,80 f88?74,80 f7c?74 u78?74 u64?38,60 x45?38,45 x43?38,43 f48?38 x44?38,44 u6c?38,68 u5c?38 x47?38,47 x46?38,46 x41?38,41 x40?38,40 c58?38 f50?38 x42?38,42 f54?38 f4c?38 f90?90 f70?70 f30?30 u20?20" },
            { Opcode.CMSG_MOVE_START_BACKWARD, "f24 f2c f28 b17 b38 n1c n20 n30 b74 b11 n18 b15 n90 b14 b12 b16 n70 b13 b95 b10 b94 b80?74 b47?38 b41?38 b68?38 b42?38 b46?38 b44?38 b40?38 b43?38 b60?38 b45?38 F18?18 E1c?1c x13?13 x12?12 x15?15 x16?16 x11?11 x14?14 x17?17 x10?10 f48?38 u5c?38 x46?38,46 x43?38,43 c58?38 u6c?38,68 f4c?38 u64?38,60 x44?38,44 x45?38,45 f54?38 x40?38,40 x47?38,47 x41?38,41 f50?38 x42?38,42 f84?74,80 f8c?74,80 f88?74,80 u78?74 f7c?74 f70?70 f30?30 u20?20 f90?90" },
            { Opcode.CMSG_MOVE_STOP, "f24 f28 f2c b12 b94 b10 b95 b15 b14 b16 b17 n1c b38 n70 n18 n20 b74 n30 b13 b11 n90 b43?38 b41?38 b42?38 b47?38 b68?38 b40?38 b60?38 b44?38 b45?38 b46?38 F18?18 b80?74 E1c?1c x14?14 x12?12 x13?13 x16?16 x11?11 x10?10 x17?17 x15?15 f50?38 f54?38 x44?38,44 u5c?38 x46?38,46 x43?38,43 x40?38,40 u6c?38,68 u64?38,60 x45?38,45 x41?38,41 c58?38 x42?38,42 f48?38 x47?38,47 f4c?38 f30?30 f90?90 f8c?74,80 f88?74,80 f84?74,80 f7c?74 u78?74 u20?20 f70?70" },
            { Opcode.CMSG_MOVE_START_STRAFE_LEFT, "f24 f2c f28 b94 b74 n18 n1c b95 b10 b11 n70 b15 b14 n20 b13 n90 n30 b16 b38 b12 b17 b40?38 b68?38 b44?38 b46?38 b45?38 b41?38 b43?38 b42?38 b47?38 b60?38 b80?74 F18?18 E1c?1c x15?15 x12?12 x13?13 x11?11 x16?16 x14?14 x10?10 x17?17 x40?38,40 f48?38 x41?38,41 f54?38 x44?38,44 x47?38,47 f50?38 u64?38,60 x45?38,45 u5c?38 f4c?38 c58?38 x42?38,42 u6c?38,68 x46?38,46 x43?38,43 f7c?74 f84?74,80 f8c?74,80 f88?74,80 u78?74 f70?70 f90?90 u20?20 f30?30" },
            { Opcode.CMSG_MOVE_START_STRAFE_RIGHT, "f24 f2c f28 n30 b94 n70 b14 b11 n90 b13 n18 b15 b38 b74 b17 b10 b16 b12 n1c b95 n20 b47?38 b43?38 b40?38 b46?38 b68?38 b41?38 b44?38 b45?38 b42?38 b60?38 b80?74 E1c?1c F18?18 x16?16 x17?17 x13?13 x11?11 x14?14 x15?15 x10?10 x12?12 f48?38 u6c?38,68 x42?38,42 f50?38 c58?38 x41?38,41 x43?38,43 f4c?38 u64?38,60 x46?38,46 x44?38,44 x47?38,47 x40?38,40 f54?38 u5c?38 x45?38,45 f84?74,80 f8c?74,80 f88?74,80 f7c?74 u78?74 f90?90 f30?30 u20?20 f70?70" },
            { Opcode.CMSG_MOVE_STOP_STRAFE, "f2c f24 f28 b14 b10 n30 b74 b17 n90 b12 n18 b16 b15 b38 b95 n20 n70 b94 b13 n1c b11 b80?74 b44?38 b45?38 b46?38 b47?38 b68?38 b40?38 b42?38 b43?38 b60?38 b41?38 F18?18 E1c?1c x15?15 x12?12 x13?13 x10?10 x14?14 x16?16 x11?11 x17?17 f70?70 c58?38 x44?38,44 x47?38,47 f48?38 x43?38,43 f4c?38 u5c?38 x42?38,42 u6c?38,68 f50?38 x46?38,46 x45?38,45 x40?38,40 u64?38,60 x41?38,41 f54?38 u20?20 f7c?74 f88?74,80 f8c?74,80 f84?74,80 u78?74 f90?90 f30?30" },
            { Opcode.CMSG_MOVE_START_TURN_LEFT, "f24 f28 f2c b12 n90 b16 n30 b17 b94 b38 b10 b15 b95 n18 n20 n70 n1c b14 b13 b11 b74 b60?38 b41?38 b40?38 b46?38 b43?38 b68?38 b42?38 b45?38 b44?38 b47?38 b80?74 F18?18 E1c?1c x16?16 x14?14 x11?11 x12?12 x10?10 x17?17 x13?13 x15?15 u5c?38 f4c?38 c58?38 x45?38,45 u64?38,60 f50?38 x40?38,40 x44?38,44 f54?38 x43?38,43 x47?38,47 x42?38,42 x46?38,46 f48?38 x41?38,41 u6c?38,68 f7c?74 f84?74,80 f88?74,80 f8c?74,80 u78?74 f90?90 u20?20 f30?30 f70?70" },
            { Opcode.CMSG_MOVE_START_TURN_RIGHT, "f24 f28 f2c b38 b17 b95 n90 b12 n30 b14 n18 n20 n70 b94 n1c b74 b13 b15 b10 b11 b16 b45?38 b46?38 b43?38 b47?38 b42?38 b60?38 b68?38 b44?38 b41?38 b40?38 E1c?1c b80?74 F18?18 x14?14 x15?15 x10?10 x16?16 x17?17 x12?12 x13?13 x11?11 f30?30 u5c?38 u6c?38,68 f4c?38 u64?38,60 f54?38 f50?38 x44?38,44 x45?38,45 x46?38,46 c58?38 x42?38,42 x43?38,43 x40?38,40 x41?38,41 x47?38,47 f48?38 u20?20 f8c?74,80 f88?74,80 f84?74,80 f7c?74 u78?74 f70?70 f90?90" },
            { Opcode.CMSG_MOVE_STOP_TURN, "f2c f24 f28 n70 n30 b12 n20 b14 b10 n18 b11 b74 b15 b38 b95 n1c b16 b94 n90 b13 b17 F18?18 b60?38 b68?38 b42?38 b47?38 b46?38 b45?38 b43?38 b40?38 b41?38 b44?38 E1c?1c b80?74 x16?16 x13?13 x17?17 x11?11 x12?12 x15?15 x10?10 x14?14 f54?38 u5c?38 u64?38,60 u6c?38,68 x40?38,40 x41?38,41 f50?38 f48?38 x47?38,47 x45?38,45 x43?38,43 x46?38,46 f4c?38 x44?38,44 c58?38 x42?38,42 f84?74,80 f88?74,80 f8c?74,80 u78?74 f7c?74 u20?20 f30?30 f90?90 f70?70" },
            { Opcode.CMSG_MOVE_JUMP, "f28 f2c f24 n30 b94 n90 b38 b74 b14 b16 n20 b11 b17 b12 n70 b10 b95 n1c n18 b13 b15 b43?38 b46?38 b45?38 b68?38 b60?38 b44?38 b40?38 b41?38 b47?38 b42?38 F18?18 b80?74 E1c?1c x15?15 x12?12 x13?13 x10?10 x17?17 x14?14 x16?16 x11?11 x42?38,42 x40?38,40 f4c?38 c58?38 x45?38,45 u5c?38 f54?38 x46?38,46 u6c?38,68 x47?38,47 x43?38,43 x44?38,44 u64?38,60 f48?38 f50?38 x41?38,41 f7c?74 u78?74 f84?74,80 f88?74,80 f8c?74,80 u20?20 f30?30 f70?70 f90?90" },
            { Opcode.CMSG_MOVE_FALL_LAND, "f24 f28 f2c b10 b16 n20 b95 b15 b17 b94 b11 b38 b14 n30 n18 b13 n90 b12 n1c b74 n70 b42?38 b60?38 b45?38 b43?38 b44?38 b68?38 b40?38 b47?38 b41?38 b46?38 E1c?1c b80?74 F18?18 x13?13 x12?12 x17?17 x10?10 x15?15 x16?16 x14?14 x11?11 x46?38,46 f50?38 u6c?38,68 u5c?38 c58?38 x43?38,43 x45?38,45 x40?38,40 x47?38,47 x41?38,41 u64?38,60 f54?38 x44?38,44 x42?38,42 f4c?38 f48?38 f88?74,80 f8c?74,80 f84?74,80 u78?74 f7c?74 f30?30 f70?70 f90?90 u20?20" },
            { Opcode.CMSG_MOVE_SET_WALK_MODE, "f24 f2c f28 n1c b15 n70 b94 b17 b10 b16 b12 b14 n90 b38 n20 b11 b13 n18 n30 b95 b74 b46?38 b40?38 b47?38 b68?38 b60?38 b43?38 b45?38 b42?38 b44?38 b41?38 F18?18 E1c?1c b80?74 x15?15 x17?17 x14?14 x16?16 x13?13 x11?11 x12?12 x10?10 c58?38 f4c?38 x47?38,47 x42?38,42 x41?38,41 f48?38 x40?38,40 u6c?38,68 x44?38,44 f50?38 u5c?38 x45?38,45 f54?38 u64?38,60 x43?38,43 x46?38,46 f70?70 u78?74 f84?74,80 f8c?74,80 f88?74,80 f7c?74 u20?20 f90?90 f30?30" },
            { Opcode.CMSG_MOVE_SET_RUN_MODE, "f28 f2c f24 b10 b38 b11 b16 b13 b15 n20 b14 b17 n90 b74 n70 n18 b95 b94 b12 n1c n30 E1c?1c b60?38 b40?38 b42?38 b68?38 b43?38 b41?38 b44?38 b46?38 b45?38 b47?38 b80?74 F18?18 x10?10 x17?17 x13?13 x11?11 x16?16 x14?14 x15?15 x12?12 x43?38,43 x47?38,47 x41?38,41 x46?38,46 u64?38,60 x40?38,40 u6c?38,68 u5c?38 f50?38 x44?38,44 f48?38 c58?38 f54?38 x42?38,42 x45?38,45 f4c?38 f7c?74 f84?74,80 f8c?74,80 f88?74,80 u78?74 f30?30 u20?20 f90?90 f70?70" },
        };

        private static readonly Dictionary<int, string> Names = new Dictionary<int, string>
        {
            { 0x20, "Time" }, { 0x58, "Transport Seat" }, { 0x5c, "Transport Time" },
            { 0x64, "Transport Time 2" }, { 0x6c, "Transport Time 3" }, { 0x70, "Pitch" },
            { 0x78, "Fall Time" }, { 0x7c, "Jump Vertical Speed" }, { 0x84, "Jump Cos Angle" },
            { 0x88, "Jump Sin Angle" }, { 0x8c, "Jump XY Speed" }, { 0x90, "Spline Elevation" }
        };

        [Parser(Opcode.CMSG_MOVE_HEARTBEAT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_SET_FACING, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_START_FORWARD, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_START_BACKWARD, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_STOP, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_START_STRAFE_LEFT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_START_STRAFE_RIGHT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_STOP_STRAFE, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_START_TURN_LEFT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_START_TURN_RIGHT, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_STOP_TURN, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_JUMP, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_FALL_LAND, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_SET_WALK_MODE, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        [Parser(Opcode.CMSG_MOVE_SET_RUN_MODE, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleClientMovement(Packet packet)
        {
            var opcode = Opcodes.GetOpcode(packet.Opcode, Direction.ClientToServer);
            var present = new HashSet<int>();
            var guid = new byte[8];
            var transport = new byte[8];
            var pos = new Vector4();
            var transportPos = new Vector4();

            foreach (var token in Layouts[opcode].Split(' '))
            {
                var parts = token.Split('?');
                if (parts.Length > 1)
                {
                    var skip = false;
                    foreach (var condition in parts[1].Split(','))
                        skip |= !present.Contains(System.Convert.ToInt32(condition, 16));
                    if (skip)
                        continue;
                }

                var kind = parts[0][0];
                var field = System.Convert.ToInt32(parts[0].Substring(1), 16);
                switch (kind)
                {
                    case 'b':
                    case 'n':
                        bool bit = packet.ReadBit();
                        if (bit == (kind == 'b'))
                            present.Add(field);
                        else
                            present.Remove(field);
                        if (field >= 0x10 && field < 0x18)
                            guid[field - 0x10] = (byte)(bit ? 1 : 0);
                        else if (field >= 0x40 && field < 0x48)
                            transport[field - 0x40] = (byte)(bit ? 1 : 0);
                        break;
                    case 'F':
                        packet.ReadBitsE<Enums.v4.MovementFlag>("Movement Flags", 30);
                        break;
                    case 'E':
                        packet.ReadBitsE<Enums.v4.MovementFlag2>("Extra Movement Flags", 12);
                        break;
                    case 'x':
                        if (field < 0x40)
                            packet.ReadXORByte(guid, (byte)(field - 0x10));
                        else
                            packet.ReadXORByte(transport, (byte)(field - 0x40));
                        break;
                    case 'c':
                        packet.ReadSByte(Names[field]);
                        break;
                    case 'u':
                        packet.ReadUInt32(Names[field]);
                        break;
                    case 'f':
                        switch (field)
                        {
                            case 0x24: pos.X = packet.ReadSingle(); break;
                            case 0x28: pos.Y = packet.ReadSingle(); break;
                            case 0x2c: pos.Z = packet.ReadSingle(); break;
                            case 0x30: pos.O = packet.ReadSingle(); break;
                            case 0x48: transportPos.X = packet.ReadSingle(); break;
                            case 0x4c: transportPos.Y = packet.ReadSingle(); break;
                            case 0x50: transportPos.Z = packet.ReadSingle(); break;
                            case 0x54: transportPos.O = packet.ReadSingle(); break;
                            default: packet.ReadSingle(Names[field]); break;
                        }
                        break;
                }
            }

            packet.WriteGuid("GUID", guid);
            packet.AddValue("Position", pos);
            if (present.Contains(0x38))
            {
                packet.WriteGuid("Transport GUID", transport);
                packet.AddValue("Transport Position", transportPos);
            }
        }
    }
}