using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;


public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private float movementX;
    private float movementY;
     public float speed = 0f;
     // winning & counting varaibles
     public int count;
     public TextMeshProUGUI countText;
     public GameObject winTextObject;
     // mudd deceleration varaibles
     
     private float normalDrag = 0f;
    public float mudDrag = 5f;

    private Renderer playerRenderer;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        normalDrag = rb.linearDamping;
         count = 0;
         SetCountText();
         winTextObject.SetActive(false);
            playerRenderer = GetComponent<Renderer>();
    }




    void OnMove(InputValue movementValue)
    {
       Vector2 movementVector = movementValue.Get<Vector2>();
       movementX = movementVector.x;
         movementY = movementVector.y;
    }
     void SetCountText()
    {
            countText.text =  "Count: " + count.ToString();
            
    }
        private void FixedUpdate()
    {
        Vector3 movement = new Vector3 (movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PickUp"))
        {
            other.gameObject.SetActive(false);  
            count = count + 1;
            SetCountText();
        }
        else if (other.gameObject.CompareTag("Mud"))
    {
        // Remember normal drag so we can reset it later
        normalDrag = rb.linearDamping; 
        
        // Make the ball heavy
        rb.linearDamping = mudDrag; 
    }
   
        
    }
       // When leaving the Mud Zone
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Mud"))
        {
            rb.linearDamping = normalDrag; // Return to normal speed
            rb.angularDamping = 0.05f; // Reset spin
        }
    }
     void OnCollisionEnter(Collision collision)
    {
          if(collision.gameObject.CompareTag("Obstacle"))
        {
            Renderer obstacleRenderer = collision.gameObject.GetComponent<Renderer>();
            if(obstacleRenderer != null )
            {
                obstacleRenderer.material.color = Color.red;
            }
        }
   
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
