
using UnityEngine;
using UnityEngine.InputSystem;

public class Playermovments : MonoBehaviour
{
    public Transform Player;
    
    public float playerpos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }

    
    // Update is called once per frame
    void Update()
    {

        if (Keyboard.current.aKey.isPressed)
        {
            Player.transform.position = new Vector3(-5, 0.09f, -10);
        }
        if (Keyboard.current.sKey.isPressed)
        {
            Player.transform.position = new Vector3(0, 0.09f, -10);
        }
        if (Keyboard.current.dKey.isPressed)
        {
            Player.transform.position = new Vector3(5, 0.09f, -10);
        }
       
    }

}