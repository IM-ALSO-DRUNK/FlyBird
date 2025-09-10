using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeCreate : MonoBehaviour
{
    float pos;
    public float interval=2.0f;
    bool flag=false;
    GameObject obj;
    // Start is called before the first frame update
    void Start()
    {
        
        obj = Resources.Load<GameObject>("Prefabs/pipeobject");
        
        
        
        Debug.Log("在摄影机中，高是固定的，而宽是按照宽高比还计算的，而Camera.main.orthographicSize作用是，把miancamera这个摄影机的高的一半来显示出来");
    }

    // Update is called once per frame
    void Update()
    {
        if(flag==false&&GameStateControl.gamestart==true)
        {
            InvokeRepeating("create", 0, interval);
            flag = true;
        }
        if(GameStateControl.gamestart == false&&flag == true )
        {
            CancelInvoke("create");
            flag = false;
        }
        
    }
    void create()
    {
        pos = UnityEngine.Random.Range(-2.2f, 4f);
        var newobj = GameObject.Instantiate(obj);
        newobj.transform.position = new Vector3(3.5f, pos, 0);
    }
}
