using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using System;
using System.Net.Security;
using System.Runtime.Versioning;

public class UIManager : MonoBehaviour
{
    [Header("Beginning")]
    [Tooltip("Game instruction")]
    public GameObject beginningInstructionUI;

    [Header("Phase 2")]
    [Tooltip("A menu to navigate different aspects of an emotion")]
    public GameObject emotionMenu;
    [Tooltip("UI to note down thoughts")] 
    public GameObject thoughtsUI;
    [Tooltip("UI to note down body sensations")]
    public GameObject bodySensUI;
    [Tooltip("UI to note down action tendencies")]
    public GameObject actTendUI;


    // Game flow variables 
    private bool emotionMenuFirstTime = true;

    // Variables for user notes
    private TMP_InputField emotionName;
    private TMP_InputField thoughtsNotes;
    private TMP_InputField bodySensNotes;
    private TMP_InputField actTendNotes;

    [HideInInspector] public Dictionary<string, string>[] notesPerAvatar;

    [Header("Phase 3")]
    [Tooltip("UI to conclude the current phase and explain the next phase")]
    public GameObject transitionUI;
    public GameObject notesUIPrefab;
    public GameObject selfTalkUI;
    private int selfTalkQuestionIndex = 0;
    private int selfTalkAnswerIndex = 0;

    public class SelfTalkQuestions
    {
        public string[] questions;
        public string[] answers;
    }

    public SelfTalkQuestions selfTalkQuestions;

    // Start is called before the first frame update
    void Start()
    {
        beginningInstructionUI.SetActive(false);
        emotionMenu.SetActive(false);
        thoughtsUI.SetActive(false);
        bodySensUI.SetActive(false);
        actTendUI.SetActive(false);
        transitionUI.SetActive(false);
        selfTalkUI.SetActive(false);

        emotionName = emotionMenu.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();
        thoughtsNotes = thoughtsUI.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();
        bodySensNotes = bodySensUI.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();
        actTendNotes = actTendUI.transform.FindDeepChild("InputField (TMP)").GetComponent<TMP_InputField>();

        TextAsset jsonFile = Resources.Load<TextAsset>("self-talk-questions-and-answers_german");
        selfTalkQuestions = JsonUtility.FromJson<SelfTalkQuestions>(jsonFile.text);
    }

   

   public void ShowBeginningInstruction()
    {
        beginningInstructionUI.SetActive(true);
    }


    // If the "Finish" button is pressed on an emotion UI,
    // the very emotion UI disappears and the emotion menu appears
    public void OnClickFinishButton(GameObject gameObject)
    {
        gameObject.SetActive(false);
    }

    public void ShowEmotionMenu()
    {
        emotionMenu.SetActive(true);    
    }

    public void HideEmotionMenu()
    {
        emotionMenu.SetActive(false);
    }


    // When transferring to another avatar, the user's notes are stored in a list of dictionaries
    public void StoreUserNotes(int currentAvatarIndex)
    {
        Dictionary<string, string> dic = new Dictionary<string, string>();

        dic["Emotion Name"] = emotionName.text;
        dic["Thoughts"] = thoughtsNotes.text;
        dic["Bodily Sensations"] = bodySensNotes.text;
        dic["Action Tendencies"] = actTendNotes.text;

        // Reset the input field text
        emotionName.text = "";
        thoughtsNotes.text = "";
        bodySensNotes.text = "";
        actTendNotes.text = "";

        notesPerAvatar[currentAvatarIndex] = dic;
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

    // Conntected to button displaying "Action Tendencies" on the emotion menu
    // Lets the action tendencies task UI appear and the emotion menu disappear
    public void ShowActTendUI()
    {
        actTendUI.SetActive(true);
        emotionMenu.SetActive(false);
    }


    public void ShowTransitionUI()
    {
        transitionUI.SetActive(true);
    }


    public void HideTransitionUI()
    {
        transitionUI.SetActive(false);
    }


    // Is called in the beginning of Phase 3
    // Lets user notes appear above respective avatar
    public void InstantiateNotesUIs(Vector3[] positions)
    {
        // Debug
        if (notesPerAvatar == null)
        {
            notesPerAvatar = new Dictionary<string, string>[positions.Length];
            for (int j = 0; j < notesPerAvatar.Length; j++)
            {
                notesPerAvatar[j] = new Dictionary<string, string>();
                notesPerAvatar[j]["Emotion Name"] = "debug name";
                notesPerAvatar[j]["Thoughts"] = "debugThoughts";
                notesPerAvatar[j]["Bodily Sensations"] = "debugBodSens";
                notesPerAvatar[j]["Action Tendencies"] = "debugActTend";
            }
        }
        // Debug end

        /*
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject notesUI = Instantiate(notesUIPrefab, positions[i] + new Vector3(0, 4, 0), Quaternion.identity);
            notesUI.GetComponentInChildren<Canvas>().worldCamera = Camera.main;
            TextMeshProUGUI notes = notesUI.GetComponentInChildren<TextMeshProUGUI>();
            notes.text = "<b>" + notesPerAvatar[i]["Emotion Name"] + "</b>\n"
            + "<b>Thoughts: </b>" + notesPerAvatar[i]["Thoughts"] 
            + "\n<b>Bodily Sensations: </b>" + notesPerAvatar[i]["Bodily Sensations"] 
            + "\n<b>Action Tendencies: </b>" + notesPerAvatar[i]["Action Tendencies"];
        }*/


        // Trial 
        
        for (int i = 0; i < positions.Length; i++)
        {
            GameObject notesUI = Instantiate(notesUIPrefab, positions[i] + new Vector3(0, 4, 0), Quaternion.identity);
            var uiDocument = notesUI.GetComponent<UIDocument>();
            
            // Add the emotion name as header 
            uiDocument.rootVisualElement.Add(new Label(notesPerAvatar[i]["Emotion Name"]));

            // Create the first scroll view
            var scrollView1 = new ScrollView(ScrollViewMode.Vertical);
            scrollView1.style.width = 250;
            scrollView1.style.height = 400;
            // Add the title of the scroll view
            scrollView1.Add(new Label("Thoughts: "));
            // Add the content
            scrollView1.Add(new Label(notesPerAvatar[i]["Thoughts"]));
            // Add the scroll view
            uiDocument.rootVisualElement.Add(scrollView1);

        }
    }



    public void ShowSelfTalkUI()
    {
        selfTalkUI.SetActive(true);
    }

    public void HideSelfTalkUI()
    {
        selfTalkUI.SetActive(false);
    }

    // This is called by the "question button" on the self-talk UI
    public void ShowNewQuestion(TextMeshProUGUI questionText)
    {
        selfTalkQuestionIndex += 1;
        questionText.text = selfTalkQuestions.questions[selfTalkQuestionIndex];   
    }

    // This is called by the "question button" on the self-talk UI
    public void ResetAnswer(TextMeshProUGUI answerText)
    {
        answerText.text = "";
        selfTalkAnswerIndex = 0;
    }

    // This is called by the "answer button" on the self-talk UI
    public void ShowExampleAnswer(TextMeshProUGUI answerText)
    {
        //if (selfTalkAnswerIndex >= selfTalkQuestions.answers[selfTalkQuestionIndex].Count) return;
        answerText.text = selfTalkQuestions.answers[selfTalkQuestionIndex];
        selfTalkAnswerIndex += 1;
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
