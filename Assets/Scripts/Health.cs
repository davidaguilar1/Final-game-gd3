using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class Health : MonoBehaviour
{

    public TMP_Text Healthy;
    public TMP_Text Combotext;
    public TMP_Text firetext;
    public Slider ChargeAtk;
    public Slider slider;
    public int Points;
    public int Score;
    public int Combo;
    public bool IsWin;
    public GameObject note;
    public float HighCombo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        IsWin = false;
        slider.value = Points/100;
        Points = 200;
        Score= 0;
        firetext.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        Healthy.text = "HP: " + Mathf.Round(Points).ToString();
        Combotext.text = "Combo " + Mathf.Round(Combo).ToString();
        slider.value = Points;
       ChargeAtk.value = Score;
        if(ChargeAtk.value == 10)
        {
            firetext.enabled = true;
        }
        else if(ChargeAtk.value < 10)
        {
            firetext.enabled = false;
        }
        if (ChargeAtk.value == 10 && Keyboard.current.spaceKey.isPressed)
        {
            Score = 0;
            Points -= 10;
            firetext.enabled = false;
        }
       


        if (Points <= 0)
        {
            SceneManager.LoadScene("Win");
        }

    }



}
