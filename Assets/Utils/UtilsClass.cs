using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;


public class UtilsClass
{




        //Inspired by CodeMonkey
    public static TextMesh CreateWorldText(string text, Transform parent, Vector3 localPosition, 
                                                                        int fontSize, Color color, TextAnchor textAnchor, TextAlignment textAlignment, int sortingOrder) { 
         GameObject gameObject = new GameObject("World_Text", typeof(TextMesh));
        Transform transform = gameObject.transform;
        transform.SetParent(parent, false);
        transform.localPosition = localPosition;
        TextMesh tMesh = gameObject.GetComponent<TextMesh>();
        tMesh.alignment = textAlignment;
        tMesh.text = text;
        tMesh.fontSize = fontSize;
        tMesh.color = color;
        tMesh.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
        return tMesh;

    }



    
}
