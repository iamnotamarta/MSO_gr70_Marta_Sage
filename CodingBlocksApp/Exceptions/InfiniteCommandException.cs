namespace CodingBlocksApp
{
    /// <summary>
    /// Used when a command does not terminate
    /// </summary>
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
