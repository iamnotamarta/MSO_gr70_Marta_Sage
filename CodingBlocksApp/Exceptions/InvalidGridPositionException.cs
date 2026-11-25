

namespace CodingBlocksApp
{
    public class InvalidGridPositionException : Exception
    {
        public InvalidGridPositionException()
        {

        }

        public InvalidGridPositionException(string message)
            : base(message)
        {
            MessageBox.Show(message, "InvalidGridPositionException");
        }

        public InvalidGridPositionException(string message, Exception inner)
            : base(message, inner)
        {

        }
    }
}
