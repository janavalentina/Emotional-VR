using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeditationManager : MonoBehaviour
{
    public AudioClip[] meditationClips;
    public AudioClip[] backgroundSoundClips;
    public Transform meditationPosition;

    // For debugging purposes only
    public bool startMeditation = false;
    public bool stopMeditation = false;
    private IEnumerator meditationCoroutine;

   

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
        
        // Opening line
        audioSource.clip = meditationClips[0];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(2f);
        /*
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

        // Closing transition#
        audioSource.clip = meditationClips[4];
        audioSource.Play();
        yield return new WaitUntil(() => !audioSource.isPlaying);
        yield return new WaitForSeconds(2f);
        */

        // Let the GameManager script know that the coroutine has finished
        onComplete?.Invoke(); 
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
