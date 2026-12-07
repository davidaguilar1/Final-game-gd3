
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

        if (Keyboard.current.aKey.isPressed|| Keyboard.current.leftArrowKey.isPressed)
        {
            Player.transform.position = new Vector3(-5, 1f, -10);
        }
        if (Keyboard.current.sKey.isPressed|| Keyboard.current.downArrowKey.isPressed)
        {
            Player.transform.position = new Vector3(0, 1f, -10);
        }
        if (Keyboard.current.dKey.isPressed|| Keyboard.current.rightArrowKey.isPressed)
        {
            Player.transform.position = new Vector3(5, 1f, -10);
        }
       
    }

}