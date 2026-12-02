using UnityEngine;
using TMPro;


public class Notecript : MonoBehaviour
{

    public TMP_Text Health;

    
  
    public bool IsDestroyed = false;
    
    public Health health;
    public Health Combo;
    public Spawner Below50;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health= FindFirstObjectByType<Health>();
        Combo= FindFirstObjectByType<Health>();
      
        
    }

   
    // Update is called once per frame
    void Update()
    {
        
       
    }
    
}
