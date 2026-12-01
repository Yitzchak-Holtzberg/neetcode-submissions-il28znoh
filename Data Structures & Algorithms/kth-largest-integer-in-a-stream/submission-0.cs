public class KthLargest
{

    private PriorityQueue<int, int> pq = new();
    private int k;
    public KthLargest(int k, int[] nums)
    {
        this.k = k;
        foreach (var num in nums)
        {
            Insert(num);
        }
    }

    public int Add(int val)
    {
        Insert(val);
        return pq.Peek();
    }
    private void Insert(int val)
    {
        if (pq.Count < k)
        {
            pq.Enqueue(val, val);
        }
        else if (pq.Peek() < val)
        {
            pq.Dequeue();
            pq.Enqueue(val, val);
        }
    }
}
