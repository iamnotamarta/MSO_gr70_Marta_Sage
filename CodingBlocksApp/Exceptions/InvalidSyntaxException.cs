

namespace CodingBlocksApp
{
    public class InvalidSyntaxException : Exception
    {
        public InvalidSyntaxException()
        {

        }

        public InvalidSyntaxException(string message)
            : base(message)
        {
            MessageBox.Show(message, "InvalidSyntaxException");
        }

        public InvalidSyntaxException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
