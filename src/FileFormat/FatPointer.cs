namespace FileFormat.Serialisation
{
    public struct FatPointer
    {
        public int Address;
        public int Length;

        public FatPointer()
        {
            Address = 0;
            Length = 0;
        }

        public static FatPointer WithLength(int address, int length)
        {
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), length, null);
            }

            var result = new FatPointer
            {
                Address = address,
                Length = length
            };
            return result;
        }

        public static FatPointer WithEnd(int begin, int end)
        {
            if (begin > end)
            {
                throw new ArgumentOutOfRangeException(nameof(end), end, null);
            }

            var result = new FatPointer
            {
                Address = begin,
                Length = end - begin
            };
            return result;
        }

        public int End()
        {
            return Address + Length;
        }

        public bool IsNull()
        {
            return Address == 0 && Length == 0;
        }
    }
}