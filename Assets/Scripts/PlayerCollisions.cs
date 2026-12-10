using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerCollisions : MonoBehaviour
{
    // Battery sound
    [SerializeField] AudioClip pickupCollectSound;
    
    // Door Animator
    [SerializeField] private GameObject door; // An open slo in the Inspector to drag the hinge object into 

    private Animator doorAnimator;

    // Door timer
    [Header("Door timer")]
    private bool startDoorTimer = false;
    private float doorTimer = 0.0f;
    [SerializeField] private float doorOpenTime = 3.0f;

    //Door sounds
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip doorShutSound;
    private new AudioSource audio; // Will hold the AudioSource Component

    private bool doorIsOpen = false; // To determine current state of door

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        doorAnimator = door.GetComponent<Animator>();
        audio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Run a door timer
        if(startDoorTimer)
        {
            doorTimer += Time.deltaTime;
        }

        // Automatically shut door after timer
        if(doorTimer >= doorOpenTime)
        {
            ShutDoor(); // This calls the custom method below

            doorTimer = 0.0f;
        }
    }

    // Collision detection
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.tag == "housedoor")
        {
            OpenDoor ();
        }
        if (hit.gameObject.tag == "housedoor" &&
            PickupCollect.pickupAmount >= 4)      
        {
            OpenDoor ();
        }
        // Check if the player hits an object with the houseDoor tag
        if (hit.gameObject.CompareTag("houseDoor"))
        {
            // print("Hit the door!");
            OpenDoor();
        }
        if (hit.gameObject.CompareTag("lava"))
        {
            SceneManager.LoadScene(2);
        }
        if (hit.gameObject.CompareTag("Temple"))
        {
            SceneManager.LoadScene(3);
        }
        else if(hit.gameObject.CompareTag("templeBlockage") && PickupCollect.pickupAmount < 2)
        {
            PickupCollect.hud.enabled = true;
            
            TextHints.message = "A mysterious force blocks the way. Find both keys to progress!";
            
            TextHints.textOn = true;
        }
    }

    // Custom open door method
    private void OpenDoor()
    {
       if(doorIsOpen)
       {
            audio.PlayOneShot(doorOpenSound);

            doorIsOpen = true;
       }
        

        // Set Animator parameters
        doorAnimator.SetBool("doorOpen", true);

        startDoorTimer = true;
    }

    // Custom shut door method
    private void ShutDoor()
    {
        if(doorIsOpen)
       {
            audio.PlayOneShot(doorShutSound);

            doorIsOpen = false;
       }

        // Set Animator parameters
        doorAnimator.SetBool("doorOpen", false);
    }

    // Pickup collision
    void OnTriggerEnter (Collider coll)
    {
        if(coll.gameObject.CompareTag("pickup"))
        {
            PickupCollect.pickupAmount++;

            audio.PlayOneShot(pickupCollectSound);

            Destroy(coll.gameObject);
        }
        if(coll.gameObject.CompareTag("templeBlockage") && PickupCollect.pickupAmount >= 2)
        {
            Destroy(coll.gameObject);
        }
    }
}
