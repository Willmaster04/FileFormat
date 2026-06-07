namespace FileFormat.Stream
{
    public class MemoryStream
    {
        private int cursor;
        private byte[] data;

        public MemoryStream()
        {
            this.cursor = 0;
            this.data = [];
        }

        public MemoryStream(byte[] data)
        {
            this.cursor = 0;
            this.data = data;
        }

        public byte[] ToArray()
        {
            return data.ToArray();
        }

        public int Seek(int offset, SeekFrom seekFrom)
        {
            switch (seekFrom)
            {
                case SeekFrom.Start:
                    cursor = offset;
                    break;
                case SeekFrom.Current:
                    cursor += offset;
                    break;
                case SeekFrom.End:
                    cursor = data.Length + offset;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(seekFrom), seekFrom, null);
            }

            // clamp the position, in case it falls out of range
            if (cursor < 0)
            {
                cursor = 0;
            }

            if (cursor > data.Length)
            {
                cursor = data.Length;
            }

            return cursor;
        }

        public byte[] Read(int bytesToRead)
        {
            var bytesRemaining = data.Length - cursor;
            if (bytesToRead > bytesRemaining)
            {
                bytesToRead = bytesRemaining;
            }

            var bytes = new byte[bytesToRead];
            Array.Copy(data, cursor, bytes, 0, bytesToRead);

            cursor += bytesToRead;
            return bytes;
        }

        public void Write(byte[] value)
        {
            var neededSpace = cursor + value.Length;
            if (data.Length < neededSpace)
            {
                var newDataArray = new byte[neededSpace];
                Array.Copy(data, newDataArray, data.Length);
                data = newDataArray;
            }

            Array.Copy(value, 0, data, cursor, value.Length);
            cursor += value.Length;   
        }
    }
}