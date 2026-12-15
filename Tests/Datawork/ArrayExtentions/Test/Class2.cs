using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace _Test_btree_v2
{
    namespace DataStructures
    {
        /// <summary>
        /// B+Tree-like implementation (in-memory) optimized for:
        /// - GetByIndex (order-statistic)
        /// - InsertAt(index, value)
        /// - RemoveAt(index)
        ///
        /// Implementation choices:
        /// - All actual items are stored in leaf nodes (as contiguous arrays).
        /// - Internal nodes store separator keys (first key of right child) for possible key-based search.
        /// - Each node maintains TotalCount = number of items in subtree rooted at node.
        /// - Node capacities are derived from 't' (minimum degree):
        ///     leaf capacity = 2*t - 1
        ///     internal max children = 2*t
        ///
        /// Note: This class implements sequence semantics (positions) rather than strict BST ordering
        /// for InsertAt/RemoveAt. Use Search(...) if you want key-based lookup (may be approximate
        /// because separators are simple).
        /// </summary>
        public class BTree<T>
        {
            public class Node
            {
                // For internal nodes:
                //   Children[0..childCount-1] valid
                //   Keys[0..childCount-2] are separators (first key of child 1..)
                // For leaf nodes:
                //   Keys used as items storage (0..itemCount-1)
                public T[] Keys;
                public Node[] Children;
                public int KeyCount; // for internal: number of keys (childCount = KeyCount+1), for leaf: number of items
                public bool IsLeaf;
                public Node Next; // used for leaf chain
                public Node Prev;
                public long TotalCount; // number of items in subtree (for leaves == KeyCount)

                public Node(int t, bool isLeaf)
                {
                    // allocate arrays large enough for both internal and leaf usage
                    Keys = new T[2 * t - 1];      // for internal separators or leaf items
                    Children = new Node[2 * t];   // children pointers for internal nodes
                    KeyCount = 0;
                    IsLeaf = isLeaf;
                    Next = null;
                    Prev = null;
                    TotalCount = 0;
                }

                public int ChildCount => IsLeaf ? 0 : (KeyCount + 1);
                public int ItemCount => IsLeaf ? KeyCount : 0;
            }

            private readonly int _t;
            private Node _root;
            private readonly IComparer<T> _cmp;

            public BTree(int t = 32, IComparer<T> comparer = null)
            {
                if (t < 2) throw new ArgumentException("t must be >= 2");
                _t = t;
                _cmp = comparer ?? Comparer<T>.Default;
                _root = new Node(_t, true);
                _root.TotalCount = 0;
            }

            public long Count => _root?.TotalCount ?? 0;

            #region Utilities
            private void RecalculateTotals(Node node)
            {
                if (node == null) return;
                if (node.IsLeaf)
                {
                    node.TotalCount = node.KeyCount;
                }
                else
                {
                    long sum = 0;
                    int children = node.KeyCount + 1;
                    for (int i = 0; i < children; i++)
                    {
                        var c = node.Children[i];
                        if (c != null) sum += c.TotalCount;
                    }
                    node.TotalCount = sum;
                }
            }

            // find leaf for index and returns path (stack) for updates
            // returns (leaf, localIndex, path)
            private (Node leaf, int localIndex, List<(Node node, int childIndex)> path) FindLeafForIndex(long index)
            {
                if (index < 0 || index > Count) throw new ArgumentOutOfRangeException(nameof(index));
                var path = new List<(Node, int)>();
                var node = _root;
                long idx = index;
                while (!node.IsLeaf)
                {
                    int i = 0;
                    int childCount = node.KeyCount + 1;
                    bool descended = false;
                    for (; i < childCount; i++)
                    {
                        var child = node.Children[i];
                        long ccount = child?.TotalCount ?? 0;
                        if (idx <= ccount - 1)
                        {
                            // index is inside this child
                            path.Add((node, i));
                            node = child;
                            descended = true;
                            break;
                        }
                        // if ccount == 0, idx remains
                        idx -= ccount;
                    }
                    if (!descended)
                    {
                        // idx fell beyond all children (i.e., append at end) -> go to last child
                        int last = childCount - 1;
                        path.Add((node, last));
                        node = node.Children[last];
                    }
                }
                // at leaf, idx is local position (0.. leaf.KeyCount)
                int localPos = (int)idx;
                if (localPos < 0) localPos = 0;
                if (localPos > node.KeyCount) localPos = node.KeyCount; // allow append at end
                return (node, localPos, path);
            }

            // Find leaf that contains index-th existing element (for GetByIndex and RemoveAt)
            // index must be 0..Count-1
            private (Node leaf, int localIndex, List<(Node node, int childIndex)> path) FindLeafContainingIndex(long index)
            {
                if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
                var path = new List<(Node, int)>();
                var node = _root;
                long idx = index;
                while (!node.IsLeaf)
                {
                    int i = 0;
                    int childCount = node.KeyCount + 1;
                    bool descended = false;
                    for (; i < childCount; i++)
                    {
                        var child = node.Children[i];
                        long ccount = child?.TotalCount ?? 0;
                        if (idx < ccount)
                        {
                            path.Add((node, i));
                            node = child;
                            descended = true;
                            break;
                        }
                        idx -= ccount;
                    }
                    if (!descended)
                    {
                        // should not normally happen if counts consistent; fallback to last
                        int last = childCount - 1;
                        path.Add((node, last));
                        node = node.Children[last];
                    }
                }
                int localPos = (int)idx;
                return (node, localPos, path);
            }

            // helper to insert a separator key into parent at position idx (parent.Keys shift etc)
            private void InsertKeyInInternal(Node parent, int idx, T sep, Node rightChild)
            {
                // shift keys
                for (int j = parent.KeyCount - 1; j >= idx; j--)
                    parent.Keys[j + 1] = parent.Keys[j];
                // shift children
                for (int j = parent.KeyCount; j >= idx + 1; j--)
                    parent.Children[j + 1] = parent.Children[j];

                parent.Keys[idx] = sep;
                parent.Children[idx + 1] = rightChild;
                parent.KeyCount++;
            }

            #endregion

            #region Splits
            // split a child (which may be leaf or internal) at parent.Children[index]
            // For leaves: split items into left (t items) and right (rest).
            // For internals: split children/keys appropriately.
            private void SplitChild(Node parent, int index)
            {
                var y = parent.Children[index];
                var z = new Node(_t, y.IsLeaf);

                if (y.IsLeaf)
                {
                    // leaf split: move last t-1 items to z, keep first t items in y (or choose balance)
                    int leftCount = _t; // keep t items in left
                    int rightCount = y.KeyCount - leftCount;
                    if (rightCount < 0) rightCount = 0;

                    // copy right items to z
                    for (int j = 0; j < rightCount; j++)
                        z.Keys[j] = y.Keys[leftCount + j];
                    z.KeyCount = rightCount;

                    // adjust y
                    for (int j = leftCount; j < y.KeyCount; j++)
                        y.Keys[j] = default;
                    y.KeyCount = leftCount;

                    // link leaves
                    z.Next = y.Next;
                    if (z.Next != null) z.Next.Prev = z;
                    y.Next = z;
                    z.Prev = y;

                    // insert separator in parent: separator = first key of z
                    T sep = z.KeyCount > 0 ? z.Keys[0] : default;
                    InsertKeyInInternal(parent, index, sep, z);

                    // recalc totals
                    RecalculateTotals(y);
                    RecalculateTotals(z);
                    RecalculateTotals(parent);
                }
                else
                {
                    // internal node split
                    // y has keys 0..2t-2 and children 0..2t-1
                    // move last t-1 keys and last t children to z
                    z.KeyCount = _t - 1;
                    for (int j = 0; j < _t - 1; j++)
                        z.Keys[j] = y.Keys[j + _t];

                    for (int j = 0; j < _t; j++)
                        z.Children[j] = y.Children[j + _t];

                    // reduce y keycount
                    for (int j = _t - 1; j < y.KeyCount; j++)
                        y.Keys[j] = default;
                    for (int j = _t; j <= y.KeyCount; j++)
                        y.Children[j] = null;

                    y.KeyCount = _t - 1;

                    // median = y.Keys[_t - 1] moved up to parent as separator
                    T sep = y.Keys[_t - 1];
                    // remove median from y
                    y.Keys[_t - 1] = default;

                    // insert sep into parent at index
                    InsertKeyInInternal(parent, index, sep, z);

                    // recalc totals
                    RecalculateTotals(y);
                    RecalculateTotals(z);
                    RecalculateTotals(parent);
                }
            }
            #endregion

            #region InsertAt
            public void InsertAt(long index, T value)
            {
                if (index < 0 || index > Count) throw new ArgumentOutOfRangeException(nameof(index));
                // if root is full, split it first
                if (_root.KeyCount == 2 * _t - 1 && !_root.IsLeaf)
                {
                    var s = new Node(_t, false);
                    s.Children[0] = _root;
                    // note: parent s has KeyCount =0 now
                    SplitChild(s, 0);
                    _root = s;
                }
                else if (_root.IsLeaf && _root.KeyCount == 2 * _t - 1)
                {
                    // root leaf full -> split into two leaves and make new root internal
                    var oldRoot = _root;
                    var newRoot = new Node(_t, false);
                    _root = newRoot;
                    oldRoot.Prev = null;
                    oldRoot.Next = null;
                    newRoot.Children[0] = oldRoot;
                    newRoot.KeyCount = 0;
                    // split child 0
                    SplitChild(newRoot, 0);
                }

                InsertAtNonFull(_root, index, value);
            }

            private void InsertAtNonFull(Node node, long index, T value)
            {
                if (node.IsLeaf)
                {
                    // insert into leaf's Keys at position index (0..KeyCount)
                    int pos = (int)index;
                    if (pos < 0 || pos > node.KeyCount) pos = node.KeyCount;
                    // shift right
                    for (int j = node.KeyCount - 1; j >= pos; j--)
                        node.Keys[j + 1] = node.Keys[j];
                    node.Keys[pos] = value;
                    node.KeyCount++;
                    node.TotalCount++;
                    return;
                }
                else
                {
                    // ensure child exists
                    int childIndex = 0;
                    long idx = index;
                    int childCount = node.KeyCount + 1;
                    bool found = false;
                    for (; childIndex < childCount; childIndex++)
                    {
                        var child = node.Children[childIndex];
                        long ccount = child?.TotalCount ?? 0;
                        if (idx <= ccount - 1)
                        {
                            found = true;
                            break;
                        }
                        idx -= ccount;
                    }
                    if (!found)
                    {
                        childIndex = childCount - 1;
                        idx = index; // fallback; but safer to set idx = index - sum(prev children) but above loop already did
                                     // recompute idx as distance into last child
                        long sumPrev = 0;
                        for (int k = 0; k < childIndex; k++) sumPrev += node.Children[k]?.TotalCount ?? 0;
                        idx = index - sumPrev;
                    }

                    var childNode = node.Children[childIndex];
                    // If child is full, split it before descending
                    if (childNode.KeyCount == 2 * _t - 1)
                    {
                        SplitChild(node, childIndex);
                        // after split, decide whether to go to left or right child
                        // left child is node.Children[childIndex]; right child is node.Children[childIndex+1]
                        var left = node.Children[childIndex];
                        var right = node.Children[childIndex + 1];
                        long leftCount = left?.TotalCount ?? 0;
                        if (index >= leftCount)
                        {
                            index -= leftCount;
                            childIndex = childIndex + 1;
                        }
                    }

                    // descend
                    InsertAtNonFull(node.Children[childIndex], index - 0, value);

                    // after insertion update TotalCount of current node
                    RecalculateTotals(node);
                }
            }
            #endregion

            #region GetByIndex
            public T GetByIndex(long index)
            {
                if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
                var (leaf, local, path) = FindLeafContainingIndex(index);
                return leaf.Keys[local];
            }
            #endregion

            #region RemoveAt
            public T RemoveAt(long index)
            {
                if (index < 0 || index >= Count) throw new ArgumentOutOfRangeException(nameof(index));
                var (leaf, local, path) = FindLeafContainingIndex(index);
                T removed = leaf.Keys[local];

                // remove from leaf
                for (int i = local + 1; i < leaf.KeyCount; i++)
                    leaf.Keys[i - 1] = leaf.Keys[i];
                leaf.KeyCount--;
                leaf.Keys[leaf.KeyCount] = default;
                leaf.TotalCount--;

                // propagate up to fix possible underflow
                // We need to handle borrow/merge for leaves if underflow (< t-1)
                HandleUnderflowAfterDelete(path, leaf);

                return removed;
            }

            private void HandleUnderflowAfterDelete(List<(Node node, int childIndex)> path, Node leaf)
            {
                // walk from bottom up
                // if leaf has enough items, just update totals along path
                if (leaf.KeyCount >= _t - 1 || leaf == _root)
                {
                    // update totals up the path
                    foreach (var (node, idx) in path)
                    {
                        RecalculateTotals(node);
                    }
                    RecalculateTotals(_root);
                    return;
                }

                // otherwise perform borrow/merge with siblings upward
                // path contains pairs (parent, childIndex) starting at top; last item corresponds to parent of leaf
                for (int pi = path.Count - 1; pi >= 0; pi--)
                {
                    var (parent, cidx) = path[pi];
                    var child = parent.Children[cidx];
                    // try borrow from left sibling
                    Node leftSibling = cidx - 1 >= 0 ? parent.Children[cidx - 1] : null;
                    Node rightSibling = cidx + 1 <= parent.KeyCount ? parent.Children[cidx + 1] : null;

                    if (leftSibling != null && leftSibling.KeyCount >= _t)
                    {
                        // borrow last item from left sibling to child's front
                        // shift child's items right
                        for (int i = child.KeyCount - 1; i >= 0; i--)
                            child.Keys[i + 1] = child.Keys[i];
                        child.Keys[0] = leftSibling.Keys[leftSibling.KeyCount - 1];
                        leftSibling.KeyCount--;
                        leftSibling.Keys[leftSibling.KeyCount] = default;
                        child.KeyCount++;

                        // update separators in parent: parent's key[cidx-1] becomes child's first (or right sibling first)
                        parent.Keys[cidx - 1] = child.Keys[0];

                        // update totals
                        RecalculateTotals(leftSibling);
                        RecalculateTotals(child);
                        RecalculateTotals(parent);
                        continue;
                    }
                    else if (rightSibling != null && rightSibling.KeyCount >= _t)
                    {
                        // borrow first item from right sibling to child's end
                        child.Keys[child.KeyCount] = rightSibling.Keys[0];
                        child.KeyCount++;
                        // shift right sibling left
                        for (int i = 1; i < rightSibling.KeyCount; i++)
                            rightSibling.Keys[i - 1] = rightSibling.Keys[i];
                        rightSibling.KeyCount--;
                        rightSibling.Keys[rightSibling.KeyCount] = default;

                        // update parent separator
                        parent.Keys[cidx] = rightSibling.Keys[0];

                        // totals
                        RecalculateTotals(child);
                        RecalculateTotals(rightSibling);
                        RecalculateTotals(parent);
                        continue;
                    }
                    else
                    {
                        // need to merge with sibling (prefer left if exists)
                        if (leftSibling != null)
                        {
                            // merge leftSibling and child -> leftSibling will contain both
                            int start = leftSibling.KeyCount;
                            for (int i = 0; i < child.KeyCount; i++)
                                leftSibling.Keys[start + i] = child.Keys[i];
                            leftSibling.KeyCount += child.KeyCount;

                            // relink leaf chain
                            leftSibling.Next = child.Next;
                            if (child.Next != null) child.Next.Prev = leftSibling;

                            // remove child pointer and corresponding separator in parent
                            for (int j = cidx; j < parent.KeyCount; j++)
                            {
                                parent.Keys[j - 1] = parent.Keys[j];
                                parent.Children[j] = parent.Children[j + 1];
                            }
                            parent.Children[parent.KeyCount] = null;
                            parent.KeyCount--;

                            // zero out child (optional)
                            child.KeyCount = 0;

                            // update totals
                            RecalculateTotals(leftSibling);
                            RecalculateTotals(parent);

                            // continue upward: parent might underflow
                        }
                        else if (rightSibling != null)
                        {
                            // merge child and rightSibling -> child will contain both
                            int start = child.KeyCount;
                            for (int i = 0; i < rightSibling.KeyCount; i++)
                                child.Keys[start + i] = rightSibling.Keys[i];
                            child.KeyCount += rightSibling.KeyCount;

                            // relink
                            child.Next = rightSibling.Next;
                            if (rightSibling.Next != null) rightSibling.Next.Prev = child;

                            // remove rightSibling pointer and separator at parent.Keys[cidx]
                            for (int j = cidx + 1; j < parent.KeyCount; j++)
                            {
                                parent.Keys[j - 1] = parent.Keys[j];
                                parent.Children[j] = parent.Children[j + 1];
                            }
                            parent.Children[parent.KeyCount] = null;
                            parent.KeyCount--;

                            RecalculateTotals(child);
                            RecalculateTotals(parent);
                        }
                    }

                    // after handling current parent, check if parent underflows and may need to continue
                }

                // finally recalc whole root totals
                RecalculateTotals(_root);
            }
            #endregion

            #region Bulk Build & Traverse
            public void BulkBuildFromArray(T[] items)
            {
                if (items == null) throw new ArgumentNullException(nameof(items));
                if (items.Length == 0)
                {
                    _root = new Node(_t, true);
                    _root.TotalCount = 0;
                    return;
                }

                // build leaves by slicing items into chunks of size <= 2t-1
                var leaves = new List<Node>();
                int pos = 0;
                while (pos < items.Length)
                {
                    var leaf = new Node(_t, true);
                    int put = Math.Min(2 * _t - 1, items.Length - pos);
                    for (int i = 0; i < put; i++)
                        leaf.Keys[i] = items[pos + i];
                    leaf.KeyCount = put;
                    leaf.TotalCount = put;
                    if (leaves.Count > 0)
                    {
                        var prev = leaves[leaves.Count - 1];
                        prev.Next = leaf;
                        leaf.Prev = prev;
                    }
                    leaves.Add(leaf);
                    pos += put;
                }

                if (leaves.Count == 1)
                {
                    _root = leaves[0];
                    return;
                }

                // build internal levels bottom-up
                var current = new List<Node>(leaves);
                while (current.Count > 1)
                {
                    var parents = new List<Node>();
                    int i = 0;
                    while (i < current.Count)
                    {
                        var parent = new Node(_t, false);
                        int take = Math.Min(2 * _t, current.Count - i); // up to 2t children
                        for (int c = 0; c < take; c++)
                            parent.Children[c] = current[i + c];

                        // set separators: parent.Keys[k] = first key of child k+1
                        int kidx = 0;
                        for (int c = 1; c < take; c++, kidx++)
                        {
                            parent.Keys[kidx] = parent.Children[c].Keys[0];
                        }
                        parent.KeyCount = kidx;

                        // total count = sum children's totals
                        long sum = 0;
                        for (int c = 0; c < take; c++) sum += parent.Children[c].TotalCount;
                        parent.TotalCount = sum;

                        parents.Add(parent);
                        i += take;
                    }
                    current = parents;
                }

                _root = current[0];
            }

            public IEnumerable<T> Traverse()
            {
                // walk to leftmost leaf
                var node = _root;
                while (node != null && !node.IsLeaf)
                    node = node.Children[0];
                while (node != null)
                {
                    for (int i = 0; i < node.KeyCount; i++)
                        yield return node.Keys[i];
                    node = node.Next;
                }
            }
            #endregion
        }


    }

}
