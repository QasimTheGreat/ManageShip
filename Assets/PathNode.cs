using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// represents a single node
/// </summary>
public class PathNode
{

    public Grid<PathNode> grid;
    public int x;
    public int y;
    public int gCost; // walking cost from start
    public int hCost; // heuristic cost to reach end 
    public int fCost; // g + h
                      //prioritise lower f values

    
    public PathNode cameFrom; // came from in order to reach this one
    public PathNode(Grid<PathNode> grid, int x, int y)
    {
        this.grid = grid;
        this.x = x;
        this.y = y;
        



    }


    public void CalculateFCost() {

        fCost = gCost + hCost;
    }
      
}
