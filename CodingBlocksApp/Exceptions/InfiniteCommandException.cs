namespace CodingBlocksApp
{
    public class InfiniteCommandException : Exception
    {
        public InfiniteCommandException()
        {

        }

        public InfiniteCommandException(string message)
            : base(message)
        {
            MessageBox.Show(message, "InfiniteCommandException");
        }

        public InfiniteCommandException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
