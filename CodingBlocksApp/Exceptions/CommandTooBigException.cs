namespace CodingBlocksApp
{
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
