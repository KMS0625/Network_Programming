namespace Source.Structures.LinkedQueue
{
    public partial class LinkedQueue<T>
    {
        public bool IsEmpty() => _queue.IsEmpty();

        public void Enqueue(T item) => _queue.AddLast(item);

        public T Dequeue() => _queue.RemoveFirst();
        public bool TryDequeue(out T value) => _queue.TryRemoveFirst(out value);

        public T Peek() => _queue.GetAt(0);
        public bool TryPeek(out T value) => _queue.TryGetAt(0, out value);
    }
}

