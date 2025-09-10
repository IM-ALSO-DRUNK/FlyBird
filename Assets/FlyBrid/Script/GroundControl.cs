using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundControl : MonoBehaviour
{
    public GameObject obj1;
    public GameObject obj2;
    public static float speed=3;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(GameStateControl.gamestart)
        {
            obj1.transform.Translate(-speed * Time.deltaTime, 0, 0);
            obj2.transform.Translate(-speed * Time.deltaTime, 0, 0);
            if (obj1.transform.position.x <= -7f)
            {
                obj1.transform.position = new Vector3(6.9f, -4.36f, 0);
            }
            if (obj2.transform.position.x <= -7f)
            {
                obj2.transform.position = new Vector3(6.9f, -4.36f, 0);
            }
        }
        
    }
}
