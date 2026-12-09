public class Node
{
    public int Data { get; set; }
    public Node? Right { get; private set; }
    public Node? Left { get; private set; }

    public Node(int data)
    {
        this.Data = data;
    }

    public void Insert(int value)
    {
        // TODO Start Problem 1
        // Maintain the data, so the duplicate values never added to the tree
        if (value == Data)
        {
            // Insert to the left
            if (Left is null)
                Left = new Node(value);
            else
                Left.Insert(value);
        }
        else 
        {
            // Insert to the right
            if (Right is null)
                Right = new Node(value);
            else
                Right.Insert(value);
        }
    }

    public bool Contains(int value)
    {
        // TODO Start Problem 2
        // If value is equal to data so you found the value immediatly. Base Case. 
        if (value == Data)
            return true;

        if (value < Data)  
        // If left or right is null, there is nowhere to look, so it returns false
            return Left != null && Left.Contains(value);

        return Right != null && Right.Contains(value);
      }
    public int GetHeight()
    {
        // TODO Start Problem 4
        // GetHeight if left is not null
        int leftHeight = Left?.GetHeight() ?? 0;
        // GetHeight if right is not null
        int rightHeight = Right?.GetHeight() ?? 0;

        // Take the maximum between left and right height and plus 1 for the actual node
        return 1 + Math.Max(leftHeight, rightHeight); // Replace this line with the correct return statement(s)
    }
}