using UnityEngine;
using System.Collections.Generic;
using TMPro;
public class Enemy_movement : MonoBehaviour
{
    public Transform target; // I have used this to store the target object.
    public float speed = 5f; // I have used this to store the speed of the enemy.
    public Grid grid; // I have used this to store the grid script.
    List<Node> path = new List<Node>(); // I have used this to store the path that the enemy will follow.
    private bool gamestarted = false; // I have used this to declare if the game has started.
    private Vector3 previousposition; // I have used this to store the previous position of the target.
    private Timer timer;
    private Animator animator; // I have used this to store the animator component of the enemy.
    private SpriteRenderer spriteRenderer; // I have used this to store the sprite renderer component of the enemy.
   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = FindObjectOfType<Timer>(); // I have used this to get the timer component.
       
        if (grid == null) // I have used this to check if the grid is null.
        {
            grid = Object.FindFirstObjectByType<Grid>(); // I have used this to get the grid script from the grid object.
        }
        previousposition = target.position; // I have used this to set the previous position to the target position.
        animator = GetComponent<Animator>(); // I have used this to get the animator component of the enemy.
        spriteRenderer = GetComponent<SpriteRenderer>(); // I have used this to get the sprite renderer component of the enemy.
    }

    // Update is called once per frame

    void Update()
    {
        if (!gamestarted && target.position != previousposition) // I have used this to check if the game has started and the target position has changed.
        {
            gamestarted = true; // I have used this to set the gamestarted variable to true.
        }
        if (gamestarted == true) // I have used this to check if the game has started.
        {
            timer.starttimer();
            FindPath(transform.position, target.position); // I have used this to find the path from the enemy to the target.
            MoveAlongPath(); // I have used this to move the enemy along the path.
        }
            previousposition = target.position; // I have used this to set the previous position to the target position.
    }

    void FindPath(Vector3 startPos, Vector3 targetPos) // I have used this to find the path from the start position to the target position.
    {
        Node startNode = grid.NodeFromWorldPoint(startPos); // I have used this to get the node from the start position.
        Node targetNode = grid.NodeFromWorldPoint(targetPos); // I have used this to get the node from the target position.
        List<Node> openSet = new List<Node>(); // I have used this to store the nodes that need to be evaluated.
        HashSet<Node> closedSet = new HashSet<Node>(); // I have used this to store the nodes that have been evaluated.
        openSet.Add(startNode); // I have used this to add the start node to the open set.
        while (openSet.Count > 0) 
        {
            Node currentNode = openSet[0]; // I have used this to get the current node.
            for (int i = 1; i < openSet.Count; i++) // I have used this to loop through all the nodes in the open set.
            {
                if (openSet[i].fCost < currentNode.fCost || openSet[i].fCost == currentNode.fCost && openSet[i].hCost < currentNode.hCost) // I have used this to check if the fCost of the current node is greater than the fCost of the node in the open set.
                {
                    currentNode = openSet[i]; // I have used this to set the current node to the node in the open set.
                }
            }
            openSet.Remove(currentNode); // I have used this to remove the current node from the open set.
            closedSet.Add(currentNode); // I have used this to add the current node to the closed set.
            if (currentNode == targetNode) // I have used this to check if the current node is the target node.
            {
                RetracePath(startNode, targetNode); // I have used this to retrace the path from the start node to the target node.
                return;
            }
            foreach (Node neighbour in grid.GetNeighbours(currentNode)) // I have used this to loop through all the neighbours of the current node.
            {
                if (!neighbour.walkable || closedSet.Contains(neighbour)) // I have used this to check if the neighbour is walkable and not in the closed set.
                {
                    continue; // I have used this to skip the neighbour.
                }
                int newMovementCostToNeighbour = currentNode.gCost + GetDistance(currentNode, neighbour); // I have used this to calculate the new movement cost to the neighbour.
                if (newMovementCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour)) // I have used this to check if the new movement cost to the neighbour is less than the gCost of the neighbour or the neighbour is not in the open set.
                {
                    neighbour.gCost = newMovementCostToNeighbour; // I have used this to set the gCost of the neighbour to the new movement cost.
                    neighbour.hCost = GetDistance(neighbour, targetNode); // I have used this to set the hCost of the neighbour to the distance to the target node.
                    neighbour.parent = currentNode; // I have used this to set the parent of the neighbour to the current node.
                    if (!openSet.Contains(neighbour)) // I have used this to check if the neighbour is not in the open set.
                    {
                        openSet.Add(neighbour); // I have used this to add the neighbour to the open set.
                    }
                }
            }
        }
    }

    void RetracePath(Node startNode, Node endNode) // I have used this to retrace the path from the start node to the end node.
    {
        path.Clear(); // I have used this to clear the path.
        Node currentNode = endNode; // I have used this to set the current node to the end node.
        while (currentNode != startNode) // I have used this to loop through all the nodes in the path.
        {
            path.Add(currentNode); // I have used this to add the current node to the path.
            currentNode = currentNode.parent; // I have used this to set the current node to the parent of the current node.
        }
        path.Reverse(); // I have used this to reverse the path.
        grid.path = path; // I have used this to set the path in the grid script.
    }

    int GetDistance(Node nodeA, Node nodeB) // I have used this to calculate the distance between two nodes.
    {
        int dstX = Mathf.Abs(nodeA.gridX - nodeB.gridX); // I have used this to calculate the x distance between the nodes.
        int dstY = Mathf.Abs(nodeA.gridY - nodeB.gridY); // I have used this to calculate the y distance between the nodes.
        if (dstX > dstY) // I have used this to check if the x distance is greater than the y distance.
        {
            return 14 * dstY + 10 * (dstX - dstY); // I have used this to return the distance between the nodes.
        }
        return 14 * dstX + 10 * (dstY - dstX); // I have used this to return the distance between the nodes.
    }

    void MoveAlongPath()
    {
        if (path.Count > 0) // I have used this to check if the path is not empty.
        {
            Node targetNode = path[0]; // I have used this to get the target node.
            Vector3 targetPosition = targetNode.worldPosition; // I have used this to get the target position.
            targetPosition.z = transform.position.z; // I have used this to set the y position of the target position to the y position of the enemy.
            Vector3 direction = (targetPosition - transform.position). normalized; // I have used this to calculate the direction to the target position.
            if (direction.x > 0)
            {
                spriteRenderer.flipX = false; // I have used this to flip the sprite to the right.
            }
            else if (direction.x < 0)
            {
                spriteRenderer.flipX = true; // I have used this to flip the sprite to the left.
            }
            
            if(direction.magnitude > 0)
            {
                animator.SetBool("isMoving", true); // I have used this to set the isMoving parameter in the animator to true.
            }
            else
            {
                animator.SetBool("isMoving", false); // I have used this to set the isMoving parameter in the animator to false.
            }
            transform.Translate(direction * speed * Time.deltaTime, Space.World); // I have used this to move the enemy towards the target position using the rigidbody.

            if (Vector3.Distance(transform.position, targetPosition) < 0.2f) // I have used this to check if the enemy has reached the target position.
            {
                path.RemoveAt(0); // I have used this to remove the target node from the path.
            }
        }
        else
        {
            animator.SetBool("isMoving", false); // I have used this to set the isMoving parameter in the animator to false.
        }
    }

}
