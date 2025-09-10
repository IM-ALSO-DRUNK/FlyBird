using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BirdControl : MonoBehaviour
{
    [Range(0,10)]
    [Tooltip("滑动的速度")]
    public float R = 5f;

    private Vector3 vec;

    private float num=0;


    //以下为游戏状态下的小鸟运动的相应数值
    [Tooltip("重力加速度")]
    public float Ga = -29.43f;
    [Tooltip("物体加速度")]
    public Vector3 Na = Vector3.zero;

    public float Maxspeed=-10;

    public float rotatespeed = 45;

    public float rotatez = 0;


    Rigidbody2D body;
    // Start is called before the first frame update
    void Start()
    {
        vec = this.transform.position;
        body =GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameStateControl.idle)
        {
            num += R * Time.deltaTime;
            this.transform.position =vec+new Vector3(0,Mathf.Sin(num),0);

        }
        
        
            if(Input.GetMouseButtonDown(0)&& GameStateControl.gamestart)
            {
                Na.y = Mathf.Sqrt(-Ga*2*1f);
                rotatez = 45;
                
            }
            if(!GameStateControl.idle&&!GameStateControl.die) //if (!GameStateControl.idle) GameStateControl.gamestart
        {
            if (this.transform.position.y > -3f)//-3.332414f
            {
                if (Na.y > Maxspeed)
                {
                    Na.y += Ga * Time.deltaTime;
                }
                rotatez -= rotatespeed * Time.deltaTime;
                rotatez = Mathf.Max(rotatez, -45);
                
                this.transform.Translate(0, Na.y * Time.deltaTime, 0, Space.World);//body.MovePosition(p)
                
            }
        }
            

        



        this.transform.eulerAngles = new Vector3(0, 0, rotatez);
    }
   
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameStateControl.finish();
        if (collision.gameObject.CompareTag("pipe"))
        {



        }
    }
    private void FixedUpdate()
    {
        if (GameStateControl.die)
        {
            Vector2 p = body.position;
            p.y -= 6 * Time.deltaTime;
            body.MovePosition(p);
            
        }
    }
}
