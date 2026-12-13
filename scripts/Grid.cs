using UnityEngine;
using System.Collections.Generic;
public class Grid : MonoBehaviour
{
    public Transform player; // I have used this to store the player object.
    public LayerMask unwalkableMask; // I have used this to store the unwalkableMask.
    public Vector2 gridWorldSize; // I have used this to store the size of the grid in the world.
    public float nodeRadius; // I have used this to store the radius of the node.
    Node[,] grid; // I have used this to store the grid of nodes.
    float nodeDiameter; // I have used this to store the diameter of the node.
    int gridSizeX, gridSizeY; // I have used this to store the size of the grid in the x and y directions.
    public List<Node> path; // I have used this to store the path that the player will follow.

    void Start()
    {
        nodeDiameter = nodeRadius * 2; // I have used this to calculate the diameter of the node.
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter); // I have used this to calculate the size of the grid in the x direction.
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter); // I have used this to calculate the size of the grid in the y direction.
        CreateGrid(); // I have used this to call the CreateGrid function.
    }

    void CreateGrid()
    {
        grid = new Node[gridSizeX, gridSizeY]; // I have used this to initialize the grid.
        Vector3 worldBottomLeft = transform.position - Vector3.right * gridWorldSize.x / 2 - Vector3.up * gridWorldSize.y / 2; // I have used this to calculate the bottom left corner of the grid.
        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++) // I have used this to loop through all the nodes in the grid.
            {
                Vector3 worldPoint = worldBottomLeft + Vector3.right * (x * nodeDiameter + nodeRadius) + Vector3.up * (y * nodeDiameter + nodeRadius); // I have used this to calculate the world position of the node.
                bool walkable = !(Physics2D.OverlapCircle(worldPoint, nodeRadius, unwalkableMask)); // I have used this to check if the node is walkable.
                grid[x, y] = new Node(walkable, worldPoint, x, y); // I have used this to create a new node and add it to the grid.
            }
        }
    }

    public Node NodeFromWorldPoint(Vector3 worldPosition) // I haver used this to get the node from the world position.
    {
        float percentX = (worldPosition.x + gridWorldSize.x /2) / gridWorldSize.x; // I have used this to calculate the x position of the node.
        float percentY = (worldPosition.y + gridWorldSize.y /2) / gridWorldSize.y; // I have used this to calculate the y position of the node.
        percentX = Mathf.Clamp01(percentX); // I have used this to clamp the x position of the node.
        percentY = Mathf.Clamp01(percentY); // I have used this to clamp the y position of the node.
        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX); // I have used this to calculate the x position of the node.
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY); // I have used this to calculate the y position of the node.
        return grid[x, y]; // I have used this to return the node at the x and y position.
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>(); // I have used this to store the neighbours of the node.
        for (int x = -1; x <= 1; x++) // I have used this to loop through all the neighbours of the node.
        {
            for (int y = -1; y <= 1; y++) // I have used this to loop through the neighbours of the node in the x direction.
            {
                if (x == 0 && y == 0) // I have used this to check if the node is the same as the current node.
                {
                    continue; // I have used this to skip the current node.
                }
                if (Mathf.Abs(x) + Mathf.Abs(y) > 1)
                {
                    continue; // I have used this to skip the diagonal neighbours.
                }
                int checkX = node.gridX + x; // I have used this to calculate the x position of the neighbour.
                int checkY = node.gridY + y; // I have used this to calculate the y position of the neighbour.
                if (checkX >= 0 && checkX < gridSizeX && checkY >= 0 && checkY < gridSizeY) // I have used this to check if the neighbour is within the grid.
                {
                    neighbours.Add(grid[checkX, checkY]); // I have used this to add the neighbour to the list of neighbours.
                }
            }
             
        }
        return neighbours; // I have used this to return the list of neighbours.
    }

 
    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, new Vector3(gridWorldSize.x, gridWorldSize.y, 1)); // I have used this to draw the grid in the scene view.
        if (grid != null) // I have used this to check if the grid is not null.
        {
            Node playerNode = NodeFromWorldPoint(player.position); // I have used this to get the node from the player position.
            foreach (Node n in grid) // I have used this to loop through all the nodes in the grid.
            {
                Gizmos.color = (n.walkable) ? Color.white : Color.red; // I have used this to set the color of the node.
                if (path != null) // I have used this to check if the path is not null.
                {
                    if (path.Contains(n)) // I have used this to check if the path contains the node.
                    {
                        Gizmos.color = Color.green; // I have used this to set the color of the node.
                    }
                }
                if (playerNode == n) // I have used this to check if the player node is the same as the current node.
                {
                    Gizmos.color = Color.cyan; // I have used this to set the color of the node.
                }
                Gizmos.DrawWireCube(n.worldPosition, Vector3.one * (nodeDiameter - 0.1f)); // I have used this to draw the node in the scene view.
            }
        }
    }
}
