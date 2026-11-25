

namespace CodingBlocksApp
{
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
