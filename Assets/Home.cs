using UnityEngine;
using UnityEngine.UI;
using TMPro;



public class Home : MonoBehaviour
{
    public GameObject Choose;
    public GameObject Message;

    public TMP_Text Text;
    public TMP_Text MissText;
    public TMP_Text MisterText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Choose.SetActive(false);
        Message.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void Miss()
    {
        Choose.SetActive(false);
        Message.SetActive(true);
        Text.text = MissText.text;
    }

    public void Mister()
    {
        Choose.SetActive(false);
        Message.SetActive(true);
        Text.text = MisterText.text;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Choose.SetActive(true);
        }
    }
}