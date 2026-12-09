using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;
using System.Threading;


public class Spawner : MonoBehaviour
{
    public GameObject water;
    public AudioSource Bossmusic;
    public AudioSource Normal;
    public GameObject coin;
    public Health HP;
    public PlayerHealth PlayerHP;
    public float Lefttimer;
    public float MidTimer;
    public float Righttimer;
    private float SpawnGap = 0.5f;
    private float SpawnGapTimer;
    public float LeftSpawnInter;
    public float MidSpawnInter;
    public float RightSpawnInter;


    public TMP_Text below50;
    public Health IsWin;
    public bool hasRunBelow50 = false;

    public Material firstSkybox;
    public Material secondSkybox;
    void Start()
    {
        
        HP = FindAnyObjectByType<Health>();
        PlayerHP = FindAnyObjectByType<PlayerHealth>();
        LeftSpawnInter = Random.Range(1, 4);
        MidSpawnInter = Random.Range(1, 4);
        RightSpawnInter = Random.Range(1, 5);
        below50.enabled = false;
        Bossmusic.Stop();
        Normal.Play();
        
    }

    void Update()
    {
        Lefttimer += Time.deltaTime;
        MidTimer += Time.deltaTime;
        Righttimer += Time.deltaTime;
        SpawnGapTimer += Time.deltaTime;

        if (!hasRunBelow50)
        {
            SpawnNotes();
        }
        else
        {
            if (Lefttimer >= LeftSpawnInter && SpawnGapTimer >= SpawnGap)
            {
                Vector3 LeftSpawnPos = new Vector3(-5, 1.5f, 72);

                Instantiate(coin, LeftSpawnPos, transform.rotation);
                Lefttimer = 0;
                SpawnGapTimer = 0;
                LeftSpawnInter = Random.Range(0f, 2f);
            }
            if (MidTimer >= MidSpawnInter && SpawnGapTimer >= SpawnGap)
            {
                Vector3 MidSpawnPos = new Vector3(0, 1.5f, 72);
                Instantiate(coin, MidSpawnPos, transform.rotation);
                MidTimer = 0;
                SpawnGapTimer = 0;
                MidSpawnInter = Random.Range(0f, 2f);
            }
            if (Righttimer >= RightSpawnInter && SpawnGapTimer >= SpawnGap)
            {
                Vector3 RightSpawnPos = new Vector3(5, 1.5f, 72);
                Instantiate(coin, RightSpawnPos, transform.rotation);
                Righttimer = 0;
                SpawnGapTimer = 0f;
                RightSpawnInter = Random.Range(0f, 2f);

            }
        }
        if (PlayerHP.PlayerHealthPoints <= 0)
        {
            StartCoroutine(gameOver());
        }

    }
    private void SpawnNotes()
    {
        if (Lefttimer >= LeftSpawnInter && SpawnGapTimer >= SpawnGap)
        {
            Vector3 LeftSpawnPos = new Vector3(-5, 1.5f, 72);

            Instantiate(coin, LeftSpawnPos, transform.rotation);
            Lefttimer = 0;
            SpawnGapTimer = 0;
            LeftSpawnInter = Random.Range(1, 4);
        }
        if (MidTimer >= MidSpawnInter && SpawnGapTimer >= SpawnGap)
        {
            Vector3 MidSpawnPos = new Vector3(0, 1.5f, 72);
            Instantiate(coin, MidSpawnPos, transform.rotation);
            MidTimer = 0;
            SpawnGapTimer = 0;
            MidSpawnInter = Random.Range(1, 4);
        }
        if (Righttimer >= RightSpawnInter && SpawnGapTimer >= SpawnGap)
        {
            Vector3 RightSpawnPos = new Vector3(5, 1.5f, 72);
            Instantiate(coin, RightSpawnPos, transform.rotation);
            Righttimer = 0;
            SpawnGapTimer = 0f;
            RightSpawnInter = Random.Range(1, 5);

        }
        if (HP.Points <= 100)
        {
            Debug.Log("Below 50");

            RenderSettings.skybox = secondSkybox;
            DynamicGI.UpdateEnvironment();

            CoinMovement[] holder = FindObjectsByType<CoinMovement>(FindObjectsSortMode.None);
            foreach (CoinMovement note in holder)
            {
                Destroy(note.gameObject);
            }

            StartCoroutine(Below50());

            hasRunBelow50 = true;
            SpawnGap = 0.3f;
           
        }
      
    }
    private IEnumerator gameOver()
    {
        Debug.Log("Game Over");
        PlayerHP.GameOverText.enabled = true;
        Normal.Stop(); Bossmusic.Stop();
        CoinMovement[] holder = FindObjectsByType<CoinMovement>(FindObjectsSortMode.None);
        foreach (CoinMovement note in holder)
        {
            note.gameObject.SetActive(false);
        }
       
       
        yield return new WaitForSeconds(3);
        PlayerHP.DidLose = true;
    }
    private IEnumerator Below50()
    {
        yield return null;
        Normal.Stop();
        Bossmusic.Play();
        water.SetActive(false);
        yield return new WaitForSeconds(1);
        below50.enabled = true;
        yield return new WaitForSeconds(3);
        below50.enabled = false;

    }
}
