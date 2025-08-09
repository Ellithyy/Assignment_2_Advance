using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

class Program
{
    #region Q1_CountGreaterThanX
    static int[] CountGreaterThanX(int[] arr, int[] queries)
    {
        Array.Sort(arr);
        int n = arr.Length;
        int[] res = new int[queries.Length];
        for (int qi = 0; qi < queries.Length; qi++)
        {
            int x = queries[qi];
            int l = 0, r = n;
            while (l < r)
            {
                int m = (l + r) >> 1;
                if (arr[m] <= x) l = m + 1; else r = m;
            }
            res[qi] = n - l;
        }
        return res;
    }
    #endregion

    #region Q2_IsPalindromeArray
    static bool IsPalindrome<T>(IList<T> a)
    {
        int i = 0, j = a.Count - 1;
        while (i < j)
        {
            if (!EqualityComparer<T>.Default.Equals(a[i], a[j])) return false;
            i++; j--;
        }
        return true;
    }
    #endregion

    #region Q3_ReverseQueueUsingStack
    static void ReverseQueue<T>(Queue<T> q)
    {
        var s = new Stack<T>();
        while (q.Count > 0) s.Push(q.Dequeue());
        while (s.Count > 0) q.Enqueue(s.Pop());
    }
    #endregion

    #region Q4_BalancedParenthesesUsingStack
    static bool IsBalanced(string s)
    {
        var st = new Stack<char>();
        foreach (var c in s)
        {
            if (c == '(' || c == '[' || c == '{') st.Push(c);
            else if (c == ')' || c == ']' || c == '}')
            {
                if (st.Count == 0) return false;
                var t = st.Pop();
                if ((c == ')' && t != '(') || (c == ']' && t != '[') || (c == '}' && t != '{')) return false;
            }
        }
        return st.Count == 0;
    }
    #endregion

    #region Q5_RemoveDuplicatesFromArray
    static T[] RemoveDuplicates<T>(T[] arr)
    {
        var seen = new HashSet<T>();
        var list = new List<T>();
        foreach (var x in arr) if (seen.Add(x)) list.Add(x);
        return list.ToArray();
    }
    #endregion

    #region Q6_RemoveOddsFromArrayList
    static void RemoveOdds(ArrayList list)
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            int v = (int)list[i];
            if ((v & 1) == 1) list.RemoveAt(i);
        }
    }
    #endregion

    #region Q7_GenericQueueDifferentTypes
    static Queue<object> BuildMixedQueue()
    {
        var q = new Queue<object>();
        q.Enqueue(1);
        q.Enqueue("Apple");
        q.Enqueue(5.28);
        return q;
    }
    #endregion

    #region Q8_PushSeriesAndSearchInStack
    static string PushAndSearch(IEnumerable<int> series, int target)
    {
        var st = new Stack<int>();
        foreach (var x in series) st.Push(x);
        int cnt = 0;
        foreach (var x in st)
        {
            cnt++;
            if (x == target) return $"Target was found successfully and the count = {cnt}";
        }
        return "Target was not found";
    }
    #endregion

    #region Q9_ArraysIntersectionWithMultiplicity
    static int[] IntersectWithMultiplicity(int[] a, int[] b)
    {
        if (a.Length > b.Length) return IntersectWithMultiplicity(b, a);
        var map = new Dictionary<int, int>();
        foreach (var x in a)
        {
            map.TryGetValue(x, out int c);
            map[x] = c + 1;
        }
        var res = new List<int>();
        foreach (var y in b)
        {
            if (map.TryGetValue(y, out int c) && c > 0)
            {
                res.Add(y);
                if (c == 1) map.Remove(y); else map[y] = c - 1;
            }
        }
        return res.ToArray();
    }
    #endregion

    #region Q10_SubarrayWithTargetSum
    static List<int> SubarrayWithSum(List<int> arr, int target)
    {
        var pref = new Dictionary<int, int> { [0] = -1 };
        int sum = 0;
        for (int i = 0; i < arr.Count; i++)
        {
            sum += arr[i];
            if (pref.TryGetValue(sum - target, out int j))
                return arr.GetRange(j + 1, i - j);
            if (!pref.ContainsKey(sum)) pref[sum] = i;
        }
        return new List<int>();
    }
    #endregion

    #region Q11_ReverseFirstKInQueue
    static void ReverseFirstK<T>(Queue<T> q, int k)
    {
        if (k <= 0 || k > q.Count) return;
        var s = new Stack<T>();
        for (int i = 0; i < k; i++) s.Push(q.Dequeue());
        while (s.Count > 0) q.Enqueue(s.Pop());
        int rem = q.Count - k;
        for (int i = 0; i < rem; i++) q.Enqueue(q.Dequeue());
    }
    #endregion

    static void Main()
    {
        var q1Arr = new[] { 11, 5, 3 };
        var q1Queries = new[] { 1, 5, 13 };
        foreach (var ans in CountGreaterThanX(q1Arr, q1Queries)) Console.WriteLine(ans);

        Console.WriteLine(IsPalindrome(new[] { 1, 3, 2, 3, 1 }) ? "YES" : "NO");

        var q3 = new Queue<int>(new[] { 1, 2, 3, 4 });
        ReverseQueue(q3);
        Console.WriteLine(string.Join(" ", q3));

        Console.WriteLine(IsBalanced("[()]{}") ? "Balanced" : "Not Balanced");

        Console.WriteLine(string.Join(" ", RemoveDuplicates(new[] { 1, 2, 2, 3, 1, 4, 4 })));

        var arrList = new ArrayList { 1, 2, 3, 4, 5, 6, 7 };
        RemoveOdds(arrList);
        Console.WriteLine(string.Join(" ", arrList.ToArray()));

        var mixed = BuildMixedQueue();
        Console.WriteLine(string.Join(" | ", mixed.ToArray()));

        Console.WriteLine(PushAndSearch(new[] { 1, 5, 9, 3, 7, 12, 4 }, 7));

        Console.WriteLine(string.Join(" ", IntersectWithMultiplicity(new[] { 1, 2, 3, 4, 4 }, new[] { 10, 4, 4 })));

        var sub = SubarrayWithSum(new List<int> { 1, 2, 3, 7, 5 }, 12);
        Console.WriteLine(sub.Count > 0 ? $"[{string.Join(", ", sub)}]" : "[]");

        var q11 = new Queue<int>(new[] { 1, 2, 3, 4, 5 });
        ReverseFirstK(q11, 3);
        Console.WriteLine(string.Join(" ", q11));
    }
}
