using System.Collections.Generic;
using System.Text;
using Lidgren.Network;

namespace GTAServer
{
    public static class LidgrenExtensions
    {
        public static bool IsOob(this NetIncomingMessage msg)
        {
            return msg.LengthBytes >= 4 &&
                   msg.Data.GetValue(0).Equals((byte)0xFF) &&
                   msg.Data.GetValue(1).Equals((byte)0xFF) &&
                   msg.Data.GetValue(2).Equals((byte)0xFF) &&
                   msg.Data.GetValue(3).Equals((byte)0xFF);
        }

        public static string ReadNullTerminatedString(this NetIncomingMessage msg)
        {
            if (msg.Position == 0 && msg.IsOob())
            {
                msg.ReadInt32();
            }

            var bytes = new List<byte>();
            while (msg.Position < msg.LengthBits)
            {
                byte b = msg.ReadByte();
                if (b == 0) break;
                bytes.Add(b);
            }
            return Encoding.UTF8.GetString(bytes.ToArray());
        }
    }
}
