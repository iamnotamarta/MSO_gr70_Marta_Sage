namespace CodingBlocksApp.Input
{
    public class TxtInput
    {
        /// <summary>
        /// reads contents from a .txt file and returns a list of strings, where every string in the list is a line from the txt file
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public List<string> ReadInput(string path)
        {
            List<string> text = new List<string>();

            StreamReader reader = new StreamReader(path);

            string line;

            while ((line = reader.ReadLine()) != null)
            {
                text.Add(line);
            }

            reader.Close();

            return text;
        }

        /// <summary>
        /// Converts a string to a list of strings seperated by new lines
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public List<string> stringToList(string str)
        {
            List<string> stringList = (str.Split(Environment.NewLine)).ToList();

            stringList.RemoveAll(IsEmpty);

            return stringList;
        }

        // This methods only purpose is making what we do right above here look cleaner
        private bool IsEmpty(string str)
        {
            return str.Equals("");
        }
    }
}
