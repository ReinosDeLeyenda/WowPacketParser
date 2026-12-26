using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Bit and byte order taken from the 4.3.2.15211 client
    public static class Client15211MovementHandler
    {
        [Parser(Opcode.SMSG_MOVE_UPDATE, ClientVersionBuild.V4_3_2_15211, ClientVersionBuild.V4_3_3_15354)]
        public static void HandleMoveUpdate(Packet packet)
        {
            var guid = new byte[8];
            var transport = new byte[8];
            var pos = new Vector4();
            var transportPos = new Vector4();
            var hasTime2 = false;
            var hasTime3 = false;
            var hasFallDirection = false;

            var hasTransport = packet.ReadBit("Has Transport");
            if (hasTransport)
            {
                transport[1] = packet.ReadBit();
                transport[3] = packet.ReadBit();
                transport[7] = packet.ReadBit();
                hasTime2 = packet.ReadBit("Has Transport Time 2");
                transport[4] = packet.ReadBit();
                transport[2] = packet.ReadBit();
                transport[6] = packet.ReadBit();
                hasTime3 = packet.ReadBit("Has Transport Time 3");
                transport[0] = packet.ReadBit();
                transport[5] = packet.ReadBit();
            }

            guid[1] = packet.ReadBit();
            var hasPitch = !packet.ReadBit();
            var hasFlags2 = !packet.ReadBit();
            guid[4] = packet.ReadBit();
            guid[5] = packet.ReadBit();
            guid[7] = packet.ReadBit();
            var hasFallData = packet.ReadBit("Has Fall Data");
            if (hasFallData)
                hasFallDirection = packet.ReadBit("Has Fall Direction");
            guid[3] = packet.ReadBit();
            packet.ReadBit("Unk Bit 1");

            if (hasFlags2)
                packet.ReadBitsE<Enums.v4.MovementFlag2>("Extra Movement Flags", 12);

            var hasTime = !packet.ReadBit();
            var hasSplineElevation = !packet.ReadBit();
            if (!packet.ReadBit())
                packet.ReadBitsE<Enums.v4.MovementFlag>("Movement Flags", 30);

            guid[0] = packet.ReadBit();
            guid[2] = packet.ReadBit();
            var hasOrientation = !packet.ReadBit();
            guid[6] = packet.ReadBit();
            packet.ReadBit("Unk Bit 2");

            if (hasFallData)
            {
                if (hasFallDirection)
                {
                    packet.ReadSingle("Jump Sin Angle");
                    packet.ReadSingle("Jump XY Speed");
                    packet.ReadSingle("Jump Cos Angle");
                }
                packet.ReadSingle("Jump Vertical Speed");
                packet.ReadUInt32("Fall Time");
            }

            pos.Z = packet.ReadSingle();
            packet.ReadXORByte(guid, 7);
            pos.X = packet.ReadSingle();

            if (hasTransport)
            {
                transportPos.Y = packet.ReadSingle();
                packet.ReadXORByte(transport, 2);
                packet.ReadXORByte(transport, 3);
                packet.ReadUInt32("Transport Time");
                packet.ReadXORByte(transport, 1);
                packet.ReadXORByte(transport, 5);
                transportPos.O = packet.ReadSingle();
                packet.ReadXORByte(transport, 7);
                packet.ReadXORByte(transport, 0);
                packet.ReadSByte("Transport Seat");
                packet.ReadXORByte(transport, 4);
                if (hasTime2)
                    packet.ReadUInt32("Transport Time 2");
                if (hasTime3)
                    packet.ReadUInt32("Transport Time 3");
                transportPos.Z = packet.ReadSingle();
                packet.ReadXORByte(transport, 6);
                transportPos.X = packet.ReadSingle();
            }

            packet.ReadXORByte(guid, 4);
            if (hasTime)
                packet.ReadUInt32("Time");
            pos.Y = packet.ReadSingle();
            packet.ReadXORByte(guid, 3);
            packet.ReadXORByte(guid, 0);
            packet.ReadXORByte(guid, 6);
            packet.ReadXORByte(guid, 1);
            if (hasOrientation)
                pos.O = packet.ReadSingle();
            packet.ReadXORByte(guid, 5);
            packet.ReadXORByte(guid, 2);
            if (hasSplineElevation)
                packet.ReadSingle("Spline Elevation");
            if (hasPitch)
                packet.ReadSingle("Pitch");

            packet.WriteGuid("GUID", guid);
            packet.AddValue("Position", pos);
            if (hasTransport)
            {
                packet.WriteGuid("Transport GUID", transport);
                packet.AddValue("Transport Position", transportPos);
            }
        }
    }
}