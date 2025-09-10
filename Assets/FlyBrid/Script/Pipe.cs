using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipe : MonoBehaviour
{
    
    float speed=GroundControl.speed;
    float camerawidth;
    // Start is called before the first frame update
    void Start()
    {
        
        camerawidth = Screen.width * 1f / Screen.height * Camera.main.orthographicSize;
    }

    // Update is called once per frame
    void Update()
    {
        if(GameStateControl.gamestart)
        {
            this.transform.Translate(-speed * Time.deltaTime, 0, 0,Space.World);
            if(this.transform.position.x< -camerawidth-1)
            {
                GameObject.Destroy(gameObject);
            }
        }
    }
}
