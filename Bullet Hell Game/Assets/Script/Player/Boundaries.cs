using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boundaries : MonoBehaviour
{
    public Camera MainCamera;
    private Vector2 screenBounds;
    private float objectWidth;
    private float objectHeight;

    // Use this for initialization
    void Start()
        {
            objectWidth = transform.GetComponent<SpriteRenderer>().bounds.extents.x;
            objectHeight = transform.GetComponent<SpriteRenderer>().bounds.extents.y;
        }      

    void Update()
    {
        Vector3 viewPos = transform.position;
        Vector3 cameraPos = MainCamera.transform.position;

        float minX = cameraPos.x - MainCamera.aspect * MainCamera.orthographicSize + objectWidth;
        float maxX = cameraPos.x + MainCamera.aspect * MainCamera.orthographicSize - objectWidth;
        float minY = cameraPos.y - MainCamera.orthographicSize + objectHeight;
        float maxY = cameraPos.y + MainCamera.orthographicSize - objectHeight;
        
        Debug.Log("MinX: " + minX + ", MaxX: " + maxX);
        Debug.Log("MinY: " + minY + ", MaxY: " + maxY);

        viewPos.x = Mathf.Clamp(viewPos.x, minX, maxX);
        viewPos.y = Mathf.Clamp(viewPos.y, minY, maxY);

        transform.position = viewPos;
    }
}
