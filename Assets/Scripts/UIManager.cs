using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.IO;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject emotionMenu;
    public GameObject thoughtsUI;
    public GameObject bodySensUI;
    public GameObject actTendUI;
   
    private TMP_InputField thoughtsNotes;
    private TMP_InputField bodySensNotes;
    private TMP_InputField actTendNotes;

    [HideInInspector] public Dictionary<string, string>[] notesPerAvatar;


    // Start is called before the first frame update
    void Start()
    {
        emotionMenu.SetActive(false);
        thoughtsUI.SetActive(false);
        bodySensUI.SetActive(false);
        actTendUI.SetActive(false);

        thoughtsNotes = thoughtsUI.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();
        bodySensNotes = bodySensUI.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();
        actTendNotes = actTendUI.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();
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


    // When transferring to another avatar, the user's notes are stored in list of dictionaries
    public void StoreUserNotes(int currentAvatarIndex)
    {
        notesPerAvatar[currentAvatarIndex] = new Dictionary<string, string>();

        notesPerAvatar[currentAvatarIndex]["Thoughts"] = thoughtsNotes.text;
        thoughtsNotes.text = "";
        notesPerAvatar[currentAvatarIndex]["Bodily Sensations"] = bodySensNotes.text;
        bodySensNotes.text = "";
        notesPerAvatar[currentAvatarIndex]["Action Tendencies"] = actTendNotes.text;
        actTendNotes.text = "";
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


    // When quitting the game, the user's notes are stored in a .txt file
    /*
    void OnApplicationQuit()
    {
        string path = Application.persistentDataPath + "/SavedData.txt";

        using (StreamWriter writer = new StreamWriter(path))
        {
            foreach (var dict in notesPerAvatar)
            {
                foreach (var kvp in dict) // TODO: fix null reference
                {
                    writer.WriteLine($"{kvp.Key}: {kvp.Value}");
                }
                writer.WriteLine(); // blank line between entries
            }
        }

        Debug.Log("Data saved to: " + path);
    }*/
    
}
