using System;

namespace lab8
{

    public abstract class TreeDecorator : ITree
    {
        protected readonly ITree Tree;

        protected TreeDecorator(ITree tree)
        {
            Tree = tree;
        }

        public virtual string Species => Tree.Species;
        public virtual int Height => Tree.Height;

        public virtual string Describe()
        {
            return Tree.Describe();
        }

        public virtual void Display()
        {
            Tree.Display();
        }
    }
}