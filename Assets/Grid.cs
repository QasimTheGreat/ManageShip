

using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

//https://www.youtube.com/watch?v=waEsGu--9P8
public class Grid
{


    private int width;
    private int height;
    private float cellSize;
    private int[,] gridArray;
    private TextMesh[,] debugtxta;
    private Vector3 originPos;



    public Grid(int width, int height, float cellSize, Vector3 originPos) {


        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPos = originPos;

        gridArray = new int[width, height];
        debugtxta = new TextMesh[width, height];

        // cycles through array from x = 0 to grid horizonal length and y = 0 to grid vertical length
        for (int x = 0; x < gridArray.GetLength(0); x++) {

            for (int y = 0; y < gridArray.GetLength(1); y++) {

                //Debug.Log("x " + x + " y " + y);
                debugtxta[x, y] = UtilsClass.CreateWorldText(
                    
                    gridArray[x, y].ToString(), 
                
                    null, 
    
                    GetWorldPosition(x, y) + new Vector3(cellSize, cellSize) * 5f, 
                    
                    20, 
                
                    Color.grey, 

                    TextAnchor.MiddleCenter, 
        
                    TextAlignment.Left, 20);




                
                Debug.DrawLine(

                    GetWorldPosition(x, y), 
                
                        GetWorldPosition(x, y + 1), Color.white, 100f);





                Debug.DrawLine(

                    GetWorldPosition(x, y),

                        GetWorldPosition(x + 1, y), Color.white, 100f);
            }
        }


    }


    
    private Vector3 GetWorldPosition(int xPos, int yPos) {
        Debug.Log("WorldPosx" + (xPos - 25) + " WorldPosy" + (yPos + 20));
         //xPos of grid = xPos - 25
         //yPos of grid = yPos + 20
        return new Vector3(xPos - 25, yPos + 20) * cellSize + originPos;

    }



    // Converts world position into grid position
    private void GetXY(Vector3 worldPos, out int x, out int y) {


        x = Mathf.FloorToInt((worldPos - originPos).x / cellSize);
        y = Mathf.FloorToInt((worldPos - originPos).y / cellSize);
    }


    public void SetValue(int x, int y, int value)
    {
        if (x >= 0 && y >= 0 && x < width && y < height) {
            gridArray[x, y] = value;
            debugtxta[x, y].text = gridArray[x, y].ToString();

}
        
    }


    public void SetValue(Vector3 wPos, int value)
    {
        int x, y;
        GetXY(wPos, out x, out y);
        SetValue(x, y, value);
    }



}
