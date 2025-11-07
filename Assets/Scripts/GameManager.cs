using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public int phase = 0;
    public GameObject player;
    public InputActionMap playerInputs;



    private AvatarCreation avatarCreater;


    // Start is called before the first frame update
    void Start()
    {
        avatarCreater = FindObjectOfType<AvatarCreation>();
        avatarCreater.InstantiateAvatars();
        playerInputs.Enable();
    }

    // Update is called once per frame
    // Keeps track of phases
    void Update()
    {
        if (phase == 0)
        {
            phase = 2;
            StartCoroutine(Phase2());
        }
    }



    private IEnumerator Phase2()
    {
        bool sideButtonCanceled = false;
        playerInputs["SideButtonPress"].canceled += ctx => sideButtonCanceled = true;

        // 1. User is placed in the middle of the avatars to have a quick overview 
        // of the different perspectives (emotions) they are going to take on
        // TODO: (Once clicked on the side button of the controller, they are sent to the meditation space?)
        yield return new WaitUntil(() => sideButtonCanceled);
        sideButtonCanceled = false;

        // 2. Loop: The user is embodied in every avatar and sent to the meditation space afterwards
        for (int i = 0; i < avatarCreater.avatarCount; i++)
        {
            // Set user's position as the current avatar position
            player.transform.position = avatarCreater.avatars[i].GetComponentInChildren<FindMe>().transform.position;
            player.transform.LookAt(Vector3.zero);

            // Wait until user presses the side button of the controller 
            yield return new WaitUntil(() => sideButtonCanceled);
            Debug.Log(i);
            sideButtonCanceled = false;
            // Send user to the meditation space

        }

        // 3. Show UI Field that prepares the user for the transition to phase 3


    }
    

    private IEnumerator Phase3()
    {
        yield return null; // TODO: remove
    }
}
