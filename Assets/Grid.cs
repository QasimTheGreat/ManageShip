

using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

//https://www.youtube.com/watch?v=waEsGu--9P8
public class Grid
{


    private int width;
    private int height;
    private int[,] gridArray;


    public Grid(int width, int height) {


        this.width = width;
        this.height = height;

        gridArray = new int[width, height];

        
        // cycles through array
        for (int x = 0; x < gridArray.GetLength(0); x++) {

            for (int y = 0; y < gridArray.GetLength(1); y++) { 

             Debug.Log("x " + x + " y " + y);

            }
        }

       
    }
    
}
