using UnityEngine;

public class Safe : MonoBehaviour
{
    public GameObject particle1;
    public GameObject particle2;
    public GameObject Message;
     public GameObject Door ;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!particle1.activeSelf && !particle2.activeSelf)
        {
            Message.SetActive(true);
            Door.SetActive(false);
    }
}
}
