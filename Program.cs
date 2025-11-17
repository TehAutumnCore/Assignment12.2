using System;

public class Assignment12_2
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int v = 0, ListNode n = null) { val = v; next = n; }
    }

    // Problem 1: Remove all nodes where node.val == val
    public static ListNode RemoveElements(ListNode head, int val)
    {
        // Dummy node to handle deletions at the head cleanly
        ListNode dummy = new ListNode(0, head);
        ListNode curr = dummy;

        while (curr.next != null)
        {
            if (curr.next.val == val)
                curr.next = curr.next.next;   // skip the node with matching value
            else
                curr = curr.next;             // move forward
        }

        return dummy.next;
    }

    public static ListNode BuildList(int[] nums)
    {
        ListNode dummy = new ListNode();
        ListNode tail = dummy;
        foreach (var x in nums)
        {
            tail.next = new ListNode(x);
            tail = tail.next;
        }
        return dummy.next;
    }

    public static void PrintList(ListNode head)
    {
        Console.Write("[");
        bool first = true;
        while (head != null)
        {
            if (!first) Console.Write(", ");
            Console.Write(head.val);
            first = false;
            head = head.next;
        }
        Console.WriteLine("]");
    }

    public static void Main()
    {
        Console.WriteLine("Problem 1: Remove Linked List Elements (#203)");

        var list1 = BuildList(new[] { 1, 2, 6, 3, 4, 5, 6 });
        Console.Write("Input:  [1,2,6,3,4,5,6], val = 6 -> Output: ");
        PrintList(RemoveElements(list1, 6));

        var list2 = BuildList(Array.Empty<int>());
        Console.Write("Input:  [], val = 1 -> Output: ");
        PrintList(RemoveElements(list2, 1));

        var list3 = BuildList(new[] { 7, 7, 7, 7 });
        Console.Write("Input:  [7,7,7,7], val = 7 -> Output: ");
        PrintList(RemoveElements(list3, 7));
    }
}
