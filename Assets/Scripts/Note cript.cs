using UnityEngine;
using TMPro;


public class Notecript : MonoBehaviour
{

    public TMP_Text Health;

    private float Movementspeed;
  
    public bool IsDestroyed = false;
    
    public Health health;
    public Health Combo;
    public Spawner Below50;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health= FindFirstObjectByType<Health>();
        Combo= FindFirstObjectByType<Health>();
        Below50 = FindAnyObjectByType<Spawner>();
        Movementspeed = 20f;
    }

   
    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.back * Movementspeed * Time.deltaTime;
       
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (gameObject.CompareTag("Note"))
        {
            IsDestroyed = true;
            Destroy(gameObject);
            health.Points -= 2;
            Combo.Score += 1;
        }
       
        if( Below50.hasRunBelow50 == true)
        {
            Movementspeed = 40f;
        }
    }
}
