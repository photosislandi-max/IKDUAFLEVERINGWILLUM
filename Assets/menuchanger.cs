using UnityEngine;

public class menuchanger : MonoBehaviour
{
    public GameObject videoPanel;
    public GameObject mathPanel;
    public GameObject kebabPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void changeThat(string nameOfPanel)
    {
        videoPanel.SetActive(nameOfPanel == "Video Menu");
        mathPanel.SetActive(nameOfPanel == "Math");
        kebabPanel.SetActive(nameOfPanel == "Ali kebab");
    }
}
