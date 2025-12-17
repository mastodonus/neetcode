namespace neetcode.LinkedLists;

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }

    public static ListNode BuildList(int[] nums)
    {
        ListNode current = null;
        ListNode previous = null;
        foreach (var num in nums.Reverse())
        {
            current = new ListNode(num, previous);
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
            value = $"{value},{node.val}";
            node = node.next;
        }

        return value.Trim(',');
    }
}