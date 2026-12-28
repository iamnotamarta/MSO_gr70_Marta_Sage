namespace CodingBlocksApp
{
    public class InvalidSyntaxException : Exception
    {
        /// <summary>
        /// Used when the app does not understand syntax
        /// </summary>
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
