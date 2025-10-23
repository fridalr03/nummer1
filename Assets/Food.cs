using UnityEngine;

public class Food : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public GameObject videoPanel;
    public GameObject mathPanel;
    public GameObject madPanel;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void changeThat(string named0fPanel)
    {
        videoPanel.SetActive(named0fPanel == "Mathpanel");
        mathPanel.SetActive(named0fPanel == "Mad");
        madPanel.SetActive(named0fPanel == "Video");
    }
        
}
