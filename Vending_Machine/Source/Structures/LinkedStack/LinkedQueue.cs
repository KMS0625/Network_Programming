using Source.Structures.SinglyLinkedList;

namespace Source.Structures.LinkedQueue
{
    public partial class LinkedQueue<T>
    {
        private SinglyLinkedList<T> _queue;
        public int Count => _queue.Count;

        public LinkedQueue()
        {
            _queue = new SinglyLinkedList<T>();
        }
    }
}

