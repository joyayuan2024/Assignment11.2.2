// Given the head of a singly linked list, reverse the list, and return the reversed list.

using System;

public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}

public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        ListNode prev = null;
        ListNode curr = head;

        while (curr != null)
        {
            ListNode nextNode = curr.next; // save next
            curr.next = prev;               // reverse pointer
            prev = curr;                    // move prev forward
            curr = nextNode;                // move curr forward
        }

        return prev;
    }

    // Helper method to print the linked list
    public void PrintList(ListNode head)
    {
        ListNode curr = head;
        while (curr != null)
        {
            Console.Write(curr.val + (curr.next != null ? " -> " : ""));
            curr = curr.next;
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter linked list values separated by spaces (e.g. 1 2 3 4 5):");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Output: []");
            return;
        }

        int[] values = Array.ConvertAll(input.Split(' '), int.Parse);

        // Build the linked list
        ListNode head = null;
        ListNode tail = null;
        foreach (int val in values)
        {
            if (head == null)
            {
                head = new ListNode(val);
                tail = head;
            }
            else
            {
                tail.next = new ListNode(val);
                tail = tail.next;
            }
        }

        Solution sol = new Solution();

        Console.Write("Original List: ");
        sol.PrintList(head);

        ListNode reversed = sol.ReverseList(head);

        Console.Write("Reversed List: ");
        sol.PrintList(reversed);
    }
}

