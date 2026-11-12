namespace Source.Structures.SinglyLinkedList
{
    public partial class SinglyLinkedList<T>
    {
        private Node<T>? _head;
        public int Count { get; private set; }
        private readonly EqualityComparer<T> _comparer;

        public SinglyLinkedList()
        {
            _comparer = EqualityComparer<T>.Default;
            _head = null;
            Count = 0;
        }
    }
}
