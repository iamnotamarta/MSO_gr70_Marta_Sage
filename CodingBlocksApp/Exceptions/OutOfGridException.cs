

namespace CodingBlocksApp
{
    /// <summary>
    /// Used when trying to move the character out of the grrd bounds
    /// </summary>
    public class OutOfGridException : Exception
    {
        public OutOfGridException()
        {

        }

        public OutOfGridException(string message)
            : base(message)
        {
            MessageBox.Show(message, "OutOfGridException");
        }

        public OutOfGridException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
