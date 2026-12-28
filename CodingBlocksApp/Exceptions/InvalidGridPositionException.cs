

namespace CodingBlocksApp
{
    /// <summary>
    /// Used when trying to move the character on a bad square
    /// </summary>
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
