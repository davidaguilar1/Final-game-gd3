using TMPro;
using UnityEngine;

public class CoinMovement : MonoBehaviour
{
    public float Movementspeed;
    public Spawner Below50;
    public TMP_Text Health;

    public bool IsDestroyed = false;

    public Health health;
    public Health Combo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Movementspeed = 20f;
        Below50 = FindAnyObjectByType<Spawner>();
        health = FindFirstObjectByType<Health>();
        Combo = FindFirstObjectByType<Health>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.back * Movementspeed * Time.deltaTime;
        if (Below50.hasRunBelow50 == true)
        {
            Movementspeed = 40f;
        }

    }
    private void OnCollisionEnter(Collision collision)
    {
        if (gameObject.CompareTag("Note"))
        {
            IsDestroyed = true;
            Destroy(gameObject);
            Combo.Score += 1;
            Combo.Combo += 1;
        }


    }
}
