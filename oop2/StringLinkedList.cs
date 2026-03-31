using System.Collections.Generic;

class Node
{
    public string Data;
    public Node Next;

    public Node(string data)
    {
        Data = data;
        Next = null;
    }
}

class StringLinkedList
{
    private Node head;

    public void Add(string data)
    {
        Node newNode = new Node(data);

        if (head == null)
        {
            head = newNode;
            return;
        }

        Node current = head;
        while (current.Next != null)
            current = current.Next;

        current.Next = newNode;
    }

    public void Remove(string value)
    {
        if (head == null) return;

        if (head.Data == value)
        {
            head = head.Next;
            return;
        }

        Node current = head;

        while (current.Next != null)
        {
            if (current.Next.Data == value)
            {
                current.Next = current.Next.Next;
                return;
            }
            current = current.Next;
        }
    }

    public void RemoveFrom(string value)
    {
        if (head == null) return;

        if (head.Data == value)
        {
            head = null;
            return;
        }

        Node current = head;

        while (current.Next != null)
        {
            if (current.Next.Data == value)
            {
                current.Next = null;
                return;
            }
            current = current.Next;
        }
    }

    public void Clear()
    {
        head = null;
    }

    public List<string> ToList()
    {
        List<string> list = new List<string>();
        Node current = head;

        while (current != null)
        {
            list.Add(current.Data);
            current = current.Next;
        }

        return list;
    }
}