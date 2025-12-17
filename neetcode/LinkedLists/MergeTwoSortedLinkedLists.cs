namespace neetcode.LinkedLists;


public class MergeTwoSortedLinkedLists
{
    public ListNode MergeTwoLists(ListNode list1, ListNode list2)
    {
        ListNode head;
        ListNode current;
        if (list1 is null && list2 is null)
        {
            return null;
        }
        if (list1 is null && list2 is not null)
        {
            current = list2;
            list2 = list2.next;
        }
        else if (list2 is null && list1 is not null)
        {
            current = list1;
            list1 = list1.next;
        }
        else if (list1.val < list2.val)
        {
            current = list1;
            list1 = list1.next;
        }
        else
        {
            current = list2;
            list2 = list2.next;
        }

        head = current;

        while (current is not null)
        {
            if (list1 is null && list2 is null)
            {
                Console.WriteLine("all null");
                return head;
            }
            if (list1 is null && list2 is not null)
            {
                current.next = list2;
                list2 = list2.next;
                Console.WriteLine($"current.next: {current.next?.val}, list2.next: {list2?.next?.val}");
            }
            else if (list2 is null && list1 is not null)
            {
                current.next = list1;
                list1 = list1.next;
                Console.WriteLine($"current.next: {current.next?.val}, list1.next: {list1?.next?.val}");
            }
            else if (list1.val < list2.val)
            {
                current.next = list1;
                list1 = list1.next;
                Console.WriteLine($"current.next: {current.next?.val}, list1.next: {list1?.next?.val}");
            }
            else
            {
                current.next = list2;
                list2 = list2.next;
                Console.WriteLine($"current.next: {current.next?.val}, list2.next: {list2?.next?.val}");
            }

            current = current.next;
        }

        return head;
    }
}