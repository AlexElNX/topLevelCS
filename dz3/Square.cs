namespace dz3
{
    internal class Square
    {
        int length_;
        char character_;
        public Square(int length, char character)
        {
            length_ = length;
            character_ = character;
        }
        public void print()
        {
            for (int i = 0; i < length_; ++i)
            {
                for (int j = 0; j < length_; ++j)
                {
                    Console.Write(character_);
                }
                Console.WriteLine();
            }
        }
    }
}
