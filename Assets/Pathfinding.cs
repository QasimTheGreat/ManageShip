using NUnit.Framework.Internal;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Hierarchy;
using Unity.VisualScripting;
using UnityEditor.Tilemaps;
using UnityEditor.UI;
using UnityEngine;

// 
public class Pathfinding
{


    private const int MOVESTRAIGHTCOST = 10;
    private const int MOVEDIAGONALCOST = 14;

    private Grid<PathNode> grid;
    private List<PathNode> openList; //all nodes queued. seen but not yet processed
    private List<PathNode> closedList; //nodes that have already been searched



    public List<PathNode> FindPath(int startH, int startV, int endH, int endV)
    {

        PathNode startN = grid.GetGridValue(startH, startV);
        PathNode endN = grid.GetGridValue(endH, endV);
        openList = new List<PathNode> { startN };
        closedList = new List<PathNode> { endN };


        // through grid
        for (int x = 0; x < grid.GetH(); x++)
        {
            for (int y = 0; y < grid.GetV(); y++)
            {
                // path node set to current position
                PathNode pathNode = grid.GetGridValue(x, y);
                // 
                pathNode.gCost = int.MaxValue; // set initial gcost to max
                pathNode.CalculateFCost();
                pathNode.cameFrom = null;
            }
        }

        startN.gCost = 0;
        startN.hCost = CalculateDistanceCost(startN, endN);
        startN.CalculateFCost();
        while (openList.Count > 0)
        {
            PathNode currentNode = GetLowestFCost(openList);
            if (currentNode == endN) {

                return CalculatePath(currentNode);
                
            }
            openList.Remove(currentNode);
            closedList.Add(currentNode);
            foreach (PathNode neighbouringN in GetNeighbours(currentNode)) {
                if (closedList.Contains(neighbouringN)) continue;


                int tentativeg = currentNode.gCost + CalculateDistanceCost(currentNode, neighbouringN);
                if (tentativeg < neighbouringN.gCost) { 
            
       
                }

            }
        }
        return default;
    }


    private List<PathNode> CalculatePath(PathNode endNode) {

        return null;
        }





    public PathNode GetNode(int a, int b) {

        return grid.GetGridValue(a, b);
    }

    private List<PathNode> GetNeighbours(PathNode c) {
        List<PathNode> neightbourList = new List<PathNode>();
        //West
        if (c.x - 1 >= 0) {
           

            neightbourList.Add(GetNode(c.x - 1, c.y));
            
            //West south
            if (c.y - 1 >= 0)
            {


                neightbourList.Add(GetNode(c.x - 1, c.y));
            }

            //West north
            if (c.y + 1 >= 0)
            {


                neightbourList.Add(GetNode(c.x - 1, c.y + 1));
            }
        }
        

        //East
        if (c.x + 1 >= 0)
        {


            neightbourList.Add(GetNode(c.x + 1, c.y));


            //East 
            if (c.y - 1 >= 0)
            {
                neightbourList.Add(GetNode(c.x + 1, c.y - 1));
            }

            //East north
            if (c.y + 1 >= 0)
            {
                neightbourList.Add(GetNode(c.x + 1, c.y + 1));
            }
        }

   
        //N
        if (c.y + 1 >= 0)
        {
            neightbourList.Add(GetNode(c.x, c.y + 1));

           
        }
        //S
        if (c.y - 1 >= 0)
        {
            neightbourList.Add(GetNode(c.x, c.y - 1));
        }


        return neightbourList;
    }


 
    public PathNode GetLowestFCost(List<PathNode> d) {
        PathNode lowestFCostNode = d[0];
        for (int i = 1; i < d.Count; i++) {

            if (d[i].fCost < lowestFCostNode.fCost)
            {
                lowestFCostNode = d[i];
            }
            else { 

                
            }
        }
      return lowestFCostNode;
                    
         }

        
    
    public Pathfinding(int width, int height) {
       // grid = new Grid<PathNode>(width, height, 10f, Vector3.zero, (Grid<PathNode> g, int x, int y) => new PathNode(g, x, y));
    }
   


    private int CalculateDistanceCost(PathNode a, PathNode b) {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs(a.y - b.y);
        int remaining = Mathf.Abs(xDistance - yDistance);


        return MOVEDIAGONALCOST * Mathf.Min(xDistance, yDistance) + +remaining;
    }
   

}
