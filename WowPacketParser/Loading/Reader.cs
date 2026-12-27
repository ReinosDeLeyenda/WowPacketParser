using System;
using System.Diagnostics;
using System.Text;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;

namespace WowPacketParser.Loading
{
    public class Reader
    {
        public string FileName { get; }
        public IPacketReader PacketReader { get; }

        public Reader(string fileName, SniffType type)
        {
            FileName = fileName;
            PacketReader = GetPacketReader(fileName, type);
        }

        private static IPacketReader GetPacketReader(string fileName, SniffType type)
        {
            switch (type)
            {
                case SniffType.Sqlite:
                    return new SqLitePacketReader(type, fileName, Encoding.ASCII);
                default: // .pkt
                    return new BinaryPacketReader(type, fileName, Encoding.ASCII);
            }
        }

        private int _packetNum;
        private int _count;

        private static bool UsesCompressionFlag =>
            ClientVersion.Build == ClientVersionBuild.V4_3_0_15005 ||
            ClientVersion.Build == ClientVersionBuild.V4_3_0a_15050;

        // 4.3.0 clients: opcode | 0x8000 = uint32 size + zlib chunk of a per-connection stream.
        // Must run while reading, because every chunk depends on the previous ones.
        private static Packet Decompress(Packet packet)
        {
            if (packet == null || !UsesCompressionFlag || packet.Direction != Direction.ServerToClient)
                return packet;

            if ((packet.Opcode & 0x8000) != 0 && packet.BaseStream.Length >= 4)
            {
                var size = packet.ReadInt32();
                if (size < 0 || size > 0x7FFFFF)
                {
                    packet.BaseStream.Position = 0;
                    return packet;
                }

                packet.Opcode &= 0x7FFF;
                packet = packet.Inflate(size);
            }

            if (packet.Opcode == Opcodes.GetOpcode(Opcode.SMSG_RESET_COMPRESSION_CONTEXT, Direction.ServerToClient))
                packet.ResetInflateStream();

            return packet;
        }

        public bool TryRead(out Packet packet)
        {
            try
            {
                packet = Decompress(PacketReader.Read(_packetNum++, FileName));
                if (packet == null)
                    return false; // continue
                
                // check for filters
                var opcodeName = Opcodes.GetOpcodeName(packet.Opcode, packet.Direction);

                var add = true;
                if (Settings.Filters.Length > 0)
                    add = opcodeName.MatchesFilters(Settings.Filters);
                // check for ignore filters
                if (add && Settings.IgnoreFilters.Length > 0)
                    add = !opcodeName.MatchesFilters(Settings.IgnoreFilters);

                if (add)
                {
                    if (Settings.FilterPacketsNum > 0 && _count++ == Settings.FilterPacketsNum)
                        return true; // break
                    return false; // continue
                }

                packet.ClosePacket();
                packet = null;
                return false;
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.Data);
                Trace.WriteLine(ex.GetType());
                Trace.WriteLine(ex.Message);
                Trace.WriteLine(ex.StackTrace);
            }

            packet = null;
            return false;
        }

        public static void Read(string fileName, SniffType type, Action<Tuple<Packet, long, long>> action)
        {
            var reader = GetPacketReader(fileName, type);

            try
            {
                int packetNum = 0, count = 0;
                while (reader.CanRead())
                {
                    var packet = Decompress(reader.Read(packetNum++, fileName));
                    if (packet == null)
                        continue;

                    // check for filters
                    var opcodeName = Opcodes.GetOpcodeName(packet.Opcode, packet.Direction);

                    var add = true;
                    if (Settings.Filters.Length > 0)
                        add = opcodeName.MatchesFilters(Settings.Filters);
                    // check for ignore filters
                    if (add && Settings.IgnoreFilters.Length > 0)
                        add = !opcodeName.MatchesFilters(Settings.IgnoreFilters);

                    if (add)
                    {
                        action(Tuple.Create(packet, reader.GetCurrentSize(), reader.GetTotalSize()));
                        if (Settings.FilterPacketsNum > 0 && count++ == Settings.FilterPacketsNum)
                            break;
                    }
                    else
                        packet.ClosePacket();
                }
            }
            catch (Exception ex)
            {
                Trace.WriteLine(ex.Data);
                Trace.WriteLine(ex.GetType());
                Trace.WriteLine(ex.Message);
                Trace.WriteLine(ex.StackTrace);
            }
            finally
            {
                reader.Dispose();
            }
        }
    }
}
