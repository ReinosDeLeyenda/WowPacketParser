using System.Collections.Generic;
using WowPacketParser.Enums;
using WowPacketParser.Enums.Version;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    // Layouts extracted from the 4.3.0.15005 / 15050 client.
    public static class Client15005MovementHandler
    {
        // b/n = presence bit (normal/inverted), x = GUID byte, f = float, u = uint32,
        // c = byte, F = movement flags, E = extra flags, ?a,b = only if a and b are present
        private static readonly Dictionary<Opcode, string> Movement = new Dictionary<Opcode, string>
        {
            { Opcode.CMSG_FORCE_MOVE_ROOT_ACK, "f2c f24 f28 u98 b12 n20 n70 b11 n90 b17 b13 b38 n18 b74 b15 b14 b16 b94 n1c n30 b10 b40?38 b46?38 b47?38 b60?38 b42?38 b44?38 b41?38 b45?38 b68?38 b43?38 b80?74 F18?18 E1c?1c x15?15 x13?13 x17?17 x10?10 x12?12 x11?11 x14?14 x16?16 x40?38,40 c58?38 x45?38,45 x44?38,44 f50?38 u6c?38,68 x47?38,47 x41?38,41 u5c?38 f4c?38 x46?38,46 f48?38 x42?38,42 x43?38,43 u64?38,60 f54?38 f84?74,80 f8c?74,80 f88?74,80 u78?74 f7c?74 f70?70 f30?30 f90?90 u20?20" },
            { Opcode.CMSG_FORCE_RUN_SPEED_CHANGE_ACK, "f2c f28 fa0 u98 f24 b38 b74 n20 n90 b13 n70 b10 n30 n1c b11 b17 b16 b14 b15 b12 n18 b94 b68?38 b40?38 b60?38 b42?38 b43?38 b41?38 b45?38 b44?38 b46?38 b47?38 F18?18 b80?74 E1c?1c x16?16 x17?17 x11?11 x15?15 x14?14 x12?12 x13?13 x10?10 u20?20 c58?38 x44?38,44 x43?38,43 x46?38,46 x41?38,41 f48?38 f4c?38 f54?38 f50?38 x45?38,45 x47?38,47 u6c?38,68 u64?38,60 x40?38,40 x42?38,42 u5c?38 f90?90 f70?70 f8c?74,80 f84?74,80 f88?74,80 u78?74 f7c?74 f30?30" },
            { Opcode.CMSG_MOVE_FALL_RESET, "f2c f24 f28 n20 b17 n70 b11 b10 b15 n1c b14 b38 b74 b94 n18 b16 b12 n90 b13 n30 F18?18 b45?38 b40?38 b43?38 b42?38 b44?38 b60?38 b41?38 b46?38 b68?38 b47?38 b80?74 E1c?1c x10?10 x16?16 x12?12 x15?15 x11?11 x17?17 x14?14 x13?13 u78?74 f8c?74,80 f84?74,80 f88?74,80 f7c?74 u6c?38,68 x46?38,46 x43?38,43 x45?38,45 f50?38 f4c?38 x41?38,41 x44?38,44 x40?38,40 c58?38 u64?38,60 f48?38 x42?38,42 u5c?38 f54?38 x47?38,47 f90?90 u20?20 f70?70 f30?30" },
            { Opcode.CMSG_MOVE_KNOCK_BACK_ACK, "f24 f2c f28 u98 b12 b38 b15 b13 n70 b11 n18 b14 n30 b94 n1c b74 n20 b16 n90 b10 b17 b41?38 b60?38 b46?38 b43?38 b45?38 b40?38 b44?38 b47?38 b42?38 b68?38 E1c?1c b80?74 F18?18 x11?11 x15?15 x10?10 x12?12 x16?16 x14?14 x17?17 x13?13 f4c?38 f48?38 x44?38,44 u6c?38,68 x40?38,40 x43?38,43 x47?38,47 u64?38,60 c58?38 x46?38,46 x41?38,41 u5c?38 x45?38,45 x42?38,42 f50?38 f54?38 u20?20 u78?74 f84?74,80 f8c?74,80 f88?74,80 f7c?74 f90?90 f70?70 f30?30" },
            { Opcode.CMSG_MOVE_NOT_ACTIVE_MOVER, "f28 f2c f24 n1c b38 b13 b74 n18 b15 b14 n20 b11 b16 b94 b10 n70 b17 n90 n30 b12 F18?18 b47?38 b42?38 b43?38 b68?38 b46?38 b41?38 b44?38 b45?38 b40?38 b60?38 b80?74 E1c?1c x10?10 x13?13 x12?12 x11?11 x15?15 x17?17 x16?16 x14?14 x45?38,45 u5c?38 x42?38,42 f4c?38 x40?38,40 x44?38,44 f54?38 c58?38 x47?38,47 f50?38 u64?38,60 x46?38,46 x41?38,41 u6c?38,68 f48?38 x43?38,43 f30?30 u20?20 f8c?74,80 f88?74,80 f84?74,80 u78?74 f7c?74 f70?70 f90?90" },
            { Opcode.CMSG_MOVE_SET_CAN_FLY_ACK, "u98 f28 f2c f24 b10 b94 b15 b12 b11 b13 n90 b16 n18 b38 b74 b14 n1c n70 n20 b17 n30 b80?74 E1c?1c F18?18 b45?38 b47?38 b42?38 b68?38 b43?38 b44?38 b46?38 b41?38 b40?38 b60?38 x14?14 x10?10 x16?16 x15?15 x12?12 x13?13 x17?17 x11?11 f84?74,80 f88?74,80 f8c?74,80 f7c?74 u78?74 f4c?38 u6c?38,68 x42?38,42 x41?38,41 x44?38,44 f48?38 f50?38 x43?38,43 x47?38,47 u5c?38 x40?38,40 u64?38,60 x45?38,45 x46?38,46 c58?38 f54?38 f30?30 u20?20 f90?90 f70?70" },
            { Opcode.CMSG_MOVE_SET_FLY, "f28 f2c f24 b15 n20 b74 b13 b38 b16 n18 n30 b10 b11 n90 b14 b94 b12 n1c b17 n70 b46?38 b44?38 b42?38 b68?38 b60?38 b47?38 b40?38 b43?38 b45?38 b41?38 E1c?1c b80?74 F18?18 x14?14 x12?12 x15?15 x13?13 x16?16 x11?11 x10?10 x17?17 u5c?38 u6c?38,68 x40?38,40 c58?38 x47?38,47 x42?38,42 x41?38,41 f50?38 f54?38 x43?38,43 x45?38,45 x44?38,44 f4c?38 u64?38,60 f48?38 x46?38,46 f90?90 u20?20 f84?74,80 f8c?74,80 f88?74,80 f7c?74 u78?74 f30?30 f70?70" },
            { Opcode.CMSG_MOVE_WATER_WALK_ACK, "f28 f2c u98 f24 n90 b10 b16 b15 n70 b17 b11 b38 b94 b13 b12 n1c b14 n20 b74 n30 n18 b68?38 b40?38 b43?38 b60?38 b47?38 b45?38 b41?38 b42?38 b46?38 b44?38 E1c?1c b80?74 F18?18 x10?10 x11?11 x17?17 x14?14 x15?15 x12?12 x16?16 x13?13 f8c?74,80 f88?74,80 f84?74,80 u78?74 f7c?74 x43?38,43 x46?38,46 x41?38,41 u6c?38,68 x45?38,45 x47?38,47 f4c?38 f54?38 c58?38 u5c?38 x40?38,40 x42?38,42 f48?38 u64?38,60 x44?38,44 f50?38 f30?30 f90?90 u20?20 f70?70" },
            { Opcode.MSG_MOVE_FALL_LAND, "f24 f2c f28 b17 b16 n30 b74 n1c b14 b10 b15 n70 n20 b11 n90 n18 b12 b13 b94 b38?38 b46?38 b43?38 b47?38 b41?38 b60?38 b68?38 b44?38 b45?38 b42?38 b40?38 b80?74 E1c?1c F18?18 x11?11 x10?10 x17?17 x14?14 x12?12 x13?13 x15?15 x16?16 u78?74 f84?74,80 f8c?74,80 f88?74,80 f7c?74 f4c?38 c58?38 u6c?38,68 x46?38,46 x45?38,45 x42?38,42 u64?38,60 f54?38 x41?38,41 x44?38,44 u5c?38 f48?38 x40?38,40 x47?38,47 f50?38 x43?38,43 u20?20 f30?30 f70?70 f90?90" },
            { Opcode.MSG_MOVE_HEARTBEAT, "f28 f24 f2c n70 b14 b15 b10 n30 b17 b11 n1c b94 b74 b16 b12 n18 b38 n20 n90 b13 b44?38 b40?38 b45?38 b60?38 b46?38 b47?38 b42?38 b43?38 b41?38 b68?38 E1c?1c b80?74 F18?18 x11?11 x16?16 x13?13 x10?10 x17?17 x12?12 x14?14 x15?15 f84?74,80 f8c?74,80 f88?74,80 f7c?74 u78?74 u5c?38 f50?38 x43?38,43 x41?38,41 u64?38,60 x40?38,40 x47?38,47 c58?38 f4c?38 f54?38 f48?38 x42?38,42 x44?38,44 u6c?38,68 x45?38,45 x46?38,46 u20?20 f70?70 f30?30 f90?90" },
            { Opcode.MSG_MOVE_JUMP, "f2c f28 f24 n70 b94 b11 b13 b14 n30 n18 b12 b10 n90 b16 b74 b17 n1c b15 n20 b38 b44?38 b40?38 b60?38 b46?38 b43?38 b47?38 b68?38 b45?38 b41?38 b42?38 F18?18 b80?74 E1c?1c x16?16 x10?10 x12?12 x13?13 x17?17 x14?14 x15?15 x11?11 f54?38 x44?38,44 u6c?38,68 x46?38,46 c58?38 f48?38 x40?38,40 x43?38,43 x42?38,42 x47?38,47 x45?38,45 x41?38,41 u5c?38 f50?38 f4c?38 u64?38,60 f8c?74,80 f84?74,80 f88?74,80 u78?74 f7c?74 f30?30 f70?70 u20?20 f90?90" },
            { Opcode.MSG_MOVE_SET_FACING, "f24 f28 f2c b17 b14 n90 n18 b10 b12 b74 b94 b38 b11 b16 n30 b15 b13 n70 n20 n1c b41?38 b46?38 b40?38 b42?38 b44?38 b60?38 b43?38 b45?38 b68?38 b47?38 b80?74 F18?18 E1c?1c x11?11 x10?10 x17?17 x16?16 x14?14 x15?15 x13?13 x12?12 x45?38,45 x40?38,40 c58?38 f54?38 f48?38 x42?38,42 u6c?38,68 x43?38,43 x44?38,44 x41?38,41 x47?38,47 u5c?38 u64?38,60 f4c?38 x46?38,46 f50?38 f70?70 f30?30 f8c?74,80 f84?74,80 f88?74,80 f7c?74 u78?74 f90?90 u20?20" },
            { Opcode.MSG_MOVE_START_ASCEND, "f2c f28 f24 n70 b74 n30 n20 b13 b94 b15 b17 b12 b38 b10 n18 b16 b11 n90 n1c b14 b68?38 b43?38 b40?38 b46?38 b44?38 b60?38 b41?38 b45?38 b47?38 b42?38 b80?74 F18?18 E1c?1c x10?10 x13?13 x15?15 x17?17 x14?14 x16?16 x12?12 x11?11 f50?38 x42?38,42 x41?38,41 x40?38,40 x43?38,43 u64?38,60 x46?38,46 x45?38,45 u6c?38,68 x44?38,44 f4c?38 u5c?38 f48?38 c58?38 f54?38 x47?38,47 f88?74,80 f8c?74,80 f84?74,80 u78?74 f7c?74 f90?90 u20?20 f30?30 f70?70" },
            { Opcode.MSG_MOVE_START_BACKWARD, "f24 f2c f28 n90 b10 b12 b94 b13 b17 n18 b74 b15 n70 b14 n1c b16 n20 b38 n30 b11 b68?38 b41?38 b47?38 b40?38 b60?38 b46?38 b45?38 b43?38 b42?38 b44?38 b80?74 E1c?1c F18?18 x16?16 x12?12 x17?17 x10?10 x13?13 x14?14 x15?15 x11?11 f88?74,80 f84?74,80 f8c?74,80 f7c?74 u78?74 f54?38 x41?38,41 x40?38,40 f48?38 f4c?38 u64?38,60 x43?38,43 x47?38,47 x45?38,45 x44?38,44 f50?38 u5c?38 x42?38,42 c58?38 u6c?38,68 x46?38,46 f90?90 u20?20 f70?70 f30?30" },
            { Opcode.MSG_MOVE_START_DESCEND, "f28 f2c f24 b11 b15 b14 n70 b38 b17 n1c n18 b12 n20 n30 b74 n90 b94 b13 b10 b16 E1c?1c b43?38 b44?38 b41?38 b45?38 b60?38 b46?38 b42?38 b47?38 b68?38 b40?38 F18?18 b80?74 x11?11 x14?14 x15?15 x16?16 x10?10 x17?17 x13?13 x12?12 c58?38 x44?38,44 x46?38,46 f4c?38 x47?38,47 x42?38,42 x40?38,40 u64?38,60 u6c?38,68 f48?38 u5c?38 f54?38 f50?38 x43?38,43 x45?38,45 x41?38,41 f70?70 u78?74 f7c?74 f84?74,80 f88?74,80 f8c?74,80 f30?30 f90?90 u20?20" },
            { Opcode.MSG_MOVE_START_FORWARD, "f28 f24 f2c b12 b10 b13 n30 b94 b14 b17 n20 n90 n70 b74 b16 n18 b15 b11 b38 n1c E1c?1c b40?38 b41?38 b68?38 b44?38 b47?38 b46?38 b42?38 b43?38 b60?38 b45?38 F18?18 b80?74 x11?11 x10?10 x15?15 x16?16 x12?12 x14?14 x13?13 x17?17 f4c?38 u6c?38,68 f50?38 x47?38,47 u64?38,60 x41?38,41 x45?38,45 f54?38 x43?38,43 c58?38 x46?38,46 x42?38,42 x44?38,44 f48?38 u5c?38 x40?38,40 f84?74,80 f8c?74,80 f88?74,80 f7c?74 u78?74 u20?20 f70?70 f30?30 f90?90" },
            { Opcode.MSG_MOVE_START_PITCH_UP, "f2c f28 f24 n90 b10 b16 b74 b15 b17 b11 b38 n18 n1c b12 b94 n70 b13 b14 n30 n20 b44?38 b47?38 b60?38 b43?38 b45?38 b42?38 b46?38 b41?38 b40?38 b68?38 F18?18 b80?74 E1c?1c x10?10 x17?17 x16?16 x15?15 x12?12 x11?11 x13?13 x14?14 f88?74,80 f8c?74,80 f84?74,80 f7c?74 u78?74 f4c?38 x42?38,42 u6c?38,68 f50?38 x47?38,47 u64?38,60 f48?38 x46?38,46 x43?38,43 x45?38,45 u5c?38 c58?38 x40?38,40 f54?38 x41?38,41 x44?38,44 f30?30 f70?70 f90?90 u20?20" },
            { Opcode.MSG_MOVE_START_STRAFE_LEFT, "f24 f2c f28 b11 b10 n1c n30 b16 n70 b38 b15 b12 b74 b17 n90 b94 n18 b13 n20 b14 b42?38 b41?38 b45?38 b43?38 b60?38 b47?38 b44?38 b68?38 b46?38 b40?38 E1c?1c b80?74 F18?18 x15?15 x10?10 x11?11 x12?12 x16?16 x14?14 x17?17 x13?13 x42?38,42 x46?38,46 f54?38 f48?38 u6c?38,68 x45?38,45 f50?38 f4c?38 x41?38,41 u64?38,60 x47?38,47 x43?38,43 u5c?38 c58?38 x44?38,44 x40?38,40 u78?74 f8c?74,80 f88?74,80 f84?74,80 f7c?74 f30?30 u20?20 f90?90 f70?70" },
            { Opcode.MSG_MOVE_START_STRAFE_RIGHT, "f24 f2c f28 b10 n30 n1c n90 b13 b15 n70 n20 b11 b94 n18 b12 b38 b14 b74 b16 b17 b46?38 b68?38 b41?38 b44?38 b42?38 b60?38 b43?38 b40?38 b45?38 b47?38 b80?74 F18?18 E1c?1c x13?13 x16?16 x15?15 x14?14 x11?11 x12?12 x17?17 x10?10 x46?38,46 f4c?38 x41?38,41 x45?38,45 x42?38,42 f54?38 x44?38,44 x40?38,40 f50?38 u6c?38,68 u5c?38 x43?38,43 u64?38,60 f48?38 x47?38,47 c58?38 f90?90 f84?74,80 f88?74,80 f8c?74,80 u78?74 f7c?74 f30?30 u20?20 f70?70" },
            { Opcode.MSG_MOVE_START_SWIM, "f28 f2c f24 b12 b15 b10 n20 b94 n70 b38 n30 n18 b11 b74 b13 n90 b14 b17 n1c b16 F18?18 b43?38 b45?38 b41?38 b40?38 b68?38 b47?38 b46?38 b42?38 b60?38 b44?38 E1c?1c b80?74 x14?14 x13?13 x10?10 x11?11 x16?16 x17?17 x12?12 x15?15 f90?90 u6c?38,68 f54?38 u64?38,60 x40?38,40 x44?38,44 x43?38,43 f50?38 u5c?38 x42?38,42 c58?38 x41?38,41 f48?38 f4c?38 x47?38,47 x46?38,46 x45?38,45 f88?74,80 f84?74,80 f8c?74,80 u78?74 f7c?74 u20?20 f70?70 f30?30" },
            { Opcode.MSG_MOVE_START_TURN_LEFT, "f28 f2c f24 b13 n1c b38 n30 b16 b14 b74 n18 n20 b11 b94 b17 b10 n70 n90 b15 b12 b44?38 b40?38 b46?38 b41?38 b45?38 b42?38 b43?38 b60?38 b68?38 b47?38 E1c?1c F18?18 b80?74 x11?11 x10?10 x15?15 x17?17 x14?14 x13?13 x16?16 x12?12 u78?74 f88?74,80 f84?74,80 f8c?74,80 f7c?74 f70?70 f4c?38 u5c?38 c58?38 x42?38,42 x43?38,43 x41?38,41 f50?38 u6c?38,68 x47?38,47 f48?38 f54?38 x45?38,45 x46?38,46 u64?38,60 x40?38,40 x44?38,44 u20?20 f90?90 f30?30" },
            { Opcode.MSG_MOVE_START_TURN_RIGHT, "f2c f28 f24 b14 n1c b10 b38 n18 b11 b94 n70 n30 b16 b12 b15 b74 b17 n20 b13 n90 F18?18 b41?38 b45?38 b43?38 b40?38 b60?38 b42?38 b47?38 b46?38 b68?38 b44?38 b80?74 E1c?1c x17?17 x14?14 x13?13 x11?11 x15?15 x10?10 x16?16 x12?12 x46?38,46 x44?38,44 f54?38 f4c?38 c58?38 x40?38,40 x41?38,41 x42?38,42 f50?38 x43?38,43 u64?38,60 u6c?38,68 u5c?38 x45?38,45 f48?38 x47?38,47 f90?90 u78?74 f7c?74 f84?74,80 f88?74,80 f8c?74,80 u20?20 f30?30 f70?70" },
            { Opcode.MSG_MOVE_STOP, "f24 f2c f28 b14 n30 n90 b74 b94 b16 n18 b13 b10 n1c n70 b38 b15 b17 n20 b12 b11 b44?38 b47?38 b42?38 b68?38 b60?38 b43?38 b41?38 b46?38 b45?38 b40?38 E1c?1c b80?74 F18?18 x13?13 x12?12 x11?11 x10?10 x17?17 x15?15 x16?16 x14?14 f54?38 x45?38,45 u64?38,60 x47?38,47 f4c?38 x43?38,43 x46?38,46 x40?38,40 c58?38 u5c?38 x41?38,41 x44?38,44 u6c?38,68 x42?38,42 f50?38 f48?38 f8c?74,80 f84?74,80 f88?74,80 f7c?74 u78?74 f90?90 f30?30 f70?70 u20?20" },
            { Opcode.MSG_MOVE_STOP_ASCEND, "f24 f2c f28 b10 b38 b13 b74 b14 b15 b17 n1c n18 n30 b12 b16 n90 n20 n70 b94 b11 b80?74 b45?38 b47?38 b68?38 b60?38 b40?38 b42?38 b43?38 b46?38 b44?38 b41?38 F18?18 E1c?1c x14?14 x11?11 x13?13 x16?16 x17?17 x12?12 x10?10 x15?15 x45?38,45 f48?38 x40?38,40 u6c?38,68 x41?38,41 u64?38,60 f54?38 c58?38 x44?38,44 x46?38,46 x47?38,47 u5c?38 x43?38,43 x42?38,42 f4c?38 f50?38 f7c?74 f88?74,80 f84?74,80 f8c?74,80 u78?74 f70?70 u20?20 f90?90 f30?30" },
            { Opcode.MSG_MOVE_STOP_PITCH, "f2c f28 f24 b16 b13 b11 n1c n20 b17 n70 b74 b12 n90 b94 b10 n18 b14 b15 b38 n30 b41?38 b46?38 b40?38 b45?38 b44?38 b42?38 b43?38 b68?38 b47?38 b60?38 E1c?1c b80?74 F18?18 x12?12 x17?17 x11?11 x13?13 x15?15 x10?10 x16?16 x14?14 f54?38 c58?38 x42?38,42 u5c?38 x46?38,46 x44?38,44 u64?38,60 x40?38,40 x45?38,45 x41?38,41 f50?38 f4c?38 x43?38,43 f48?38 x47?38,47 u6c?38,68 u78?74 f8c?74,80 f88?74,80 f84?74,80 f7c?74 u20?20 f30?30 f90?90 f70?70" },
            { Opcode.MSG_MOVE_STOP_STRAFE, "f24 f28 f2c n70 b11 n1c b15 n90 b74 n20 b17 b10 b16 n18 b38 b12 b94 b13 n30 b14 F18?18 b43?38 b45?38 b42?38 b40?38 b41?38 b47?38 b60?38 b46?38 b44?38 b68?38 E1c?1c b80?74 x15?15 x12?12 x14?14 x10?10 x16?16 x17?17 x11?11 x13?13 c58?38 x45?38,45 x40?38,40 x44?38,44 x46?38,46 x47?38,47 x42?38,42 f48?38 f50?38 u6c?38,68 x41?38,41 u64?38,60 f4c?38 f54?38 u5c?38 x43?38,43 f30?30 f88?74,80 f84?74,80 f8c?74,80 f7c?74 u78?74 f90?90 f70?70 u20?20" },
            { Opcode.MSG_MOVE_STOP_SWIM, "f24 f28 f2c b16 n20 n30 b74 b17 b12 b15 b13 b14 n70 n18 b38 b10 b94 n90 n1c b11 b80?74 b40?38 b41?38 b60?38 b46?38 b47?38 b43?38 b45?38 b68?38 b42?38 b44?38 E1c?1c F18?18 x16?16 x13?13 x11?11 x12?12 x17?17 x14?14 x15?15 x10?10 f90?90 u64?38,60 x44?38,44 x47?38,47 f50?38 x42?38,42 u5c?38 f48?38 x43?38,43 x45?38,45 x40?38,40 x46?38,46 f4c?38 f54?38 c58?38 u6c?38,68 x41?38,41 f88?74,80 f8c?74,80 f84?74,80 f7c?74 u78?74 f30?30 f70?70 u20?20" },
            { Opcode.MSG_MOVE_STOP_TURN, "f2c f24 f28 b38 n30 n90 b74 b11 n1c b12 b13 b16 b94 b14 b10 n18 n20 b15 b17 n70 b42?38 b44?38 b43?38 b60?38 b45?38 b41?38 b47?38 b68?38 b46?38 b40?38 b80?74 E1c?1c F18?18 x17?17 x16?16 x13?13 x11?11 x12?12 x15?15 x14?14 x10?10 f70?70 f84?74,80 f88?74,80 f8c?74,80 f7c?74 u78?74 u20?20 f4c?38 f50?38 x46?38,46 x45?38,45 x42?38,42 f54?38 x44?38,44 u5c?38 x47?38,47 f48?38 x40?38,40 u6c?38,68 u64?38,60 x43?38,43 c58?38 x41?38,41 f30?30 f90?90" },
            { Opcode.SMSG_MOVE_UPDATE, "n1c b38 b43?38 b41?38 b45?38 b60?38 b46?38 b42?38 b47?38 b40?38 b44?38 b68?38 b12 n70 b15 b74 n18 b16 n20 b14 F18?18 b17 E1c?1c n30 b11 b80?74 b13 n90 b10 b94 u78?74 f88?74,80 f84?74,80 f8c?74,80 f7c?74 x11?11 x44?38,44 u6c?38,68 c58?38 u5c?38 x41?38,41 x45?38,45 f54?38 u64?38,60 x40?38,40 f50?38 x47?38,47 f48?38 x42?38,42 x46?38,46 x43?38,43 f4c?38 x14?14 x12?12 u20?20 f30?30 x16?16 x10?10 f90?90 f28 x13?13 f2c x17?17 f24 x15?15 f70?70" },
        };

        // M = GUID mask (bit order), 0-7 = GUID byte, F = float, I = int32, B = byte
        private static readonly Dictionary<Opcode, string> Simple = new Dictionary<Opcode, string>
        {
            { Opcode.MSG_MOVE_SET_FLIGHT_SPEED, "M53602174 6 1 F 7 3 2 4 0 5 I" },
            { Opcode.MSG_MOVE_SET_RUN_SPEED, "M65241370 2 4 7 F 3 5 6 I 1 0" },
            { Opcode.MSG_MOVE_SET_SWIM_SPEED, "M63240517 1 6 7 5 3 4 F 2 0 I" },
            { Opcode.MSG_MOVE_SET_WALK_SPEED, "M73451602 4 6 7 2 I 1 0 3 F 5" },
            { Opcode.SMSG_BATTLEFIELD_MGR_ENTRY_INVITE, "M45362170 I I 5 6 2 7 4 0 1 3" },
            { Opcode.SMSG_BATTLEFIELD_MGR_STATE_CHANGE, "M27345106 0 4 3 I 1 6 2 5 7" },
            { Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT, "M70635421 2 1 0 5 4 6 3 7" },
            { Opcode.SMSG_INSPECT_HONOR_STATS, "B B B I B B M57023641 1 5 2 4 6 0 7 3" },
            { Opcode.SMSG_MOVE_SPLINE_DISABLE_GRAVITY, "M73150624 5 7 2 1 4 3 6 0" },
            { Opcode.SMSG_MOVE_SPLINE_SET_FLIGHT_SPEED, "M30721645 5 4 7 3 0 F 6 2 1" },
            { Opcode.SMSG_MOVE_SPLINE_SET_RUN_BACK_SPEED, "M71052346 F 6 0 7 5 1 4 2 3" },
            { Opcode.SMSG_MOVE_SPLINE_SET_SWIM_SPEED, "M12473650 7 0 3 6 5 2 1 F 4" },
            { Opcode.SMSG_MOVE_SPLINE_SET_WALK_BACK_SPEED, "M24705316 6 7 2 1 F 3 4 0 5" },
        };

        private static readonly Dictionary<int, string> Names = new Dictionary<int, string>
        {
            { 0x20, "Time" }, { 0x58, "Transport Seat" }, { 0x5c, "Transport Time" },
            { 0x64, "Transport Time 2" }, { 0x6c, "Transport Time 3" }, { 0x70, "Pitch" },
            { 0x78, "Fall Time" }, { 0x7c, "Jump Vertical Speed" }, { 0x84, "Jump Cos Angle" },
            { 0x88, "Jump Sin Angle" }, { 0x8c, "Jump XY Speed" }, { 0x90, "Spline Elevation" },
            { 0x98, "Counter" }, { 0xa0, "New Speed" }
        };

        private static string Name(int field)
        {
            string name;
            return Names.TryGetValue(field, out name) ? name : "Value " + field.ToString("X");
        }

        [Parser(Opcode.CMSG_FORCE_MOVE_ROOT_ACK, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_FORCE_RUN_SPEED_CHANGE_ACK, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_MOVE_FALL_RESET, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_MOVE_KNOCK_BACK_ACK, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_MOVE_NOT_ACTIVE_MOVER, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_MOVE_SET_CAN_FLY_ACK, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_MOVE_SET_FLY, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.CMSG_MOVE_WATER_WALK_ACK, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_FALL_LAND, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_HEARTBEAT, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_JUMP, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_SET_FACING, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_ASCEND, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_BACKWARD, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_DESCEND, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_FORWARD, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_PITCH_UP, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_STRAFE_LEFT, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_STRAFE_RIGHT, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_SWIM, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_TURN_LEFT, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_START_TURN_RIGHT, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_STOP, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_STOP_ASCEND, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_STOP_PITCH, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_STOP_STRAFE, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_STOP_SWIM, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_STOP_TURN, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_MOVE_UPDATE, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        public static void HandleMovement(Packet packet)
        {
            var opcode = Opcodes.GetOpcode(packet.Opcode, packet.Direction);
            var present = new HashSet<int>();
            var guid = new byte[8];
            var transport = new byte[8];
            var pos = new Vector4();
            var transportPos = new Vector4();

            foreach (var token in Movement[opcode].Split(' '))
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

        [Parser(Opcode.MSG_MOVE_SET_FLIGHT_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_SET_RUN_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_SET_SWIM_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.MSG_MOVE_SET_WALK_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_BATTLEFIELD_MGR_ENTRY_INVITE, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_BATTLEFIELD_MGR_STATE_CHANGE, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_BATTLEGROUND_PLAYER_LEFT, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_INSPECT_HONOR_STATS, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_DISABLE_GRAVITY, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_FLIGHT_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_RUN_BACK_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_SWIM_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        [Parser(Opcode.SMSG_MOVE_SPLINE_SET_WALK_BACK_SPEED, ClientVersionBuild.V4_3_0_15005, ClientVersionBuild.V4_3_2_15211)]
        public static void HandleSimple(Packet packet)
        {
            var opcode = Opcodes.GetOpcode(packet.Opcode, packet.Direction);
            var guid = new byte[8];
            var index = 0;

            foreach (var token in Simple[opcode].Split(' '))
            {
                switch (token[0])
                {
                    case 'M':
                        for (var i = 1; i < token.Length; ++i)
                            guid[token[i] - '0'] = packet.ReadBit();
                        break;
                    case 'F':
                        packet.ReadSingle("Speed");
                        break;
                    case 'I':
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