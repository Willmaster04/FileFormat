using FileFormat.Serialisation;
using FileFormat.Stream;
using MemoryStream = FileFormat.Stream.MemoryStream;

namespace FileFormat.IO
{
    public static class CustomIO
    {
        public static int ReadInt(MemoryStream stream)
        {
            var bytes = Read(stream, 4);
            FixEndianness(bytes);
            var result = BitConverter.ToInt32(bytes);
            return result;

        }

        public static void WriteInt(MemoryStream stream, int value)
        {
            var bytes = BitConverter.GetBytes(value);
            FixEndianness(bytes);
            Write(stream, bytes);
        }

        public static void FixEndianness(byte[] value)
        {
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(value);
            }
        }

        public static int Seek(MemoryStream s, int offset, SeekFrom seekFrom)
        {
            return s.Seek(offset, seekFrom);
        }

        public static byte[] ReadUnchecked(MemoryStream stream, int count)
        {
            return stream.Read(count);
        }

        public static byte[] Read(MemoryStream stream, int count)
        {
            var result = ReadUnchecked(stream, count);
            if (result.Length != count)
            {
                throw new ArgumentOutOfRangeException(nameof(count), count, null);
            }

            return result;
        }

        public static byte[] ReadAt(MemoryStream stream, FatPointer fatPointer)
        {
            Seek(stream, fatPointer.Address, SeekFrom.Start);
            var result = Read(stream, fatPointer.Length);
            return result;
        }

        public static FatPointer Write(MemoryStream stream, byte[] value)
        {
            var begin = Seek(stream, 0, SeekFrom.Current);
            stream.Write(value);
            var end = Seek(stream, 0, SeekFrom.Current);
            var pointer = FatPointer.WithEnd(begin, end);
            return pointer;
        }
    }
}