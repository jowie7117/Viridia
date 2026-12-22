using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class Movement : MonoBehaviour
{
    private Conversations Conversations;
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float deceleration = 25f;
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float verticalMultiplier = 0.75f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private SpriteRenderer sr;
    private TilemapRenderer currentTileRenderer;
    private Collider2D playerCollider;
    private Collider2D tileCollider;
    private int currentTileLayer;
    [SerializeField] private List<string> layerList;
    [SerializeField] private List<GameObject> alwaysCollide;
    private List<Collider2D> alwaysCollideColliders = new List<Collider2D>();
    [SerializeField] private List<GameObject> neverCollide;
    private List<Collider2D> neverCollideColliders = new List<Collider2D>();
    private List<Collider2D> colliders = new List<Collider2D>();
    private bool changeLayer = false;
    private bool collisionEnabled = true;
    [SerializeField] private List<GameObject> Stairsmaps;
    private List<Collider2D> StairsmapsColliders = new List<Collider2D>();


    void Awake()
    {
        Conversations = GetComponent<Conversations>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>(); 

        playerCollider = GetComponent<Collider2D>();
        playerCollider.enabled = false;
        RaycastHit2D tileRaycast = Physics2D.Raycast(transform.position, new Vector3(0,0,1));
        tileCollider = tileRaycast.collider;
        Physics2D.IgnoreCollision(playerCollider, tileCollider, true);
        playerCollider.enabled = true;

        if (Stairsmaps.Count > 0){
            foreach (GameObject Stairsmap in Stairsmaps){
                Physics2D.IgnoreCollision(playerCollider, Stairsmap.GetComponent<Collider2D>(), true);
                StairsmapsColliders.Add(Stairsmap.GetComponent<Collider2D>());
            }
        }
        if (neverCollide.Count > 0){
            for (int i = 0; i < neverCollide.Count; i++){
                Physics2D.IgnoreCollision(playerCollider, neverCollide[i].GetComponent<Collider2D>());
            }

            foreach(GameObject notColliding in neverCollide)
            {
                neverCollideColliders.Add(notColliding.GetComponent<Collider2D>());
            }
        }

        if (alwaysCollide.Count > 0){
            foreach(GameObject colliding in alwaysCollide)
            {
                alwaysCollideColliders.Add(colliding.GetComponent<Collider2D>());
            }
        }
    }

    void FixedUpdate()
    {
        if (!Conversations.inDialogue){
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

            RaycastHit2D tileRaycast = Physics2D.Raycast(gameObject.transform.position + new Vector3(0,0,1), new Vector3(0,0,1));
            if (tileRaycast)
            {
                tileCollider = tileRaycast.collider;
                Debug.DrawRay(transform.position, new Vector3(0,0,1) * 20, Color.red);
                currentTileRenderer = tileCollider.GetComponent<TilemapRenderer>();
                currentTileLayer = layerList.IndexOf(currentTileRenderer.sortingLayerName);
                if (StairsmapsColliders.Contains(tileCollider)){
                    if (collisionEnabled){
                        PlayerCollision(false);
                    }

                    changeLayer = true;
                }    
                else if (changeLayer)
                {
                    if (!collisionEnabled){
                        PlayerCollision(true);
                    }
                    Physics2D.IgnoreCollision(playerCollider, tileCollider, true);
                    sr.sortingLayerName = layerList[currentTileLayer + 1];   
                    changeLayer = false;
                }
            }
        }
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void PlayerCollision(bool enabled)
    {
        if (!Conversations.inDialogue){
            Collider2D[] allColliders = GameObject.Find("Grid").GetComponentsInChildren<Collider2D>();
            foreach(Collider2D colliderList in allColliders)
            {
                if (!alwaysCollideColliders.Contains(colliderList) && !neverCollideColliders.Contains(colliderList) && !StairsmapsColliders.Contains(colliderList))
                {
                    colliders.Add(colliderList);
                }
            }
            
                if (enabled)
                {
                    collisionEnabled = true;
                    foreach (Collider2D collider in colliders){
                    Physics2D.IgnoreCollision(playerCollider, collider, false);
                    }
                } 
            
                else
                {
                    collisionEnabled = false;
                    foreach (Collider2D collider in colliders){
                    Physics2D.IgnoreCollision(playerCollider, collider, true);
                    }
                }
        }
    }
}