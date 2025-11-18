using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject emotionMenu;
    public GameObject thoughtsUI;
    public GameObject bodySensUI;
    public GameObject actTendUI;

    // Start is called before the first frame update
    void Start()
    {
        emotionMenu.SetActive(false);
        thoughtsUI.SetActive(false);
        bodySensUI.SetActive(false);
        actTendUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    // If the "Finish" button is pressed on an emotion UI,
    // the very emotion UI disappears and the emotion menu appears
    public void OnClickFinishButton(GameObject gameObject)
    {
        gameObject.SetActive(false);
        emotionMenu.SetActive(true);
    }

    public void ShowEmotionMenu()
    {
        emotionMenu.SetActive(true);
    }

    public void HideEmotionMenu()
    {
        emotionMenu.SetActive(false);
    }


    public void StoreUserNotes()
    {
        
    }



    // Button displaying "Thoughts" on the emotion menu
    // Lets the thoughts task UI appear and the emotion menu disappear
    public void ShowThoughtsUI()
    {
        thoughtsUI.SetActive(true);
        emotionMenu.SetActive(false);
    }

    // Button displaying "Bodily Sensations" on the emotion menu
    // Lets the bodily sensations task UI appear and the emotion menu disappear
    public void ShowBodySensUI()
    {
        bodySensUI.SetActive(true);
        emotionMenu.SetActive(false);
    }

    // Button displaying "Action Tendencies" on the emotion menu
    // Lets the action tendencies task UI appear and the emotion menu disappear
    public void ShowActTendUI()
    {
        actTendUI.SetActive(true);
        emotionMenu.SetActive(false);
    }
}
