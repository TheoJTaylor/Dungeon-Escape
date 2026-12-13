using UnityEngine;
using System.Collections.Generic;
public class Node
{
    public bool walkable; // I have used this to declare if the node is walkable.
    public Vector3 worldPosition; // I have used this to store the world position of the node.
    public int gridX; // I have used this to store the x position of the node in the grid.
    public int gridY; // I have used this to store the y position of the node in the grid.
    public int gCost; // I have used this to store the cost of moving to the node from the starting node.
    public int hCost; // I have used this to store the cost of moving to the node from the target node.
    public Node parent; // I have used this to store the parent node of the current node.

    public Node(bool walkable, Vector3 _worldPosition, int _gridX, int _gridY) // I have used this constructor to initialize the node.
    {
        this.walkable = walkable; // I have used this to set the walkable variable to the value of the _walkable parameter.
        this.worldPosition = _worldPosition;// I have used this to set the worldPosition variable to the value of the _worldPos parameter.
        this.gridX = _gridX; // I have used this to set the gridX variable to the value of the _gridX parameter.
        this.gridY = _gridY; // I have used this to set the gridY variable to the value of the _gridY parameter.
        this.gCost = 0; // I have used this to set the gCost of the node to 0.
        this.hCost = 0; // I have used this to set the hCost of the node to 0.
        this.parent = null; // I have used this to set the parent of the node to null.
    }

       public List<Node> path; // I have used this to store the path.


    public int fCost // I have used this to calculate the fCost of the node.
    {
        get
        {
            return gCost + hCost; // I have used this to return the sum of the gCost and hCost of the node.
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is Node other)
        {
            return this.gridX == other.gridX && this.gridY == other.gridY;
        }
        return false; // I have used this to check if the object is a node and if the x and y positions are the same.
    }

    public override int GetHashCode()
    {
        return this.gridX.GetHashCode() ^ this.gridY.GetHashCode(); // I have used this to return the hash code of the node.
    }
}
