namespace Source.Structures.LinkedStack
{
    public partial class LinkedStack<T>
    {
        public bool IsEmpty() => _stack.IsEmpty();

        public void Push(T item) => _stack.AddFirst(item);

        public T Pop() => _stack.RemoveFirst();

        public bool TryPop(out T value) => _stack.TryRemoveFirst(out value);

        public T Peek() => _stack.GetAt(0);

        public bool TryPeek(out T value) => _stack.TryGetAt(0, out value);
    }
}

