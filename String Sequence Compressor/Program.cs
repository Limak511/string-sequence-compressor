namespace String_Sequence_Compressor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // compression letter casing type for all sequences
            var compressionLetterCasing = SequenceCompressor.CompressionLetterCasing.ToLower;

            // first sequence
            string firstSequence = "AAAABBB1111CCCDD";
            Console.WriteLine($"First Sequence: {firstSequence}");
            var sequenceCompressor1 = new SequenceCompressor(firstSequence, compressionLetterCasing);
            Console.WriteLine($"Compressed First Sequence: {sequenceCompressor1.GetCompressedSequence()}");
            Console.WriteLine($"Uncompressed First Sequence: {sequenceCompressor1.GetUncompressedSequence()}");
            Console.WriteLine();

            // second sequence
            string secondSequence = "Ttamm1116";
            Console.WriteLine($"Second Sequence: {secondSequence}");
            var sequenceCompressor2 = new SequenceCompressor(secondSequence, compressionLetterCasing);
            Console.WriteLine($"Compressed Second Sequence: {sequenceCompressor2.GetCompressedSequence()}");
            Console.WriteLine($"Uncompressed Second Sequence: {sequenceCompressor2.GetUncompressedSequence()}");
            Console.WriteLine();

            // third sequence
            string thirdSequence = "ll3333:|a:::::   456666"; // l3:|a: 456
            Console.WriteLine($"Second Sequence: {thirdSequence}");
            var sequenceCompressor3 = new SequenceCompressor(thirdSequence, compressionLetterCasing);
            Console.WriteLine($"Compressed Third Sequence: {sequenceCompressor3.GetCompressedSequence()}");
            Console.WriteLine($"Uncompressed Third Sequence: {sequenceCompressor3.GetUncompressedSequence()}");
        }
    }

    public class SequenceCompressor
    {
        private string _originalSequence = string.Empty;
        private string _sequence = string.Empty;
        private readonly CompressionLetterCasing compressionLetterCasing;

        public enum CompressionLetterCasing
        {
            ToLower,
            ToUpper
        }

        public SequenceCompressor(string sequence, CompressionLetterCasing letterCasing)
        {
            ChangeSequenceValue(sequence);
            compressionLetterCasing = letterCasing;
        }

        public void ChangeSequenceValue(string sequence)
        {
            _originalSequence = sequence;
            _sequence = sequence;
        }

        public string GetCompressedSequence()
        {
            _sequence = _sequence.ToLower();
            var newSequence = new List<char>();
            for (int i = 0; i < _sequence.Length; i++)
            {
                if (i == _sequence.Length - 1)
                {
                    newSequence.Add(_sequence[i]);
                    continue;
                }

                if (_sequence[i] != _sequence[i + 1])
                {
                    newSequence.Add(_sequence[i]);
                }
            }
            var joinedSequence = string.Join(string.Empty, newSequence);
            return !string.IsNullOrEmpty(joinedSequence) ? joinedSequence : "Sequence cannot be compressed.";
        }

        public string GetUncompressedSequence()
        {
            return _originalSequence;
        }
    }
}
