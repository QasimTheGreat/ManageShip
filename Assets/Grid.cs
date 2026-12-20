

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json.Serialization.Metadata;
using UnityEditor;
using UnityEngine;

//Add references to bibliography
//https://www.youtube.com/watch?v=waEsGu--9P8


/// <summary>
/// 
/// </summary>
/// <typeparam name="TGridObject"></typeparam>
public class Grid<TGridObject>
{
    // Constants for heat map maximum value and minimum value
    public const int maxValue = 100;
    public const int minValue = 0;


    // Generics can allow the Grid to be used with any object type

    private Grid<TGridObject> grid;
    private int width;
    private int height;
    private float cellSize;
    private TGridObject[,] gridArray;
    private TextMesh[,] debugtxta;
    private Vector3 originPos;

    public event EventHandler<OnGridValueChangedEventArgs> OnGridObjectChanged;
public class OnGridValueChangedEventArgs : EventArgs {
        public int x, y;

    }

    public Grid(Grid<TGridObject> t, int x, int g) {
        this.grid = t;
        this.width = x;
        this.height = g;

    }

    

    public Grid(int width, int height, float cellSize, Vector3 originPos) {
        this.width = width;
        this.height = height;
        this.cellSize = cellSize;
        this.originPos = originPos;

        gridArray = new TGridObject[width, height];
        debugtxta = new TextMesh[width, height];

   


        // cycles through array from x = 0 to grid horizonal length and y = 0 to grid vertical length
        for (int x = 0; x < gridArray.GetLength(0); x++)
        {
            for (int y = 0; y < gridArray.GetLength(1); y++)
            {
                Debug.Log("x " + x + " y " + y);
                debugtxta[x, y] = UtilsClass.CreateWorldText(
                    //text
                    gridArray[x, y]?.ToString(),
                    //parent
                    null,
                    //local position
                    GetWorldPosition(x, y) + new Vector3(cellSize, cellSize) * 5f,
                    //font size
                    20,
                    //Color
                    Color.grey,
                    //text anchor
                    TextAnchor.MiddleCenter,
                    
                    TextAlignment.Left, 20);
                Debug.DrawLine(GetWorldPosition(x, y), GetWorldPosition(x, y + 1), Color.white, 100f);

                Debug.DrawLine(
                    GetWorldPosition(x, y), 
   GetWorldPosition(x + 1, y), Color.white, 100f);
            }
        }


    }



    private Vector3 GetWorldPosition(int xPos, int yPos)
    {
        Debug.Log("WorldPosx" + (xPos - 25) + " WorldPosy" + (yPos + 20));
        //xPos of grid = xPos - 25
        //yPos of grid = yPos + 20
        return new Vector3(xPos - 25, yPos + 20) * cellSize + originPos;
    }



    // Converts world position into grid position
    private void GetXY(Vector3 worldPos, out int x, out int y)
    {
        x = Mathf.FloorToInt((worldPos - originPos).x / cellSize);
        y = Mathf.FloorToInt((worldPos - originPos).y / cellSize);
    }



    //Set Value
    public void SetValue(int x, int y, TGridObject value)
    {
        if (x >= 0 && y >= 0 && x < width && y < height)
        {
            gridArray[x, y] = value;
            debugtxta[x, y].text = gridArray[x, y]?.ToString();
        }
    }


    public void SetValue(Vector3 wPos, TGridObject value)
    {
        int x, y;
        GetXY(wPos, out x, out y);
        SetValue(x, y, value);
    }



    //Get Value
    public TGridObject GetGridValue(int x, int y)
    {
        if (x >= 0 && y >= 0 && x < width && y < height)
        {
            return gridArray[x, y];
        }
        else
        {
            return default(TGridObject);
        }
    }


    public TGridObject GetGridValue(Vector3 wPos)
    {
        int x, y;
        GetXY(wPos, out x, out y);
        return GetGridValue(x, y);
    }

    public int GetH() {
        return width;
    }


    public int GetV() {
        return height;
    }

}