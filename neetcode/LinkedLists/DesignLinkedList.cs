using neetcode.LinkedLists;

public class DesignLinkedList {
    /*
        var myLinkedList = new DesignLinkedList();
        myLinkedList.AddAtHead(1);
        myLinkedList.AddAtTail(3);
        myLinkedList.AddAtIndex(1, 2);
        myLinkedList.Get(1);
        myLinkedList.DeleteAtIndex(1);
        myLinkedList.Get(1);
    */

    DoubleListNode<int> Tail = null;
    DoubleListNode<int> Head = null;

    public DesignLinkedList() {
        
    }
    
    public int Get(int index) {
        var node = GetAtIndex(index);
        return node is not null
            ? node.Value
            : -1;
    }

    public void AddAtHead(int val) {
        var node = new DoubleListNode<int>(val);
        if(Head is not null)
        {
            Head.Previous = node;
        }
        Head = node;
        if(Tail is null)
        {
            Tail = node;
        }
        Console.WriteLine($"{nameof(AddAtHead)} {Head.ToString()}");
    }
    
    public void AddAtTail(int val) {
        var node = new DoubleListNode<int>(val);

        if(Tail is not null)
        {
            Tail.Next = node;
        }

        Tail = node;

        if(Head is null)
        {
            Head = node;
        }
        Console.WriteLine($"{nameof(AddAtTail)} {Head.ToString()}");
    }
    
    public void AddAtIndex(int index, int val) {
        var node = GetAtIndex(index);
        if(node is not null)
        {
            node.Insert(new DoubleListNode<int>(val));
        }
        Console.WriteLine($"{nameof(AddAtIndex)} {Head.ToString()}");
    }
    
    public void DeleteAtIndex(int index) {
        var node = GetAtIndex(index);
        if(node is not null)
        {
            node.Destroy();
        }
        Console.WriteLine($"{nameof(DeleteAtIndex)} {Head.ToString()}");
    }

    private DoubleListNode<int> GetAtIndex(int index)
    {
        var i = 0;
        var current = Head;
        while (current is not null)
        {
            if(i == index)
            {
                return current;
            }
            i++;
            current = current.Next;
        }

        return null;
    }
}

/**
 * Your MyLinkedList object will be instantiated and called as such:
 * MyLinkedList obj = new MyLinkedList();
 * int param_1 = obj.Get(index);
 * obj.AddAtHead(val);
 * obj.AddAtTail(val);
 * obj.AddAtIndex(index,val);
 * obj.DeleteAtIndex(index);
 */