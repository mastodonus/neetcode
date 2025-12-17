namespace neetcode.LinkedLists;

public class DoubleListNode<T>
{
    public T Value;
    public DoubleListNode<T> Next;
    public DoubleListNode<T>Previous;
    public DoubleListNode(T val)
    {
        Value = val;
    }

    public void Destroy()
    {
        if(Previous is not null){
            Previous.Next = Next;
        }
        if(Next is not null){
            Next.Previous = Previous;
        }
    }

    public void Insert(DoubleListNode<T> node)
    {
        if(Next is not null){
            Next.Previous = node;
        }
        Next = node;
    }

    public static DoubleListNode<T> BuildList(T[] nums)
    {
        DoubleListNode<T> current = null;
        DoubleListNode<T> previous = null;
        foreach (var num in nums)
        {
            current = new DoubleListNode<T>(num);
            if (previous is not null)
            {
                current.Previous = previous;
            }
            previous = current;
        }

        return current;
    }

    public override string ToString()
    {
        var value = "";
        var node = this;
        while (node is not null)
        {
            value = $"{value},{node.Value.ToString()}";
            node = node.Next;
        }

        return value.Trim(',');
    }
}