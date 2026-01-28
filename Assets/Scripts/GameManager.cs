using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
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

    [Header("General")]
    public Language language = Language.German;
    public float phase = 0;
    public GameObject player;
    public InputActionMap playerInputs;  // TODO: put the bindings to a general map asset

    [Header("Phase 2")]
    public Image emotionalView;


    private AvatarCreater avatarCreater;
    private bool isMeditationRunning = false;
    private UIManager uiManager;

    // Audio variables
    [Header("Audio")]
    public AudioClip[] embodimentAudio;
    public AudioClip[] emotionMenuAudio;
    public AudioClip[] integrationAudio;
    public AudioClip[] emotionPrimingAudio;
    public AudioClip[] lovingKindnessAudio;
    private int audioLanguageIndex;
    private AudioSource audioSource;


    // Phase 3 variables
    [Header("Phase 3")]
    public AudioClip[] letGoMeditationAudio;
    public GameObject[] toHide;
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
        neutralAvatarPosition = new Vector3(0,5,-8.5f);
        emotionalView.gameObject.SetActive(false);

        // Initialise audio variables
        audioSource = Camera.main.GetComponent<AudioSource>();
        if (language == Language.German) audioLanguageIndex = 0;
        else if (language == Language.English) audioLanguageIndex = 1;
    }

    // Update is called once per frame
    // Keeps track of phases
    void Update()
    {
        if (phase < 2)
        {
            phase = 2f;
            uiManager.ShowBeginningInstruction();
            avatarCreater.ShowAvatars();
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
        //bool sideButtonCanceled = false;
        //playerInputs["SideButtonPress"].canceled += ctx => sideButtonCanceled = true;
        uiManager.notesPerAvatar = new Dictionary<string, string>[avatarCreater.avatarCount];


        // 1. User is placed in the middle of the avatars to have a quick overview 
        // of the different perspectives (emotions) they are going to take on
        player.transform.position = Vector3.zero - new Vector3(0,-1.5f,0);

        // 2. Loop: The user is embodied in every avatar and sent to the meditation space afterwards
        for (int i = 0; i < avatarCreater.avatarCount; i++)
        {

            // Set user's position as the current avatar position
            player.transform.position = avatarCreater.avatars[i].transform.position;    //avatarCreater.avatars[i].GetComponentInChildren<FindMe>().transform.position;
            player.transform.LookAt(Vector3.zero);
            player.transform.position = player.transform.position+ new Vector3(0,0.7f,0);
            player.transform.position += player.transform.forward * 0.4f;

            // Color the user's view in the current emotion for more immersion
            emotionalView.sprite = avatarCreater.emotionSprites[i];

            // Slowly let the environment fade in 
            if (i == 0) // if this is the first avatar
            {
                //yield return StartCoroutine(VisionFadeIn(2f));
                yield return StartCoroutine(EmotionPriming(4f, 2f));
            }
            else  // after the meditation
            {
                yield return StartCoroutine(EmotionPriming(4f, 2f));
            }
            

            // Play embodiment meditation
            audioSource.clip = embodimentAudio[audioLanguageIndex];
            audioSource.Play();
            yield return new WaitUntil(() => !audioSource.isPlaying);

            // Show emotion menu
            uiManager.ShowEmotionMenu();

            // // // // // // // // // // // //
            // User is reflecting on emotion //
            // // // // // // // // // // // //
            
            // Wait until user presses the "next avatar" button on the emotion menu 
            float currentPhase = phase;
            yield return new WaitUntil(() => currentPhase < phase);

            // Hide emotion menu and store the user notes for this avatar/perspective
            uiManager.HideEmotionMenu();
            uiManager.StoreUserNotes(i);

            // Play integration meditation 
            audioSource.clip = integrationAudio[audioLanguageIndex];
            audioSource.Play();
            yield return new WaitUntil(() => !audioSource.isPlaying);
            
            /// Send user to the meditation space
            // Turn screen slowly black for a smoother transition
            yield return StartCoroutine(VisionFadeOut(2f));
            // Load meditation scene and wait for it to be loaded
            yield return SceneManager.LoadSceneAsync("Meditation Island", LoadSceneMode.Additive);
            // Hide emotional view
            emotionalView.gameObject.SetActive(false);
            // Start the meditation
            MeditationManager medManager = FindObjectOfType<MeditationManager>();
            player.transform.position = medManager.meditationPositions[i].position + new Vector3(0,1,0);
            player.transform.rotation = medManager.meditationPositions[i].rotation;
            isMeditationRunning = true;
            StartCoroutine(medManager.StartMeditation(() => isMeditationRunning = false));
            yield return new WaitUntil(() => !isMeditationRunning);
            // After the last meditation, do not unload the meditation island scene
            if (i < avatarCreater.avatarCount -1) SceneManager.UnloadSceneAsync("Meditation Island");
        }

        
        // Place the user in the middle of the avatars
        player.transform.position = Vector3.zero + new Vector3(0,1.5f,0);

        // Slowly let the environment fade in after the meditation
        GameObject.Find("VisionFilterCanvasIsland").SetActive(false);
        emotionalView.sprite = null;
        emotionalView.gameObject.SetActive(true);
        yield return StartCoroutine(VisionFadeIn(2f));
        emotionalView.gameObject.SetActive(false);

        // Unlock phase 3
        phase = 3;
    }



    private IEnumerator VisionFadeIn(float fadeDuration=3f)
    {
        // From black screen to greyish vision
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

        // From greyish vision to emotionally colored vision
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

    private IEnumerator SimpleVisionFadeIn(float fadeDuration=2f)
    {
        float elapsed = 0f;
        Color fadeColor = Color.black;
        emotionalView.gameObject.SetActive(true);

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeColor.a = Mathf.Lerp(1, 0, t);
            emotionalView.color = fadeColor;
            yield return null;
        }
    }


    private IEnumerator EmotionPriming(float fadeDuration1=3f, float fadeDuration2=3f)
    {
        emotionalView.gameObject.SetActive(true);
        Color c = emotionalView.color;

        // Start with a fully black vision
        c = Color.black;
        c.a = 1f;
        emotionalView.color = c;

        // Wait for two seconds for the user to pause
        yield return new WaitForSeconds(2f);

        // Fade from black to emotional vision (alpha stays 1)
        // while playing the "emotion-priming" meditation
        audioSource.clip = emotionPrimingAudio[audioLanguageIndex];
        audioSource.Play();
        float elapsed = 0f;
        while (elapsed < fadeDuration1)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration1);

            // Fade color from black to emotional color
            c = Color.Lerp(Color.black, Color.white, t);
            c.a = 1f;
            emotionalView.color = c;
            yield return null;
        }

        // Wait until the meditation has finished
        yield return new WaitUntil(() => !audioSource.isPlaying);
        
        // Let avatar room appear
        elapsed = 0f;
        while (elapsed < fadeDuration2)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration2);

            c = emotionalView.color;
            c.a = Mathf.Lerp(1, 0.1f, t);
            emotionalView.color = c;
            yield return null;
        }

    }

    private IEnumerator LovingKindnessMeditation(System.Action onComplete = null)
    {
        // Let screen turn black
        StartCoroutine(VisionFadeOut(2f));

        // Play the loving kindness meditation audio in the current language
        audioSource.clip = lovingKindnessAudio[audioLanguageIndex];
        audioSource.Play();

        // Wait until the meditation has finished
        yield return new WaitUntil(() => !audioSource.isPlaying);
    }

    
    

    private IEnumerator Phase3()
    {
        // Debug 
        uiManager.HideEmotionMenu();
        emotionalView.gameObject.SetActive(false);
        if(coroutinePhase2 != null) StopCoroutine(coroutinePhase2);

        // Show UI Field that prepares the user for the transition to phase 3
        uiManager.ShowTransitionUI();

        // Wait until user presses the start/go button 
        float currentPhase = phase;
        yield return new WaitUntil(() => currentPhase < phase);

        // Start the loving kindness meditation
        //yield return StartCoroutine(LovingKindnessMeditation());  // Debug

        // Place the player on top of the room
        // Hide the ceiling and lights
        foreach (var obj in toHide) obj.SetActive(false);
        player.transform.position = neutralAvatarPosition;
        player.transform.LookAt(Vector3.zero + new Vector3(0,5,0));

        // Let the sun cool down a bit, so it does not dazzle
        Light sun = RenderSettings.sun;
        sun.intensity = 0.75f;

        // Let vision get clear
        StartCoroutine(SimpleVisionFadeIn());

        // Show Phase 3 Instruction UI
        uiManager.ShowPhase3InstructionUI();

        // Wait until user presses the start/go button 
        currentPhase = phase;
        yield return new WaitUntil(() => currentPhase < phase);

        // Let user notes appear
        uiManager.InstantiateNotesUIs(avatarCreater.seatPositions);

        // Show UI field to note down self-talk thoughts 
        uiManager.ShowSelfTalkUI();

        // Wait until user presses the "Finish" button  
        currentPhase = phase;
        yield return new WaitUntil(() => currentPhase < phase);

        // Then start the floating animation and the "let go meditation"
        float elapsed = 0f;
        float duration = 5f;
        float upwardSpeed = 0.1f;

        // Play the meditation audio in the current language
        audioSource.clip = letGoMeditationAudio[audioLanguageIndex];
        audioSource.Play();

        while (audioSource.isPlaying) 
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
