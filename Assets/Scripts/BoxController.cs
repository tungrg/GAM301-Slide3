using UnityEngine;

public class BoxController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeSize()
    {
        transform.localScale = new Vector3(2f, 2f, 2f);
    }
    public void ChangeColor()
    {
        GetComponent<Renderer>().material.color = Color.red;
    }
}
