using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace _Test_btree_v1
{
    namespace DataStructures
    {
        /// <summary>
        /// Generic B-Tree implementation (in-memory).
        /// t = minimum degree. Each node except root has between (t-1) and (2t-1) keys.
        /// Each internal node has between t and 2t children.
        /// </summary>
        public class BTree<T>
        {
            public class Node
            {
                public T[] Keys;
                public Node[] Children;
                public int KeyCount;
                public bool IsLeaf;

                public Node(int t, bool isLeaf)
                {
                    Keys = new T[2 * t - 1];
                    Children = new Node[2 * t];
                    KeyCount = 0;
                    IsLeaf = isLeaf;
                }
            }

            private readonly int _t; // minimum degree
            private Node _root;
            private readonly IComparer<T> _cmp;

            public BTree(int t = 32, IComparer<T> comparer = null)
            {
                if (t < 2) throw new ArgumentException("t must be >= 2");
                _t = t;
                _cmp = comparer ?? Comparer<T>.Default;
                _root = new Node(_t, true);
            }

            #region Search
            /// <summary>
            /// Search key in the tree. Returns (node, index) or (null, -1) if not found.
            /// </summary>
            public (Node node, int index) Search(T key)
            {
                return SearchInternal(_root, key);
            }

            private (Node, int) SearchInternal(Node x, T key)
            {
                int i = 0;
                while (i < x.KeyCount && _cmp.Compare(key, x.Keys[i]) > 0) i++;
                if (i < x.KeyCount && _cmp.Compare(key, x.Keys[i]) == 0)
                    return (x, i);
                if (x.IsLeaf) return (null, -1);
                return SearchInternal(x.Children[i], key);
            }
            #endregion

            #region Insert
            public void Insert(T key)
            {
                var r = _root;
                if (r.KeyCount == 2 * _t - 1)
                {
                    // root full -> split
                    var s = new Node(_t, false);
                    _root = s;
                    s.Children[0] = r;
                    SplitChild(s, 0, r);
                    InsertNonFull(s, key);
                }
                else
                {
                    InsertNonFull(r, key);
                }
            }

            private void InsertNonFull(Node x, T key)
            {
                int i = x.KeyCount - 1;
                if (x.IsLeaf)
                {
                    // shift keys to make room
                    while (i >= 0 && _cmp.Compare(key, x.Keys[i]) < 0)
                    {
                        x.Keys[i + 1] = x.Keys[i];
                        i--;
                    }
                    x.Keys[i + 1] = key;
                    x.KeyCount++;
                }
                else
                {
                    while (i >= 0 && _cmp.Compare(key, x.Keys[i]) < 0) i--;
                    i++;
                    if (x.Children[i].KeyCount == 2 * _t - 1)
                    {
                        SplitChild(x, i, x.Children[i]);
                        if (_cmp.Compare(key, x.Keys[i]) > 0) i++;
                    }
                    InsertNonFull(x.Children[i], key);
                }
            }

            private void SplitChild(Node parent, int index, Node y)
            {
                // y is full (2t-1). create z with t-1 keys
                var z = new Node(_t, y.IsLeaf);
                z.KeyCount = _t - 1;
                // copy last t-1 keys of y to z
                for (int j = 0; j < _t - 1; j++)
                    z.Keys[j] = y.Keys[j + _t];

                if (!y.IsLeaf)
                {
                    for (int j = 0; j < _t; j++)
                        z.Children[j] = y.Children[j + _t];
                }

                y.KeyCount = _t - 1;

                // shift parent's children to make room
                for (int j = parent.KeyCount; j >= index + 1; j--)
                    parent.Children[j + 1] = parent.Children[j];
                parent.Children[index + 1] = z;

                // shift parent's keys and insert median
                for (int j = parent.KeyCount - 1; j >= index; j--)
                    parent.Keys[j + 1] = parent.Keys[j];
                parent.Keys[index] = y.Keys[_t - 1];
                parent.KeyCount++;
            }
            #endregion

            #region Traverse / ToList
            public IEnumerable<T> Traverse()
            {
                return TraverseInternal(_root);
            }

            private IEnumerable<T> TraverseInternal(Node node)
            {
                if (node == null) yield break;
                for (int i = 0; i < node.KeyCount; i++)
                {
                    if (!node.IsLeaf)
                    {
                        foreach (var v in TraverseInternal(node.Children[i])) yield return v;
                    }
                    yield return node.Keys[i];
                }
                if (!node.IsLeaf)
                {
                    foreach (var v in TraverseInternal(node.Children[node.KeyCount])) yield return v;
                }
            }

            public List<T> ToList()
            {
                var res = new List<T>();
                foreach (var v in Traverse()) res.Add(v);
                return res;
            }
            #endregion

            #region Bulk Build (from sorted array)
            /// <summary>
            /// Build a B-Tree bottom-up from a sorted array. Faster than repeated Insert.
            /// This builds leaves with up to (2t-1) keys then builds upper levels by grouping children.
            /// </summary>
            public void BulkBuildFromSorted(T[] sorted)
            {
                if (sorted == null) throw new ArgumentNullException(nameof(sorted));
                if (sorted.Length == 0)
                {
                    _root = new Node(_t, true);
                    return;
                }

                // build leaf nodes
                var leafList = new List<Node>();
                int pos = 0;
                while (pos < sorted.Length)
                {
                    var leaf = new Node(_t, true);
                    int put = Math.Min(2 * _t - 1, sorted.Length - pos);
                    for (int i = 0; i < put; i++)
                    {
                        leaf.Keys[i] = sorted[pos + i];
                    }
                    leaf.KeyCount = put;
                    leafList.Add(leaf);
                    pos += put;
                }

                // if only one leaf then it's root
                if (leafList.Count == 1)
                {
                    _root = leafList[0];
                    return;
                }

                // build upper layers
                var currentLevel = leafList;
                while (currentLevel.Count > 1)
                {
                    var parentLevel = new List<Node>();
                    int i = 0;
                    while (i < currentLevel.Count)
                    {
                        var parent = new Node(_t, false);
                        // pack up to 2t children into parent (fanout <= 2t)
                        int fillChildren = Math.Min(2 * _t, currentLevel.Count - i);
                        // attach children
                        for (int c = 0; c < fillChildren; c++)
                        {
                            parent.Children[c] = currentLevel[i + c];
                        }

                        // determine parent keys (separators)
                        int k = 0;
                        for (int c = 1; c < fillChildren; c++, k++)
                        {
                            // separator: first key of child c
                            parent.Keys[k] = parent.Children[c].Keys[0];
                        }
                        parent.KeyCount = k;
                        parentLevel.Add(parent);
                        i += fillChildren;
                    }
                    currentLevel = parentLevel;
                }

                _root = currentLevel[0];
            }
            #endregion

            #region Delete
            /// <summary>
            /// Public remove API. If key not present, does nothing.
            /// </summary>
            public void Remove(T key)
            {
                if (_root == null) return;
                RemoveInternal(_root, key);

                // if root's keycount becomes 0 and it's internal, make first child the new root
                if (_root.KeyCount == 0)
                {
                    if (!_root.IsLeaf)
                    {
                        _root = _root.Children[0];
                    }
                    else
                    {
                        // tree becomes empty
                        _root = new Node(_t, true);
                    }
                }
            }

            private void RemoveInternal(Node node, T key)
            {
                int idx = FindKeyIndex(node, key);

                if (idx < node.KeyCount && _cmp.Compare(node.Keys[idx], key) == 0)
                {
                    // key found in this node at index idx
                    if (node.IsLeaf)
                    {
                        // case 1: node is leaf -> remove key directly
                        RemoveFromLeaf(node, idx);
                    }
                    else
                    {
                        // case 2: node is internal
                        RemoveFromNonLeaf(node, idx);
                    }
                }
                else
                {
                    // key not in this node
                    if (node.IsLeaf)
                    {
                        // not present in tree
                        return;
                    }

                    bool flag = (idx == node.KeyCount); // indicates key might be in last child
                    var child = node.Children[idx];

                    // if child has less than t keys, fill it
                    if (child.KeyCount < _t)
                    {
                        Fill(node, idx);
                    }

                    // after filling, the structure may have changed; decide which child to traverse
                    if (flag && idx > node.KeyCount)
                    {
                        // rightmost child changed
                        RemoveInternal(node.Children[idx - 1], key);
                    }
                    else
                    {
                        RemoveInternal(node.Children[idx], key);
                    }
                }
            }

            private int FindKeyIndex(Node node, T key)
            {
                int idx = 0;
                while (idx < node.KeyCount && _cmp.Compare(node.Keys[idx], key) < 0) idx++;
                return idx;
            }

            private void RemoveFromLeaf(Node node, int idx)
            {
                // shift left keys after idx
                for (int i = idx + 1; i < node.KeyCount; i++)
                {
                    node.Keys[i - 1] = node.Keys[i];
                }
                node.KeyCount--;
                // optional: clear last slot (help GC)
                node.Keys[node.KeyCount] = default;
            }

            private void RemoveFromNonLeaf(Node node, int idx)
            {
                var key = node.Keys[idx];

                var leftChild = node.Children[idx];
                var rightChild = node.Children[idx + 1];

                if (leftChild.KeyCount >= _t)
                {
                    // find predecessor (max in left subtree)
                    var pred = GetPredecessor(leftChild);
                    node.Keys[idx] = pred;
                    RemoveInternal(leftChild, pred);
                }
                else if (rightChild.KeyCount >= _t)
                {
                    // find successor (min in right subtree)
                    var succ = GetSuccessor(rightChild);
                    node.Keys[idx] = succ;
                    RemoveInternal(rightChild, succ);
                }
                else
                {
                    // both children have t-1 keys -> merge them and then remove key from merged child
                    Merge(node, idx);
                    RemoveInternal(leftChild, key); // leftChild now merged
                }
            }

            private T GetPredecessor(Node node)
            {
                var cur = node;
                while (!cur.IsLeaf) cur = cur.Children[cur.KeyCount];
                return cur.Keys[cur.KeyCount - 1];
            }

            private T GetSuccessor(Node node)
            {
                var cur = node;
                while (!cur.IsLeaf) cur = cur.Children[0];
                return cur.Keys[0];
            }

            private void Fill(Node parent, int idx)
            {
                // ensure child parent.Children[idx] has at least t keys
                var child = parent.Children[idx];
                if (idx != 0 && parent.Children[idx - 1].KeyCount >= _t)
                {
                    BorrowFromPrev(parent, idx);
                }
                else if (idx != parent.KeyCount && parent.Children[idx + 1].KeyCount >= _t)
                {
                    BorrowFromNext(parent, idx);
                }
                else
                {
                    if (idx != parent.KeyCount)
                        Merge(parent, idx);
                    else
                        Merge(parent, idx - 1);
                }
            }

            private void BorrowFromPrev(Node parent, int idx)
            {
                var child = parent.Children[idx];
                var sibling = parent.Children[idx - 1];

                // shift child's keys and children right to make space
                for (int i = child.KeyCount - 1; i >= 0; i--)
                    child.Keys[i + 1] = child.Keys[i];
                if (!child.IsLeaf)
                {
                    for (int i = child.KeyCount; i >= 0; i--)
                        child.Children[i + 1] = child.Children[i];
                }

                // move parent's key[idx-1] down to child's first key
                child.Keys[0] = parent.Keys[idx - 1];

                if (!child.IsLeaf)
                {
                    child.Children[0] = sibling.Children[sibling.KeyCount];
                }

                // move sibling's last key up to parent
                parent.Keys[idx - 1] = sibling.Keys[sibling.KeyCount - 1];

                child.KeyCount += 1;
                sibling.KeyCount -= 1;

                // optional cleanup
                sibling.Keys[sibling.KeyCount] = default;
                if (!sibling.IsLeaf) sibling.Children[sibling.KeyCount + 1] = null;
            }

            private void BorrowFromNext(Node parent, int idx)
            {
                var child = parent.Children[idx];
                var sibling = parent.Children[idx + 1];

                // move parent's key[idx] down to child's last key
                child.Keys[child.KeyCount] = parent.Keys[idx];

                if (!child.IsLeaf)
                {
                    child.Children[child.KeyCount + 1] = sibling.Children[0];
                }

                // move sibling's first key up to parent
                parent.Keys[idx] = sibling.Keys[0];

                // shift sibling's keys and children left by one
                for (int i = 1; i < sibling.KeyCount; i++)
                    sibling.Keys[i - 1] = sibling.Keys[i];
                if (!sibling.IsLeaf)
                {
                    for (int i = 1; i <= sibling.KeyCount; i++)
                        sibling.Children[i - 1] = sibling.Children[i];
                }

                child.KeyCount += 1;
                sibling.KeyCount -= 1;

                // optional cleanup
                sibling.Keys[sibling.KeyCount] = default;
                if (!sibling.IsLeaf) sibling.Children[sibling.KeyCount + 1] = null;
            }

            private void Merge(Node parent, int idx)
            {
                var child = parent.Children[idx];
                var sibling = parent.Children[idx + 1];

                // pull down parent.Keys[idx] into child (middle key)
                child.Keys[_t - 1] = parent.Keys[idx];

                // copy sibling's keys into child
                for (int i = 0; i < sibling.KeyCount; i++)
                    child.Keys[i + _t] = sibling.Keys[i];

                if (!child.IsLeaf)
                {
                    for (int i = 0; i <= sibling.KeyCount; i++)
                        child.Children[i + _t] = sibling.Children[i];
                }

                // shift parent's keys and children left
                for (int i = idx + 1; i < parent.KeyCount; i++)
                    parent.Keys[i - 1] = parent.Keys[i];
                for (int i = idx + 2; i <= parent.KeyCount; i++)
                    parent.Children[i - 1] = parent.Children[i];

                child.KeyCount += sibling.KeyCount + 1;
                parent.KeyCount--;

                // optional cleanup
                parent.Children[parent.KeyCount + 1] = null;
                parent.Keys[parent.KeyCount] = default;
            }
            #endregion
        }

        //// Example usage and simple smoke tests
        //class Program
        //{
        //    static void Main(string[] args)
        //    {
        //        var bt = new BTree<int>(t: 3); // small t for testing; in practice choose larger
        //        var rand = new Random(123);

        //        // insert numbers 1..50
        //        for (int i = 1; i <= 50; i++)
        //            bt.Insert(i);

        //        Console.WriteLine("After inserts (1..50):");
        //        Console.WriteLine(string.Join(",", bt.ToList()));

        //        // search test
        //        var s = bt.Search(23);
        //        Console.WriteLine($"Search 23: found? {s.node != null} (node keys around):");
        //        if (s.node != null)
        //        {
        //            int start = Math.Max(0, s.index - 2);
        //            for (int i = start; i < Math.Min(s.node.KeyCount, start + 6); i++)
        //                Console.Write($"{s.node.Keys[i]} ");
        //            Console.WriteLine();
        //        }

        //        // delete some values
        //        bt.Remove(1);
        //        bt.Remove(50);
        //        bt.Remove(25);
        //        bt.Remove(30);
        //        bt.Remove(10);

        //        Console.WriteLine("After deletes:");
        //        Console.WriteLine(string.Join(",", bt.ToList()));

        //        // random delete
        //        for (int i = 0; i < 10; i++)
        //        {
        //            int v = rand.Next(1, 51);
        //            bt.Remove(v);
        //        }

        //        Console.WriteLine("After random deletes:");
        //        Console.WriteLine(string.Join(",", bt.ToList()));

        //        // bulk build from sorted
        //        var arr = new int[1000];
        //        for (int i = 0; i < arr.Length; i++) arr[i] = i * 2;
        //        var bt2 = new BTree<int>(t: 32);
        //        bt2.BulkBuildFromSorted(arr);
        //        Console.WriteLine($"Bulk built tree with {arr.Length} even numbers. first 10: {string.Join(",", bt2.ToList().GetRange(0, 10))}");

        //        Console.WriteLine("Done.");
        //    }
        //}
    }

}
