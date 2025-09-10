using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ButtonControl : MonoBehaviour
{
    public Button button;
    public Button button1;
    void Start()
    {
        button.onClick.AddListener(run);
        button1.onClick.AddListener(over);
    }

    // Update is called once per frame
    void Update()
    {
        if(GameStateControl.die)
        {
            button1.gameObject.SetActive(true);
        }
    }
    void run()
    {
        GameStateControl.run();
        GameObject.Find("Button").SetActive(false);


    }
    void over()
    {
        
    }
    
}
