using Source.Structures.SinglyLinkedList;

namespace Source.Structures.LinkedStack
{
    public partial class LinkedStack<T>
    {

        private SinglyLinkedList<T> _stack;
        public int Count => _stack.Count;

        public LinkedStack()
        {
            _stack = new SinglyLinkedList<T>();
        }
    }
}

