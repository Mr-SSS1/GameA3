using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UiText : MonoBehaviour
{
    public EventSystem evs;
    public GameManager gM;

    [SerializeField]GameObject Panel;
    [SerializeField]Text[] texts;
    float ave;

    private void Start()
    {
        Panel.SetActive(false);
    }


    void Update()
    {
         ave = gM.sumPoint / gM.gamePlay;

        texts[0].text = evs.gameTimer.ToString("f0");
        texts[1].text = evs.score.ToString();
        texts[2].text = "最高スコア : " + gM.maxPoint.ToString("d5");
        texts[3].text = "最近のスコア : " + gM.point.ToString("d5");
        texts[4].text = "平均スコア : " + ave.ToString("f0");


        if (gM.gameOver)
        {
            Panel.SetActive(true);
        }

    }
}
