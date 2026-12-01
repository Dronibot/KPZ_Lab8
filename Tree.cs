using System;

namespace lab8
{

    public class Tree : ITree
    {
        public string Species { get; }
        public int Height { get; }

        public Tree(string species, int height)
        {
            Species = species;
            Height = height;
        }

        public string Describe()
        {
            return $"{Species}, висота {Height} м";
        }

        public void Display()
        {

        }
    }
}