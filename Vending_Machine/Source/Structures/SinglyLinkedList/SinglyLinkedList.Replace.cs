namespace Source.Structures.SinglyLinkedList
{
    public partial class SinglyLinkedList<T>
    {
        public void Replace(int index, T item)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    "Replace() : 유효하지 않은 인덱스");
            }

            Node<T> node = GetNodeAt(index);
            node.Data = item;
        }

        public bool TryReplce(int index, T item)
        {
            try
            {
                Replace(index, item);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}