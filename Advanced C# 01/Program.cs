namespace Advanced_C__01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var intRange = new Range<int>(10, 20);
            Console.WriteLine(intRange.IsInRange(13));
            Console.WriteLine(intRange.IsInRange(5));
            Console.WriteLine($"Length: {intRange.Length()}");

            var r = new Range<BoxedNumber>(new BoxedNumber(1.5), new BoxedNumber(4.5));
            Console.WriteLine(r.IsInRange(new BoxedNumber(2.3)));
            Console.WriteLine(r.IsInRange(new BoxedNumber(5.0)));
            var len = r.Length();
            Console.WriteLine($"Length (MyNumber): {len}");
        }
    }
}
