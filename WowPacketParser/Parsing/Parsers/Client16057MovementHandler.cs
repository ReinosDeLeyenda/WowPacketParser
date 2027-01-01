using System.Collections.Generic;
using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Field order extracted from the reader in the 5.0.5.16057 client.
    public static class Client16057MovementHandler
    {
        // b/n = presence bit (normal/inverted), F = movement flags, E = extra flags, N = count,
        // x = GUID byte, f = float, u = uint32, c = byte, L = list, ?a,b = only if a and b are present
        private const string Layout =
            "b94 b14 n20 b95 n90 n18 n30 b12 n70 b13 b11 F18?18 b15 b38 b41?38 b43?38 b40?38 b60?38 b44?38 b47?38 b45?38 b68?38 b46?38 b42?38 n1c na8 b10 E1c?1c b74 b80?74 bac N98 b17 b16 x46?38,46 x41?38,41 f54?38 x47?38,47 u5c?38 x42?38,42 x43?38,43 f48?38 x40?38,40 u6c?38,68 x44?38,44 f4c?38 f50?38 x45?38,45 c58?38 u64?38,60 f90?90 ua8?a8 f88?74,80 f8c?74,80 f84?74,80 u78?74 f7c?74 x13?13 x14?14 x12?12 u20?20 x17?17 f30?30 f28 x11?11 f70?70 L98 f24 x10?10 f2c x16?16 x15?15";

        private static readonly Dictionary<int, string> Names = new Dictionary<int, string>
        {
            { 0x20, "Time" }, { 0x58, "Transport Seat" }, { 0x5c, "Transport Time" },
            { 0x64, "Transport Time 2" }, { 0x6c, "Transport Time 3" }, { 0x70, "Pitch" },
            { 0x78, "Fall Time" }, { 0x7c, "Jump Vertical Speed" }, { 0x84, "Jump Cos Angle" },
            { 0x88, "Jump Sin Angle" }, { 0x8c, "Jump XY Speed" }, { 0x90, "Spline Elevation" }
        };

        private static string Name(int field)
        {
            string name;
            return Names.TryGetValue(field, out name) ? name : "Value " + field.ToString("X");
        }

        [Parser(Opcode.SMSG_MOVE_UPDATE, ClientVersionBuild.V5_0_5_16048, ClientVersionBuild.V5_1_0_16309)]
        public static void HandleMoveUpdate(Packet packet)
        {
            var present = new HashSet<int>();
            var guid = new byte[8];
            var transport = new byte[8];
            var pos = new Vector4();
            var transportPos = new Vector4();
            var count = 0;

            foreach (var token in Layout.Split(' '))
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
                        packet.ReadBitsE<Enums.v4.MovementFlag2>("Extra Movement Flags", 13);
                        break;
                    case 'N':
                        count = (int)packet.ReadBits("Count", 24);
                        break;
                    case 'L':
                        for (var i = 0; i < count; ++i)
                            packet.ReadUInt32("List Value", i);
                        break;
                    case 'x':
                        if (!present.Contains(field))
                            break;
                        if (field < 0x40)
                            packet.ReadXORByte(guid, (byte)(field - 0x10));
                        else
                            packet.ReadXORByte(transport, (byte)(field - 0x40));
                        break;
                    case 'c':
                        packet.ReadSByte(Name(field));
                        break;
                    case 'u':
                        packet.ReadUInt32(Name(field));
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
                            default: packet.ReadSingle(Name(field)); break;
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