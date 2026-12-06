namespace PracticeExercise5;

public class BinarySearchTree<T> : IBinarySearchTree<T>
{
    private BinarySearchTreeNode<T>? Root { get; set; }

    public bool IsEmpty => Root == null;

    public int Count {get; private set; }

    public int Height 
    {
       get
        {
            if (Root == null)
                return 0;
            
            return HeightRecursive(Root);  
        } 
    }

    private int HeightRecursive( BinarySearchTreeNode<T>? node) 
    {
        if (node == null)
            return -1;

        int leftHeight = HeightRecursive(node.Left);
        int rightHeight = HeightRecursive(node.Right);

        return 1 +Math.Max(leftHeight, rightHeight);
    }

    public void Add(int key, T value)
    {
         if (Root == null)
        {
            Root = new BinarySearchTreeNode<T>(key, value);
            Count++;
        }
        else
        {
            AddRecursive(key, value, Root);
        } 
    }

    private void AddRecursive(int key, T value, BinarySearchTreeNode<T> parent) 
    {
        if (key == parent.Key)
        {
            parent.Value = value;
        }
        else if (key < parent.Key)
        {
            if (parent.Left == null)
            {
                parent.Left = new BinarySearchTreeNode<T>(key, value);
                parent.Left.Parent = parent;
                Count++;
            }
            else
            {
                AddRecursive(key, value, parent.Left);
            }
        }
    
    else
    {
        if (parent.Right == null)
        {
            parent.Right = new BinarySearchTreeNode<T>(key, value);
            parent.Right.Parent = parent;
            Count++;
        }
        else
        {
            AddRecursive(key, value, parent.Right);
        }
    }
}
 

    public void Clear()
    {
        Root = null;
        Count = 0;
    }

    public void Remove(int key)
    {
        BinarySearchTreeNode<T>? node = GetNode(key);

        if (node == null)
            throw new KeyNotFoundException();

        if (node.Left == null)
        {
            ReplaceNode(node, node.Right);
        }
        else if (node.Right == null)
        {
            ReplaceNode(node, node.Left);
        }
        else
        {
            BinarySearchTreeNode<T> successor = MinNode(node.Right);
            
            if (successor.Parent != node)
            {
                ReplaceNode(successor, successor.Right);
                successor.Right = node.Right;
                successor.Right.Parent = successor;
            }
            
            ReplaceNode(node, successor);
            successor.Left = node.Left;
            successor.Left.Parent = successor;
        }

        Count--;
    }

    private void ReplaceNode(
    BinarySearchTreeNode<T> oldNode,
    BinarySearchTreeNode<T>? newNode)
    {
        if (oldNode.Parent == null)
        {
            Root = newNode;
        }
        else if (oldNode == oldNode.Parent.Left)
        {
            oldNode.Parent.Left = newNode;
        }
        else
        {
            oldNode.Parent.Right = newNode;
        }

        if (newNode != null)
        {
        newNode.Parent = oldNode.Parent;
        }
    }

    public T Search(int key)
    {
        BinarySearchTreeNode<T>? node = GetNode(key);

        if (node == null)
        {
            throw new KeyNotFoundException($"Key {key} not found in the binary search tree.");
        }

        return node.Value;
    }

    public void Update(int key, T value)
    {
        Add(key,value);
    }

    private BinarySearchTreeNode<T>? GetNode(int key)
    {
        return GetNodeRecursive(key, Root);
    }

    private BinarySearchTreeNode<T>? GetNodeRecursive(int key, BinarySearchTreeNode<T>? node) 
    {
        if (node == null)
            return null;
        
        if (key == node.Key)
        {
            return node;
        }

        if (key < node.Key)
        {
            return GetNodeRecursive(key, node.Left);
        }

        return GetNodeRecursive(key, node.Right);
    }

    public bool Contains(int key)
    {
        return GetNode(key) != null;
    }

     public List<int> InOrderKeys {
        get 
        {
             List<int> keys = new List<int>();
             InOrderKeyRecursive(Root, keys);
             return keys; 
        }
    }

    private void InOrderKeyRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if (node != null)
        {
            InOrderKeyRecursive(node.Left, keys);
            keys.Add(node.Key);
            InOrderKeyRecursive(node.Right, keys);
        }
    }

    public List<int> PreOrderKeys
    {
        get
        {
            List<int> keys = new List<int>();
            PreOrderRecursive(Root, keys);
            return keys;
        }
    }
    private void PreOrderRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if (node == null)
        {
            return;
        }

        keys.Add(node.Key);

        PreOrderRecursive(node.Left, keys);

        PreOrderRecursive(node.Right, keys);
    }

    public List<int> PostOrderKeys
    {
        get
        {
            List<int> keys = new List<int>();
            PostOrderRecursive(Root, keys);
            return keys;
        }
    }

    private void PostOrderRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if (node == null)
        {
            return;
        }

        PostOrderRecursive(node.Left, keys);

        PostOrderRecursive(node.Right, keys);

        keys.Add(node.Key);
    }

    

    /* ADVANCED METHODS and PROPERTIES */ 

    public int? MinKey => MinNode(Root)?.Key;

    public int? MaxKey => MaxNode(Root)?.Key;

    public Tuple<int, T>? Min
    {
        get
        {
            BinarySearchTreeNode<T>? node = MinNode(Root);
            if (node == null)
                return null;

            return Tuple.Create(node.Key, node.Value);
        }
    }

    public Tuple<int, T>? Max
    {
        get
        {
            BinarySearchTreeNode<T>? node = MaxNode(Root);
            if (node == null)
                return null;

            return Tuple.Create(node.Key, node.Value);
        }
    }

    public double? MedianKey 
    {
        get
        {
            List<int> keys = InOrderKeys;

            if (keys.Count == 0)
                return null;

            keys.Sort();

            int middle = keys.Count / 2;

            if (keys.Count % 2 == 1)
                return keys[middle];

            return (keys[middle - 1] + keys[middle]) / 2.0;
        }
    }
    

    private BinarySearchTreeNode<T> MaxNode(BinarySearchTreeNode<T> node)
    {
        if (node == null)
            return null;

        while (node.Right != null)
        {
            node = node.Right;
        }

        return node;
    }

    private BinarySearchTreeNode<T> MinNode(BinarySearchTreeNode<T> node)
    {
        if (node == null)
            return null;

        while (node.Left != null)
        {
            node = node.Left;
        }

        return node;
    }

    public int? NextKey(int key)
    {
        BinarySearchTreeNode<T>? current = GetNode(key);

        if (current == null)
            throw new KeyNotFoundException();

        if (current.Right != null)
        {
            return MinNode(current.Right)?.Key;
        }

        BinarySearchTreeNode<T>? parent = current.Parent;
        while (parent != null && parent.Right == current)
        {
            current = parent;
            parent = parent.Parent;
        }

        return parent?.Key;
    }

    public int? PrevKey(int key)
    {
        BinarySearchTreeNode<T>? current = GetNode(key);

        if (current == null)
            throw new KeyNotFoundException();

        if (current.Left != null)
        {
            return MaxNode(current.Left)?.Key;
        }

        BinarySearchTreeNode<T>? parent = current.Parent;
        while (parent != null && parent.Left == current)
        {
            current = parent;
            parent = parent.Parent;
        }

        return parent?.Key;
    }

    /// <summary>
    /// Return all keys between min and max (inclusive), in ascending order.
    /// Returns an empty list if no keys match, including when min is greater than max.
    /// </summary>
    /// <param name="min"> The minimum key</param>
    /// <param name="max">The maximum key</param>
    /// <returns></returns>
    public List<int> RangeSearch(int min, int max)
    {
        List<int> result = new List<int>();

        if (min > max)
        {
            return result; // Return empty list if min is greater than max
        }

        RangeSearchRecursive(Root, min, max, result);

        return result;
    }
    private void RangeSearchRecursive(
        BinarySearchTreeNode<T>? node,
        int min,
        int max,
        List<int> results)
    
    { 
        if (node == null)
        {
            return;
        }

        if (node.Key > min)
        {
            RangeSearchRecursive(node.Left, min, max, results);
        }

        if (node.Key >= min && node.Key <= max)
        {
            results.Add(node.Key);
        }

        if (node.Key < max)
        {
            RangeSearchRecursive(node.Right, min, max, results);
        }
    }

    
}


