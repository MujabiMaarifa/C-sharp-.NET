using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;

public class ListNode {
    public int val;
    public ListNode next;
    public ListNode(int val=0, ListNode next=null) {
        this.val = val;
        this.next = next;
    }
}


public class MergingSortedLists{
    public static void Main(string[] args) {
        ListNode a = FromArray(new[] {1, 2, 4});
        ListNode b = FromArray(new[] {3, 4, 5, 6});
        ListNode result=mergingSortedLists(a, b);
        PrintList(result);
    }
    public static void PrintList(ListNode result) {
        while(result !=null) {Console.WriteLine(result.val); result=result.next;}
    }
    public static ListNode mergingSortedLists(ListNode A, ListNode B) {
        ListNode dummy = new ListNode(0);
        ListNode current = dummy;

        while(A != null && B!=null) {
            if(A.val <= B.val) {
                current.next = A;
                A = A.next;
            }
            else {
                current.next = B;
                B = B.next;
            }
            current = current.next;
        }
        while(A!=null) {
            current.next = A;
            A = A.next;
            current = current.next;
        }
        while(B!= null) {
            current.next = B;
            B = B.next;
            current = current.next;
        }
        return dummy.next;
    }
}

