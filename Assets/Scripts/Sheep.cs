using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Timeline.TimelinePlaybackControls;

public class Sheep : MonoBehaviour
{
    public float runSpeed;
    public float gotHayDestroyDelay;

    public float dropDestroyDelay;

    public string sheepType;
    private HayMachine hayMachine;
    public Material regularMat;
    public Material powerupMat;

    private Collider myCollider; 
    private Rigidbody myRigidbody;

    private bool hitByHay;

    private SheepSpawner sheepSpawner;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myCollider = GetComponent<Collider>();
        myRigidbody = GetComponent<Rigidbody>();
        hayMachine = FindAnyObjectByType<HayMachine>();

        hayMachine.countText.text = "Points: " + hayMachine.count.ToString();
    }

    public void SetSheepType(string newType)
    {
        sheepType = newType;
        Renderer sheepRenderer = GetComponentInChildren<Renderer>();

        if (sheepType == "Powerup")
        {
            sheepRenderer.material = powerupMat;
        }
        else
        {
            sheepRenderer.material = regularMat;
        }
    }

    // Update is called once per frame
    void Update()
    {   
        if(sheepType == "Fast")
        {
            transform.Translate(Vector3.forward * runSpeed*2 * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector3.forward * runSpeed * Time.deltaTime);
        }
        if(hitByHay == true)
        {
            transform.Rotate(-500.0f * Time.deltaTime, 0.0f, 0.0f);
        }


    }

    private void HitByHay()
    {
        sheepSpawner.RemoveSheepFromList(gameObject);
        hitByHay = true;
        runSpeed = 0;
        myRigidbody.isKinematic = false;

        if (sheepType == "Powerup")
        {
            hayMachine.pwupTimer = hayMachine.pwupDuration;
        }
        else{ 
            myRigidbody.AddForce(0, 20, 50, ForceMode.Impulse);
        }

        hayMachine.count = hayMachine.count+1;
        hayMachine.countText.text = "Points: " + hayMachine.count.ToString();
        Destroy(gameObject, gotHayDestroyDelay);

    }

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Hay") && !hitByHay) 
        {
            Destroy(other.gameObject); 
            HitByHay(); 
        }
        else if (other.CompareTag("DropSheep"))
        {
            Drop();
        }

    }
    private void Drop()
    {
        sheepSpawner.RemoveSheepFromList(gameObject);
        myRigidbody.isKinematic = false; 
        myCollider.isTrigger = false; 
        Destroy(gameObject, dropDestroyDelay); 
    }
    public void SetSpawner(SheepSpawner spawner)
    {
        sheepSpawner = spawner;
    }


}
