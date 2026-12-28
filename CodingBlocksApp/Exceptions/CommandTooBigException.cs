namespace CodingBlocksApp
{
    /// <summary>
    /// Used when a command exceeds a set limit, often 32bit integer
    /// </summary>
    public class CommandTooBigException : Exception
    {
        public CommandTooBigException()
        {

        }

        public CommandTooBigException(string message)
            : base(message)
        {
            MessageBox.Show(message, "CommandTooBigException");
        }

        public CommandTooBigException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
