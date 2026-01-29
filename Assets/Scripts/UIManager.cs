using System.Collections;
using System.Collections.Generic;
using TMPro;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;
using System;
using System.Net.Security;
using System.Runtime.Versioning;
using System.Xml;
using System.Diagnostics.Tracing;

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
    public GameObject phase3InstructionUI;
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
        phase3InstructionUI.SetActive(false);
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

    public void ShowPhase3InstructionUI()
    {
        phase3InstructionUI.SetActive(true);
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
                notesPerAvatar[j]["Thoughts"] = "debugThoughts thouadjgfuzcbw ciazg fqiurtg  mp9uwtri2h qnpieut  mqpuerhiu2t qiutg aiufbqowarezvO:IEZV AOE(W&RV orzi wvbqbivzivtw34 uwetb eqp4u53 rtu)";
                notesPerAvatar[j]["Bodily Sensations"] = "debugBodSens sopufgzwz4ern qfnpourtzqtn kfpwijr wrzthtq oirtj l.ofgib sezriqcbe2r öpghoe4p-5iz a.ew ru vr.tliz iworitzw öawoeti v iwerzuw-zi5u qret";
                notesPerAvatar[j]["Action Tendencies"] = "debugActTend pag8zht,rwjäpq qzwetr j,tpojzm fnuwzq4z wo4z54qth wptouzh lweuiv wuetrvqoi34t  irzuvq-iv itzöqb ow4zzie auwetr   2 vtrzpq45iuz qizawurptu rtu";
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
        // Load style sheets
        StyleSheet uss = Resources.Load<StyleSheet>("UserNotesStyle");

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject notesUI = Instantiate(notesUIPrefab, positions[i] + new Vector3(0, 2, 0), Quaternion.identity);
            var uiDocument = notesUI.GetComponentInChildren<UIDocument>();
            
            // Add the emotion name as header 
            uiDocument.rootVisualElement.styleSheets.Add(uss);
            uiDocument.rootVisualElement.AddToClassList("container");
            Label title = new Label(notesPerAvatar[i]["Emotion Name"]);
            title.AddToClassList("title");
            uiDocument.rootVisualElement.Add(title);

            // First emotional component
            // Add the header 
            Label header1 = new Label("Gedanken: ");
            header1.AddToClassList("header");
            uiDocument.rootVisualElement.Add(header1);
            // Add the content
            Label notes1 = new Label(notesPerAvatar[i]["Thoughts"]);
            notes1.AddToClassList("notes");
            notes1.style.whiteSpace = WhiteSpace.Normal;
            notes1.style.overflow = Overflow.Hidden;
            notes1.style.unityOverflowClipBox = OverflowClipBox.ContentBox;
            ScrollView scroll1 = new ScrollView();
            scroll1.contentContainer.Add(notes1);
            scroll1.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll1.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            scroll1.pickingMode = PickingMode.Position;
            scroll1.RegisterCallback<PointerMoveEvent>(evt =>
            {
                if (evt.pressedButtons != 1) return; // Ray keeps trigger pressed
                scroll1.scrollOffset += new Vector2(0, evt.deltaPosition.y * -1f);
            });
            uiDocument.rootVisualElement.Add(scroll1);

            // Second emotional component
            // Add the header
            Label header2 = new Label("Körperliche Empfindungen: ");
            header2.AddToClassList("header");
            uiDocument.rootVisualElement.Add(header2);
            // Add the content
            Label notes2 = new Label(notesPerAvatar[i]["Bodily Sensations"]);
            notes2.AddToClassList("notes");
            notes2.style.whiteSpace = WhiteSpace.Normal;
            notes2.style.overflow = Overflow.Hidden;
            notes2.style.unityOverflowClipBox = OverflowClipBox.ContentBox;
            ScrollView scroll2 = new ScrollView();
            scroll2.contentContainer.Add(notes2);
            scroll2.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll2.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            uiDocument.rootVisualElement.Add(scroll2);

            // Third emotional component 
            // Add the header
            Label header3 = new Label("Handlungswünsche: ");
            header3.AddToClassList("header");
            uiDocument.rootVisualElement.Add(header3);
            // Add the content
            Label notes3 = new Label(notesPerAvatar[i]["Action Tendencies"]);
            notes3.AddToClassList("notes");
            notes3.style.whiteSpace = WhiteSpace.Normal;
            notes3.style.overflow = Overflow.Hidden;
            notes3.style.unityOverflowClipBox = OverflowClipBox.ContentBox;
            ScrollView scroll3 = new ScrollView();
            scroll3.contentContainer.Add(notes3);
            scroll3.verticalScrollerVisibility = ScrollerVisibility.Auto;
            scroll3.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            uiDocument.rootVisualElement.Add(scroll3);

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
        if (selfTalkQuestionIndex < selfTalkQuestions.questions.Length)
        {
            selfTalkQuestionIndex += 1;
            questionText.text = selfTalkQuestions.questions[selfTalkQuestionIndex];   
        }
    }

    // This is called by the "question button" on the self-talk UI
    public void ResetAnswer(TextMeshProUGUI answerText)
    {
        answerText.text = "Für Beispiel-Antworten klicke auf den Knopf ->";
        selfTalkAnswerIndex = 0;
    }

    public void ShowUseAnswerButton(GameObject button)
    {
        button.SetActive(true);
    }

    public void HideUseAnswerButton(GameObject button)
    {
        button.SetActive(false);
    }

    public void UseAnswer(TMP_InputField inputField)
    {
        inputField.text = inputField.text + selfTalkQuestions.answers[selfTalkQuestionIndex];
    }

    // This is called by the "answer button" on the self-talk UI
    public void ShowExampleAnswer(TextMeshProUGUI answerText)
    {
        //if (selfTalkAnswerIndex >= selfTalkQuestions.answers[selfTalkQuestionIndex].Count) return;
        answerText.text = selfTalkQuestions.answers[selfTalkQuestionIndex];
        if (selfTalkAnswerIndex == 0)
            selfTalkAnswerIndex += 1;
    }


    private void AdjustFontSize(Label label)
    {    
        if (label == null) return;    
        float maxWidth = label.contentRect.width;    
        float maxHeight = label.contentRect.height;    
        int fontSize = 50; // Startwert    
        label.style.fontSize = fontSize;    // Solange der Text zu groß ist → verkleinern    

        while (fontSize > 1)    
        {        
            var textSize = label.MeasureTextSize(            
                                    label.text,       
                                    float.PositiveInfinity, 
                                    VisualElement.MeasureMode.Undefined,            
                                    float.PositiveInfinity,
                                    VisualElement.MeasureMode.Undefined);  

            if (textSize.x <= maxWidth && textSize.y <= maxHeight) break;  

            fontSize--;        
            label.style.fontSize = fontSize;    
        }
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
