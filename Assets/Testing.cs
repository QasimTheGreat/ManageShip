using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using Unity.VisualScripting;
using UnityEngine;

public class Testing : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    private Grid<int> gtest;
    private void Start()
    {

        gtest = new Grid<int>(20, 40, 2f, Vector3.zero);
        //Pathfinding pfind = new Pathfinding();
        
    }

    // Update is called once per frame
    private void Update()
    {
        
    }


    private class HeatMapVisual {
        private Grid<int> grid;

        public HeatMapVisual(Grid<int> grid) {

            this.grid = grid;
            Vector3[] vertices;
            Vector2[] uv;
            int[] triangles;

            
        }

    }




}
