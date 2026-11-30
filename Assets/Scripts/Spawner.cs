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
    private float LeftSpawnInter;
    private float MidSpawnInter;
    private float RightSpawnInter;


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

        if(Lefttimer >= LeftSpawnInter && SpawnGapTimer >= SpawnGap)
        {
          Vector3 LeftSpawnPos = new Vector3(-5, 1.5f, 72);
            
            Instantiate(coin, LeftSpawnPos, transform.rotation);
            Lefttimer = 0;
            SpawnGapTimer = 0;
            LeftSpawnInter = Random.Range(1, 4);
        }
        if(MidTimer>= MidSpawnInter && SpawnGapTimer >= SpawnGap)
        {
            Vector3 MidSpawnPos = new Vector3(0, 1.5f, 72);
            Instantiate(coin, MidSpawnPos, transform.rotation);
            MidTimer = 0;
            SpawnGapTimer = 0;
            MidSpawnInter = Random.Range(1, 4);
        }
        if(Righttimer >= RightSpawnInter && SpawnGapTimer >= SpawnGap)
        {
            Vector3 RightSpawnPos = new Vector3(5, 1.5f, 72);
            Instantiate(coin, RightSpawnPos, transform.rotation);
            Righttimer = 0;
            SpawnGapTimer = 0f;
            RightSpawnInter = Random.Range(1, 5);

        }
        if (HP.Points <= 50 && !hasRunBelow50)
        {
            Debug.Log("Below 50");

            RenderSettings.skybox = secondSkybox;
            DynamicGI.UpdateEnvironment();

            StartCoroutine(Below50());
            hasRunBelow50 = true;
            SpawnGap = 0.25f;
        }
        if (PlayerHP.PlayerHealthPoints == 0)
        {
            StartCoroutine(gameOver());
        }
        
    }
    private IEnumerator gameOver()
    {
        Debug.Log("Game Over");
        PlayerHP.GameOverText.enabled = true;
        Normal.Stop(); Bossmusic.Stop();
        Notecript[] holder = FindObjectsByType<Notecript>(FindObjectsSortMode.None);
        foreach (Notecript note in holder)
        {
            note.gameObject.SetActive(false);
        }
       
       
        yield return new WaitForSeconds(3);
        PlayerHP.DidLose = true;
    }
    private IEnumerator Below50()
    {
        Normal.Stop();
        below50.enabled = true;
        Bossmusic.Play(2);
        water.SetActive(false);
        Notecript[] holder = FindObjectsByType<Notecript>(FindObjectsSortMode.None);
        foreach (Notecript note in holder)
        {
            note.gameObject.SetActive(false);
        }
        yield return new WaitForSeconds(3);
       below50.enabled = false;
        
        foreach (Notecript note in holder)
        {
            note.gameObject.SetActive(true);
        }

        
    }
}
