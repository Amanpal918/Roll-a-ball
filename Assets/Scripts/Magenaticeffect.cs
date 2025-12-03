using UnityEngine;
using System.Collections;
public class Magenaticeffect : MonoBehaviour
{
    [Header("setting")]
    public float magnetDuration = 5.0f;
    public float magnetRadius = 5.0f;
    public float pullSpeed = 10.0f;
    private bool isMagnetActive = false;
    public Color magnetcolor = Color.blue;
    private Color Originalcolor;
     private Renderer playerRenderer;
    void Start()
    {
        playerRenderer = GetComponent<Renderer>();
        if(playerRenderer != null)
        {
            Originalcolor = playerRenderer.material.color;
        }
    }

    // Update is called once per frame
    void Update()
    {

        if (isMagnetActive)
        {
           ApplyMagnetForce();

        }
    }
      void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("MagnetPowerUp"))
        {
            other.gameObject.SetActive(false);
            StartCoroutine(ActivateMagnet());
        }
    }
     IEnumerator ActivateMagnet()
    {
        isMagnetActive = true;
        Debug.Log("Magnet Power-Up Activated!");
         if(playerRenderer != null)
         {
            playerRenderer.material.color = magnetcolor;
        }

        yield return new WaitForSeconds(magnetDuration);

        isMagnetActive = false;
        Debug.Log("Magnet Deactivated.");
        if(playerRenderer != null)
         {
            playerRenderer.material.color = Originalcolor;
        }

    }
     void ApplyMagnetForce()
    {
        Collider [] colliders = Physics.OverlapSphere(transform.position, magnetRadius);
        foreach (Collider nearbyObject in colliders)
        {
            // We only want to pull "Pick Ups", not walls or the floor!
            if (nearbyObject.CompareTag("PickUp")) 
            {
                // Calculate the pull step
                float step = pullSpeed * Time.deltaTime;

                // Move the object toward the player
                nearbyObject.transform.position = Vector3.MoveTowards(
                    nearbyObject.transform.position, // Current Position
                    transform.position,              // Target Position (The Player)
                    step                             // Speed
                );
            }
        }
    }
}

