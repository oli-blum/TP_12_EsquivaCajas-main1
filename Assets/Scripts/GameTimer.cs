using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{

    public TextMeshProUGUI timerText;

    private float tiempo;

    private bool gameOver = false;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameOver)
        {
            tiempo += Time.deltaTime;
            timerText.text = tiempo.ToString("F2");
        }
    }

     public void DetenerTimer()
    {
        gameOver = true;
    }
}
