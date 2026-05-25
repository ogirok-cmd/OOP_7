using System;
using System.Collections;
using System.Collections.Generic;

namespace Logic
{
    public class Node
    {
        public int Data { get; set; }
        public Node Next { get; set; }
        public Node(int data) { Data = data; Next = null; }
    }

    public class CustomLinkedList : IEnumerable<int>
    {
        private Node _head;
        public int Count { get; private set; }

        public void Add(int data)
        {
            Node newNode = new Node(data);
            if (_head == null) _head = newNode;
            else if (_head.Next == null) _head.Next = newNode;
            else
            {
                newNode.Next = _head.Next.Next;
                _head.Next.Next = newNode;
            }
            Count++;
        }

        public int this[int index]
        {
            get
            {
                if (index < 0 || index >= Count) throw new IndexOutOfRangeException();
                Node curr = _head;
                for (int i = 0; i < index; i++) curr = curr.Next;
                return curr.Data;
            }
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count) throw new IndexOutOfRangeException();
            if (index == 0) _head = _head.Next;
            else
            {
                Node curr = _head;
                for (int i = 0; i < index - 1; i++) curr = curr.Next;
                curr.Next = curr.Next.Next;
            }
            Count--;
        }

        public int? FindFirstMultiple(int divisor)
        {
            if (divisor == 0) throw new DivideByZeroException();
            foreach (var item in this) if (item % divisor == 0) return item;
            return null;
        }

        public int CountPositive()
        {
            int c = 0;
            foreach (var item in this) if (item > 0) c++;
            return c;
        }

        public CustomLinkedList GetGreater(int threshold)
        {
            CustomLinkedList newList = new CustomLinkedList();
            foreach (var item in this) if (item > threshold) newList.Add(item);
            return newList;
        }

        public void RemoveGreaterAverage()
        {
            if (Count == 0) return;
            double sum = 0;
            foreach (var item in this) sum += item;
            double avg = sum / Count;

            while (_head != null && _head.Data > avg) { _head = _head.Next; Count--; }
            Node curr = _head;
            while (curr?.Next != null)
            {
                if (curr.Next.Data > avg) { curr.Next = curr.Next.Next; Count--; }
                else curr = curr.Next;
            }
        }

        public IEnumerator<int> GetEnumerator()
        {
            Node curr = _head;
            while (curr != null) { yield return curr.Data; curr = curr.Next; }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
