using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MeditationManager : MonoBehaviour
{
    public AudioClip[] meditationClips;
    public AudioSource[] backgroundAudioSources;
    public Transform meditationPosition;
    public Image visionFilter;

    // For debugging purposes only
    public bool startMeditation = false;
    public bool stopMeditation = false;
    private IEnumerator meditationCoroutine;


    void Start()
    {
        foreach (AudioSource audioSource in backgroundAudioSources)
        {
            audioSource.volume = 0;
            audioSource.Play();
            // Begin fade-in
            StartCoroutine(AudioFadeIn(audioSource));
        }

        // Make the screen black in the beginning
        Color c = visionFilter.color;
        c.a = 1;
        visionFilter.color = c;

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

    public IEnumerator StartMeditation(System.Action onComplete)
    {
        Camera camera = Camera.main;
        AudioSource audioSource = camera.GetComponent<AudioSource>();
        /*   
        // Opening line
        audioSource.clip = meditationClips[0];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(2f);

        // Let environment slowly appear
        StartCoroutine(VisionFade(true, 3f));

        // Visual grounding
        audioSource.clip = meditationClips[1];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(15f);
        
        // Auditory grounding
        audioSource.clip = meditationClips[2];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(15f);

        // Breathing exercise
        audioSource.clip = meditationClips[3];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(2f);

        // Closing transition
        audioSource.clip = meditationClips[4];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        
        // Eye closure
        audioSource.clip = meditationClips[5];
        audioSource.Play(); */
        StartCoroutine(VisionFade(false, 3));
        yield return new WaitUntil(() => !audioSource.isPlaying);
        
        // Let the GameManager script know that the coroutine has finished
        onComplete?.Invoke(); 
    }



    // Let audio slowly fade in
    private IEnumerator AudioFadeIn(AudioSource audioSource)
    {
        float elapsed = 0f;
        float fadeDuration = 3f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            audioSource.volume = Mathf.Clamp(elapsed / fadeDuration, 0, 0.5f);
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
