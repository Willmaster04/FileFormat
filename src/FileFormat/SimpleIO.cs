using System.Text;

namespace FileFormat.IO
{
    public static class SimpleIO
    {
        public static int Seek(MemoryStream stream, int offset, SeekOrigin seekFrom)
        {
            return (int)stream.Seek(offset, seekFrom);
        }
        public static byte[] ReadByte(MemoryStream stream, int length)
        {
            var buffer = new byte[length];
            stream.Read(buffer, 0, length);
            return buffer;
        }

        public static void WriteBytes(MemoryStream stream, byte[] value)
        {
            stream.Write(value, 0, value.Length);
        }

        public static int ReadInt(MemoryStream stream)
        {
            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, 4);
            FixEndianness(buffer);
            var result = BitConverter.ToInt32(buffer, 0);
            return result;
        }

        public static void WriteInt(MemoryStream stream, int value)
        {
            var bytes = BitConverter.GetBytes(value);
            FixEndianness(bytes);
            stream.Write(bytes, 0, bytes.Length);
        }

        public static bool ReadBool(MemoryStream stream)
        {
            var value = ReadByte(stream, 1)[0]; // a bool is only 1 bit but we need to store it in a byte
            return value switch
            {
                0 => false,
                1 => true,
                _ => throw new InvalidDataException($"Invalid boolean value: {value}"),
            };
        }

        public static void WriteBool(MemoryStream stream, bool value)
        {
            var byteValue = value ? (byte)1 : (byte)0;
            WriteBytes(stream, [byteValue]);
        }

        public static char ReadChar(MemoryStream stream)
        {
            byte[] buffer = new byte[2];
            stream.Read(buffer, 0, 2);
            FixEndianness(buffer);
            var result = BitConverter.ToChar(buffer, 0);
            return result;
        }

        public static void WriteChar(MemoryStream stream, char value)
        {
            var bytes = BitConverter.GetBytes(value);
            FixEndianness(bytes);
            stream.Write(bytes, 0, bytes.Length);
        }

        public static T ReadEnum<T>(MemoryStream stream) where T : Enum
        {
            // enum value in c# is an int
            var intValue = ReadInt(stream);
            if (!Enum.IsDefined(typeof(T), intValue))
            {
                throw new ArgumentOutOfRangeException(nameof(intValue), intValue, null);
            }
            return (T)Enum.ToObject(typeof(T), intValue);
        }

        public static void WriteEnum<T>(MemoryStream stream, T value) where T : Enum
        {
            // convert enum value to its underlying int
            int intValue = Convert.ToInt32(value);
            WriteInt(stream, intValue);
        }

        public static string ReadString(MemoryStream stream)
        {
            var length = ReadInt(stream);
            var buffer = new byte[length];
            stream.Read(buffer, 0, length);
            var result = Encoding.UTF8.GetString(buffer);
            return result;
        }

        public static void WriteString(MemoryStream stream, string value)
        {
            var bytes = Encoding.UTF8.GetBytes(value);
            WriteInt(stream, bytes.Length);
            stream.Write(bytes, 0, bytes.Length);
        }

        // Utility
        public static void FixEndianness(byte[] value)
        {
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(value);
            }
        }
    }
}