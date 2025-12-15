using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public enum Language // Create an enum to make a dropdown list in the editor
    {
        German,
        English
    }
    public Language language = Language.German;
    public float phase = 1;
    public GameObject player;
    public InputActionMap playerInputs;  // TODO: put the bindings to a general map asset
    public Image emotionalView;


    private AvatarCreater avatarCreater;
    private bool isMeditationRunning = false;
    private UIManager uiManager;


    // Phase 3 variables
    public GameObject ceiling;
    private GameObject neutralAvatar;
    private Vector3 neutralAvatarPosition;


    // Debug
    private Coroutine coroutinePhase2;


    // Start is called before the first frame update
    void Start()
    {
        avatarCreater = FindFirstObjectByType<AvatarCreater>();
        avatarCreater.InstantiateAvatars();
        playerInputs.Enable();
        uiManager = FindFirstObjectByType<UIManager>();
        neutralAvatarPosition = new Vector3(-8.5f,5,0);
        emotionalView.gameObject.SetActive(false);
    }

    // Update is called once per frame
    // Keeps track of phases
    void Update()
    {
        if (phase < 2)
        {
            phase = 2;
            uiManager.ShowBeginningInstruction();
        }
        else if (phase == 2.1f)
        {
            phase = 2.2f;
            coroutinePhase2 = StartCoroutine(Phase2());
        }
        else if (phase == 3)
        {
            phase = 3.1f;
            StartCoroutine(Phase3());
        }
    }



    private IEnumerator Phase2()
    {
        // Value assignment
        bool sideButtonCanceled = false;
        playerInputs["SideButtonPress"].canceled += ctx => sideButtonCanceled = true;
        uiManager.notesPerAvatar = new Dictionary<string, string>[avatarCreater.avatarCount];


        // 1. User is placed in the middle of the avatars to have a quick overview 
        // of the different perspectives (emotions) they are going to take on
        // TODO: (Once clicked on the side button of the controller, they are sent to the meditation space?)
        //yield return new WaitUntil(() => sideButtonCanceled);
        //sideButtonCanceled = false;

        // 2. Loop: The user is embodied in every avatar and sent to the meditation space afterwards
        for (int i = 0; i < avatarCreater.avatarCount; i++)
        {

            // Set user's position as the current avatar position
            player.transform.position = avatarCreater.avatars[i].transform.position;    //avatarCreater.avatars[i].GetComponentInChildren<FindMe>().transform.position;
            player.transform.LookAt(Vector3.zero);
            player.transform.position = player.transform.position + new Vector3(0,2,0);
            player.transform.position += player.transform.forward * 0.4f;
            Debug.Log(" Position: " + avatarCreater.avatars[i].GetComponentInChildren<FindMe>().transform.position);
            //Debug.Log("Actual Position: " + avatarCreater.avatars[i].transform.position);

            // Color the user's view in the current emotion for more immersion
            emotionalView.sprite = avatarCreater.emotionSprites[i];

            // Slowly let the environment fade in after the meditation
            emotionalView.gameObject.SetActive(true);
            yield return StartCoroutine(VisionFadeIn(2f));


            // Show emotion menu
            uiManager.ShowEmotionMenu();

            // //
            // User is reflecting on emotion
            // //
            
            // Wait until user presses the "next" button on the emotion menu 
            float currentPhase = phase;
            yield return new WaitUntil(() => currentPhase < phase);
            sideButtonCanceled = false;
            
            /// Send user to the meditation space
            // Hide emotion menu and store the user notes for this avatar/perspective
            uiManager.HideEmotionMenu();
            uiManager.StoreUserNotes(i);
            // Turn screen slowly black for a smoother transition
            yield return StartCoroutine(VisionFadeOut(2f));
            // Load meditation scene and wait for it to be loaded
            yield return SceneManager.LoadSceneAsync("Meditation Island", LoadSceneMode.Additive);
            // Hide emotional view
            emotionalView.gameObject.SetActive(false);
            // Start the meditation
            MeditationManager medManager = FindObjectOfType<MeditationManager>();
            player.transform.position = medManager.meditationPosition.position + new Vector3(0,1,0);
            player.transform.rotation = medManager.meditationPosition.rotation;
            isMeditationRunning = true;
            StartCoroutine(medManager.StartMeditation(() => isMeditationRunning = false));
            yield return new WaitUntil(() => !isMeditationRunning);
            SceneManager.UnloadSceneAsync("Meditation Island");
        }

        
        // Set user's position as the last avatar position
        player.transform.position = avatarCreater.avatars[avatarCreater.avatarCount-1].GetComponentInChildren<FindMe>().transform.position;
        player.transform.LookAt(Vector3.zero);

        // Slowly let the environment fade in after the meditation
        emotionalView.sprite = null;
        emotionalView.gameObject.SetActive(true);
        yield return StartCoroutine(VisionFadeIn(2f));
        emotionalView.gameObject.SetActive(false);

        // Unlock phase 3
        phase = 3;
    }



    private IEnumerator VisionFadeIn(float fadeDuration=3f)
    {
        float elapsed = 0f;
        Color fadeColor = Color.black;
        emotionalView.gameObject.SetActive(true);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeColor.a = Mathf.Lerp(1, 0.1f, t);
            emotionalView.color = fadeColor;
            yield return null;
        }

        // Make the emotional view fade in too
        elapsed = 0f;

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / fadeDuration);

                // Interpolate between black and white
                fadeColor = Color.Lerp(Color.black, Color.white, t);
                fadeColor.a = 0.1f;
                emotionalView.color = fadeColor;

                yield return null;
            }

    }

    private IEnumerator VisionFadeOut(float fadeDuration=3f)
    {
        float elapsed = 0f;
        Color fadeColor = Color.black;
        emotionalView.gameObject.SetActive(true);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeColor.a = Mathf.Lerp(0, 1, t);
            emotionalView.color = fadeColor;
            yield return null;
        }
    }

    
    

    private IEnumerator Phase3()
    {
        // Debug 
        uiManager.HideEmotionMenu();
        emotionalView.gameObject.SetActive(false);
        if(coroutinePhase2 != null) StopCoroutine(coroutinePhase2);

        // Value assignment
        bool sideButtonCanceled = false;
        playerInputs["SideButtonPress"].canceled += ctx => sideButtonCanceled = true;

        // Show UI Field that prepares the user for the transition to phase 3
        uiManager.ShowTransitionUI();

        // Wait until user presses the start/go button 
        float currentPhase = phase;
        yield return new WaitUntil(() => currentPhase < phase);

        // Hide the ceiling 
        ceiling.SetActive(false);

        // Embody user in the neutral avatar
        //neutralAvatar = avatarCreater.neutralAvatar;
        //neutralAvatar.transform.position = neutralAvatarPosition;
        //neutralAvatar.transform.LookAt(Vector3.zero);
        //neutralAvatar.SetActive(true);
        player.transform.position = neutralAvatarPosition;
        player.transform.LookAt(Vector3.zero);

        // Let user notes appear
        uiManager.InstantiateNotesUIs(avatarCreater.seatPositions);

        // Play a meditation?

        

        // When user presses the side button, the floating animation starts 
        yield return new WaitUntil(() => sideButtonCanceled);
        sideButtonCanceled = false;
        float elapsed = 0f;
        float duration = 5f;
        float upwardSpeed = 1.5f;

        while (elapsed < duration)
        {
            player.GetComponent<CharacterController>().Move(Vector3.up * upwardSpeed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null; // wait until next frame
        }

        // Let vision fade out slowly
        StartCoroutine(VisionFadeOut(2f));
    }


    public void Next()
    {
        phase += 0.1f;
    }
}
