using UnityEditor.VersionControl;
using UnityEngine;

public class Pickup : MonoBehaviour
{   
    public GameObject item;
    public GameObject Particle;
    public GameObject Message;

    bool canPickup = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Update()
    {
        if (canPickup)
        {
            Message.SetActive(true);

        }
      if (canPickup && Input.GetKeyDown(KeyCode.E))
        {
            if (item != null)
            {
                item.SetActive(false);
                Particle.SetActive(false);
                Message.SetActive(false);

            }
}  
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) canPickup = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) canPickup = false;
    }
}