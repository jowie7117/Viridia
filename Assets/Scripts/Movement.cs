using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Movement : MonoBehaviour
{
    
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float deceleration = 25f;
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float verticalMultiplier = 0.75f;
    private Rigidbody2D rb;
    Vector2 moveInput;
    private SpriteRenderer sr;
    private TilemapRenderer currentTileRenderer;
    private int currentTileLayer;
    private int currentLayer;
    private TileBase currentTile;
    private List<string> layerList;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>(); 
        layerList = new List<string>();

        layerList.Add("-3");
        layerList.Add("-2");
        layerList.Add("-1");
        layerList.Add("Main Ground");
        layerList.Add("+1");
        layerList.Add("+2");
        layerList.Add("+3");
        layerList.Add("+4");
    }

    void FixedUpdate()
{
    Vector2 targetVelocity = new Vector2(
        moveInput.x,
        moveInput.y * verticalMultiplier
    ) * speed;

    targetVelocity = Vector2.ClampMagnitude(targetVelocity, speed);

    float rate = moveInput == Vector2.zero ? deceleration : acceleration;

    rb.linearVelocity = Vector2.MoveTowards(
        rb.linearVelocity,
        targetVelocity,
        rate * Time.fixedDeltaTime
    );

    currentLayer = layerList.IndexOf(sr.sortingLayerName);

    RaycastHit2D layerRaycast = Physics2D.Raycast(transform.position, new Vector3(0,0,1));
    if (layerRaycast.collider != null)
        {
            Tilemap tilemap = layerRaycast.collider.GetComponent<Tilemap>();
            if (tilemap != null)
            {
                Vector3Int cell = tilemap.WorldToCell(layerRaycast.point);
                currentTile = tilemap.GetTile(cell);
                if (currentTile != null)
                {
                    currentTileRenderer = layerRaycast.collider.GetComponent<TilemapRenderer>();
                    currentTileLayer = layerList.IndexOf(currentTileRenderer.sortingLayerName);
                    if (currentTile.name == "003-left")
                    {
                        Debug.Log("TileLayer: " + currentTileLayer + " PlayerLayer: " + currentLayer);
                        if (currentLayer == currentTileLayer)
                        {
                            currentLayer = currentTileLayer + 1;
                        } 
                        else if (currentLayer == currentTileLayer - 1)
                        {
                            currentLayer = currentTileLayer;
                        }

                        sr.sortingLayerName = layerList[currentLayer];
                    }
                    
                }
            }
        }
}

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }


}
