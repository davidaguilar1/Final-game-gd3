using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;
public class Watermove : MonoBehaviour
{
    public GameObject Water;
    public Transform WaterPos;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
        if(Water.transform.position.z == -10f)
        {
            StartCoroutine(WaterMove());
        }
      
    }
    private IEnumerator WaterMove()
    {
        yield return new WaitForSeconds(0.5f);
        Vector3 WaterPos = new Vector3(-2.4622f, -0.2f, 464.9f);
        Instantiate(Water, WaterPos, Quaternion.identity);
    }
}
