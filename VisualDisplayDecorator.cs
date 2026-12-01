using System;

namespace lab8
{
    public class VisualDisplayDecorator : TreeDecorator
    {
        public event Action<string> Displayed;

        public VisualDisplayDecorator(ITree tree) : base(tree)
        {
        }

        public override void Display()
        {
            base.Display();
            Displayed?.Invoke("[Візуально] " + Describe());
        }
    }
}