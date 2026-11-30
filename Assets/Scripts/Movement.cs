using System;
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
    private string currentLayer;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>(); 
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

    RaycastHit2D currentTile = Physics2D.Raycast(transform.position, new Vector3(0,0,1));
    if (currentTile.collider != null)
        {
            currentTileRenderer = currentTile.collider.GetComponent<TilemapRenderer>();
            Debug.Log(currentTileRenderer.sortingLayerID);
        }
}

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }


}
