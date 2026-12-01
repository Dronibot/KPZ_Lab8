using System;

namespace lab8
{

    public interface ITree
    {
        string Species { get; }
        int Height { get; }

        string Describe();

        void Display();
    }
}