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
    private Collider2D playerCollider;
    private Collider2D tileMapCollider;
    private Collider2D oldTileCollider;
    private Collider2D tileCollider;
    private int currentTileLayer;
    private int currentLayer;
    private TileBase currentTile;
    private List<string> layerList;
    private bool changeLayer = false;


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

        playerCollider = GetComponent<Collider2D>();
        playerCollider.enabled = false;
        RaycastHit2D tileRaycast = Physics2D.Raycast(transform.position, new Vector3(0,0,1));
        tileCollider = tileRaycast.collider;
        Physics2D.IgnoreCollision(playerCollider, tileCollider, true);
        playerCollider.enabled = true;
        Physics2D.IgnoreCollision(playerCollider, GameObject.Find("Stairsmap").GetComponent<Collider2D>(), true);
        oldTileCollider = tileCollider;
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

     GameObject.Find("Main Camera").transform.position = gameObject.transform.position + new Vector3(0, 0, -10);

    currentLayer = layerList.IndexOf(sr.sortingLayerName);

    RaycastHit2D tileRaycast = Physics2D.Raycast(gameObject.transform.position + new Vector3(0,0,1), new Vector3(0,0,1));
    if (tileRaycast)
    {
        tileCollider = tileRaycast.collider;
        Debug.DrawRay(transform.position, new Vector3(0,0,1) * 20, Color.red);
        currentTileRenderer = tileCollider.GetComponent<TilemapRenderer>();
        currentTileLayer = layerList.IndexOf(currentTileRenderer.sortingLayerName);
        Debug.Log(tileCollider.name);
        if (tileCollider.name == "Stairsmap"){
            if (oldTileCollider.name != "Stairsmap")
                {
                    Physics2D.IgnoreCollision(playerCollider, oldTileCollider, false);
                }
            changeLayer = true;
            playerCollider.enabled = false;
        }    
        else if (changeLayer)
        {
            Physics2D.IgnoreCollision(playerCollider, tileCollider, true);
            sr.sortingLayerName = layerList[currentTileLayer + 1];   
            changeLayer = false;
            playerCollider.enabled = true;
            oldTileCollider = tileCollider;
        }
    }
}

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }
}