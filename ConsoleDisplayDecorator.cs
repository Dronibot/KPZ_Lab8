using System;

namespace lab8
{
    public class ConsoleDisplayDecorator : TreeDecorator
    {
        public ConsoleDisplayDecorator(ITree tree) : base(tree)
        {
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine("[Консоль] " + Describe());
        }
    }
}