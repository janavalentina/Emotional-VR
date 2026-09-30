using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Crest;

public class MeditationManager : MonoBehaviour // TODO: rename to MeditationIsland
{
    public AudioClip[] resetMeditationClips;
    public AudioSource[] backgroundAudioSources;
    public Transform[] meditationPositions;
    public Image visionFilter;
    public Canvas visionFilterCanvas;
    [Tooltip("Objects that have to be deactivated, when this scene is loaded from another scene")]
    public GameObject objectsToActivate;
    public GameObject player;

    [Header("For debugging purposes only")]
    public bool startMeditation = false;
    public bool stopMeditation = false;
    private IEnumerator meditationCoroutine;

   

    void Start()
    {
        // Make the screen black in the beginning
        Color c = visionFilter.color;
        c.a = 1;
        visionFilter.color = c;

        // Check if this is the only scene loaded
        if (SceneManager.sceneCount == 1)
        {
            objectsToActivate.SetActive(true);
            player.transform.position = meditationPositions[0].position;
            player.transform.rotation = meditationPositions[0].rotation;
            // Start the meditation immediately
            StartCoroutine(StartMeditation());
        }

        // Assign main camera to vision filter canvas
        visionFilterCanvas.worldCamera = Camera.main;
        visionFilterCanvas.planeDistance = 1;

        foreach (AudioSource audioSource in backgroundAudioSources)
        {
            audioSource.volume = 0;
            audioSource.Play();
            // Begin fade-in
            StartCoroutine(AudioFadeIn(audioSource));
        } 
    }
   

    void Update()
    {
        if (startMeditation)
        {
            meditationCoroutine = StartMeditation(() =>
            {
                Debug.Log("Coroutine finished!");
            });

            StartCoroutine(meditationCoroutine);
            startMeditation = false;
        }

        if (stopMeditation)
        {
            StopCoroutine(meditationCoroutine);
            stopMeditation = false;
        }
    }

    public IEnumerator StartMeditation(System.Action onComplete = null)  // TODO: rename to ResetMeditation
    {
        AudioSource audioSource = Camera.main.GetComponent<AudioSource>();
          
        // Opening line
        audioSource.clip = resetMeditationClips[0];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(2f);

        // Let environment slowly appear
        StartCoroutine(VisionFade(true, 3f));

        // Visual grounding
        audioSource.clip = resetMeditationClips[1];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(15f);
        
        // Auditory grounding
        audioSource.clip = resetMeditationClips[2];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(15f);

        // Breathing exercise
        audioSource.clip = resetMeditationClips[3];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(2f);

        // Closing transition
        audioSource.clip = resetMeditationClips[4];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        
        // Eye closure
        audioSource.clip = resetMeditationClips[5];
        audioSource.Play(); 
        StartCoroutine(VisionFade(false, 3));
        yield return new WaitUntil(() => !audioSource.isPlaying);
        
        // Let the calling function know that the coroutine has finished
        if (onComplete != null) onComplete?.Invoke(); 
    }



    // Let audio slowly fade in
    private IEnumerator AudioFadeIn(AudioSource audioSource)
    {
        float elapsed = 0f;
        float fadeDuration = 20f;
        float volume = 1f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Clamp(elapsed / fadeDuration, 0, volume);
            yield return null;
        }
        yield return null;
    }


    private IEnumerator VisionFade(bool fadeIn, float fadeDuration=3f)
    {
        float elapsed = 0f;

        Color fadeColor = visionFilter.color;
        float startAlpha;
        float endAlpha;

        if (fadeIn)
        {
            startAlpha = 1f;
            endAlpha = 0f;
        }
        else
        {
            startAlpha = 0f;
            endAlpha = 1f;
        }
        

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeColor.a = Mathf.Lerp(startAlpha, endAlpha, t);
            visionFilter.color = fadeColor;
            yield return null;
        }
    }



    /* Coroutine handle
    public IEnumerator MyCoroutine(System.Action onComplete)
    {
        yield return new WaitForSeconds(3f);
        onComplete?.Invoke();
    }

    From another script: 
    StartCoroutine(otherScript.MyCoroutine(() => {
        Debug.Log("Coroutine finished!");
    }));


    */


    /*
    Meditation:
    *** Opening line ***
    Welcome to the meditation island. Before opening your eyes, settle into a comfortable, upright position. 
    Take a slow, deep breath in through your nose… and let it go.

    *** Visual grounding ***
    Now, gently open your eyes. Bring your awareness to the space around you. 
    Look around slowly… and name three things that you notice.  

    *** Auditory grounding ***
    Shift your focus now to the sounds around you. Listen carefully… and name three sounds that you can hear.

    *** Breathing exercise ***
    Now, turn your attention inward, to your breath. Feel the gentle rise and fall of your belly or chest. 
    Take a deep breath in through your nose… Hold it for four counts: One… Two… Three… Four… And release through your mouth. 
    Once more — inhale deeply through your nose… Hold… One… Two… Three… Four… And exhale slowly through your mouth.

    *** Closing transition ***
    It is now time to return. I will count down from three. Close your eyes once more, and feel your breath as we finish. Three… Two… One.
    */
}
