using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameStateControl : MonoBehaviour
{
    public  static bool gamestart=false;
    public static bool idle = true;
    public static bool die = false;

    public static void run()
    {
        gamestart = true;
        idle = false;
    }
    public static void finish()
    {
        gamestart= false;
        die = true;

    }
    public static void re()
    {
        idle = true;
        gamestart = false;
    }
}
