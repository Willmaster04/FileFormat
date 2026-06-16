using System.Text;
using FileFormat.IO;

namespace FileFormat.Format
{
    public class Format
    {
        public static readonly byte[] ExpectedMagic = Encoding.UTF8.GetBytes("WFMT");
        public const int ExpectedVersion = 1;
        public static readonly string Extension = ".ff";

        public byte[] Magic = ExpectedMagic;
        public int Version = ExpectedVersion;
        public string Metadata = "My meta data";
        public int DataOffset = 0;  // Calculated during serialization

        public int x;
        public int y;

        public byte[] Serialise()
        {
            // header
            var stream = new MemoryStream();
            SimpleIO.WriteBytes(stream, Magic);
            SimpleIO.WriteInt(stream, Version);
            SimpleIO.WriteString(stream, Metadata);
            
            // Calculate where data should start (after header fields)
            int dataOffset = (int)stream.Position + sizeof(int); // +4 for the DataOffset int itself
            SimpleIO.WriteInt(stream, dataOffset);

            // Seek to data offset and write payload
            SimpleIO.Seek(stream, dataOffset, SeekOrigin.Begin);
            SimpleIO.WriteInt(stream, x);
            SimpleIO.WriteInt(stream, y);

            return stream.ToArray();
        }

        public static Format Deserialise(byte[] data)
        {
            var stream = new MemoryStream(data);
            var magic = SimpleIO.ReadByte(stream, ExpectedMagic.Length);
            if (!magic.SequenceEqual(ExpectedMagic))
            {
                throw new InvalidDataException("Unsupported format: magic string does not match");
            }

            var version = SimpleIO.ReadInt(stream);
            if (version != ExpectedVersion)
            {
                throw new InvalidDataException($"Unsupported version: {version}");
            }

            var metadata = SimpleIO.ReadString(stream);
            var dataOffset = SimpleIO.ReadInt(stream);

            SimpleIO.Seek(stream, dataOffset, SeekOrigin.Begin);
            var x = SimpleIO.ReadInt(stream);
            var y = SimpleIO.ReadInt(stream);

            var result = new Format
            {
                Magic = magic,
                Version = version,
                Metadata = metadata,
                DataOffset = dataOffset,
                x = x,
                y = y
            };

            return result;
        }

        public void WriteToFile(string path)
        {
            path += Extension;
            var data = this.Serialise();
            File.WriteAllBytes(path, data);
        }

        public static Format ReadFromFile(string path)
        {
            path += Extension;
            var data = File.ReadAllBytes(path);
            var result = Deserialise(data);
            return result;
        }
    }
}