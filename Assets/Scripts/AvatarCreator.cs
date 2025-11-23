using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;
using UMA;
using UMA.CharacterSystem;
using UnityEngine.Rendering;
using UMA.PoseTools;

public class AvatarCreater : MonoBehaviour
{
    public List<UMAWardrobeRecipe> wardrobeItems;
    public GameObject AvatarPrefab;
    public GameObject ChairPrefab;
    // Characteristics of avatar
    [TextArea(3, 12)]
    public string CharacteristicsString = "AA* R:HumanFemale W:FemaleShirt1,FemalePants2,FemaleTallShoes_White, C:Hair,3=0,FF2D1010; C:Eyes,3=0,FF46FF1D;2,FFFFFFFF,9A221F1F;C:Skin,3=0,FFFFE5E6;C:Pants1,3=0,FF376AB9;C:Undies,3=2,FFFFFFFF,80BFBFBF;C:Shirt,3=0,FFFBFBFB;2,FFFFFFFF,85FFFFFF;C:Pants,3=0,FF1C1A18;C:Pants Accent,3=0,FFD39E65;2,FFFFFFFF,9A221F1F;C:Lipstick,3=0,FFFF0000;2,FFFFFFFF,92880000;C:Shirt1,3=0,FFE43737;D:height=1726;headWidth=176A;upperWeight=1335;lowerWeight=1651;legsSize=137A;belly=1B5B;noseSize=154C;noseCurve=1D4C;noseInclination=ED8;nosePosition=158B;nosePronounced=FDC;noseFlatten=1111;chinSize=1414;chinPronounced=1D16;chinPosition=160E;mandibleSize=11F8;cheekSize=19A4;lowCheekPronounced=97F;lipsSize=E64;mouthSize=1C5D;eyeRotation=228D;eyeSize=1D8D;breastSize=1;breastCleavage=1;eyeSpacing=1B07;";
    private Material[] emotionMaterials;
    [HideInInspector] public Sprite[] emotionSprites;
    private Vector3[] avatarPositions;
    [HideInInspector] public int avatarCount;

    // TODO: remove placeholders
    public bool createAvatars = false; // placeholder for a call from the GameManager

    [HideInInspector] public GameObject[] avatars;
    [HideInInspector] public GameObject[] avatarNotes;
    [HideInInspector] public GameObject neutralAvatar;
    




    // just for debugging
    // Update is called once per frame
    void Update()
    {
        if (createAvatars)
        {
            createAvatars = false;
            InstantiateAvatars();
        }
    }



    public void InstantiateAvatars()
    {
        CreateEmotionSpritesAndDetermineAvatarCount();
        CalculatePositions();

        // Create the neutral avatar
        neutralAvatar =  Instantiate(AvatarPrefab);
        DynamicCharacterAvatar dca = neutralAvatar.GetComponent<DynamicCharacterAvatar>();

            if (!string.IsNullOrEmpty(CharacteristicsString))
            {
                dca.LoadAvatarDefinition(CharacteristicsString);  // old breastSize:578, breastcleveage: 1E64
                foreach (UMAWardrobeRecipe recipe in wardrobeItems) // TODO: does not work at the moment but maybe it is not needed anyways
                {
                    dca.preloadWardrobeRecipes.recipes.Add(new DynamicCharacterAvatar.WardrobeRecipeListItem(recipe));
                }
            }

        dca.BuildCharacter(true);

        // Create all the emotional avatars
        avatars = new GameObject[avatarCount];
        for (int i = 0; i < avatarCount; i++)
        {
            GameObject avatar = Instantiate(AvatarPrefab);
            DynamicCharacterAvatar DCA = avatar.GetComponent<DynamicCharacterAvatar>();

            if (!string.IsNullOrEmpty(CharacteristicsString))
            {
                DCA.LoadAvatarDefinition(CharacteristicsString);  // old breastSize:578, breastcleveage: 1E64
                foreach (UMAWardrobeRecipe recipe in wardrobeItems) // TODO: does not work at the moment but maybe it is not needed anyways
                {
                    DCA.preloadWardrobeRecipes.recipes.Add(new DynamicCharacterAvatar.WardrobeRecipeListItem(recipe));
                }
            }

            DCA.BuildCharacter(true);

            avatars[i] = avatar;

            StartCoroutine(ChangeMaterials());


            // Instantiate a chair for the avatar to sit on
            GameObject chair = GameObject.Instantiate(ChairPrefab);
            chair.transform.position = avatarPositions[i];
            // Make the chair face towards the center
            chair.transform.LookAt(Vector3.zero);
            //chair.transform.Rotate(new Vector3(0, 90, 0));
            // Put the avatar on the chair
            Transform seatPoint = chair.transform.Find("SeatPoint");
            avatar.transform.position = seatPoint.position;
            // Make the avatar face the chair's forward
            avatar.transform.LookAt(Vector3.zero);
            // TODO: Add UI elements floating above the avatars' heads

        }

        

        // Modify the neutral avatar's collider to allow the avatar to sit correctly 
        /*CapsuleCollider collider = neutralAvatar.GetComponent<CapsuleCollider>();
        collider.height = 1.0f; // reduce height
        collider.radius = 0.1f; // reduce radius
        collider.center = new Vector3(0, 1.1f, 0); // raise center*/

        neutralAvatar.SetActive(false);
    }




    private IEnumerator ChangeMaterials()
    {
        // Wait for as many frames as there are avatars created. Otherwise the avatars are not dressed correctly.
        yield return StartCoroutine(WaitFor.Frames(avatarCount)); 

        for (int i = 0; i < avatars.Length; i++)
        {
            SkinnedMeshRenderer renderer = avatars[i].GetComponentInChildren<SkinnedMeshRenderer>();

            // Get all the materials of the current avatar (gives a copy)
            Material[] mats = renderer.materials;
            // Change the material of the t-shirt
            mats[6] = emotionMaterials[i];
            // Reassign the array back, so that the changes have an effect
            renderer.materials = mats;

            // Change face expression settings 
            UMAExpressionPlayer explay = avatars[i].GetComponent<UMAExpressionPlayer>();
            explay.overrideMecanimJaw = true;

            // Modify the avatar's collider to allow the avatar to sit correctly on the chair
            CapsuleCollider collider = avatars[i].GetComponent<CapsuleCollider>();
            collider.height = 1.0f; // reduce height
            collider.radius = 0.1f; // reduce radius
            collider.center = new Vector3(0, 1.1f, 0); // raise center
        }
    }

    
    // Small class to wait for a specified number of frames.
    // Found here: https://ivanderevianko.com/2015/05/unity3d-waitforframes-in-coroutine 
    // Use like: 
    /*
    public IEnumerator CoroutineAction()
    {
        // do some actions here   
        yield return StartCoroutine(WaitFor.Frames(5)); // wait for 5 frames
        // do some actions after 5 frames
    }
    */
    public static class WaitFor
    {
        public static IEnumerator Frames(int frameCount)
        {
            while (frameCount > 0)
            {
                frameCount--;
                yield return null;
            }
        }
    }




    // From a local folder, load the emotion screenshots and create a material from them.
    // Store the emotion materials in an array.
    private void CreateEmotionSpritesAndDetermineAvatarCount()
    {
        Texture2D[] emotionTextures = Resources.LoadAll<Texture2D>("EmotionTextures");  // Possible to load pictures from OpenBrush folder, maybe change to that

        if (emotionTextures == null)
        {
            Debug.LogError("Texture not found at Resources/");
            return;
        }

        // By the number of emotion textures, we can determine the number of avatars to create
        avatarCount = emotionTextures.Length;

        // Create the materials from the emotion textures
        emotionMaterials = new Material[emotionTextures.Length];
        for (int i = 0; i < emotionTextures.Length; i++)
        {
            // Create a material using a standard shader
            Material mat = new Material(Shader.Find("Standard"));
            // Assign the texture
            mat.mainTexture = emotionTextures[i];
            // Add the material to the emotion materials list
            emotionMaterials[i] = mat;
        }

        // Create the sprites from the emotion textures 
        emotionSprites = new Sprite[emotionTextures.Length];
        for (int i = 0; i < emotionTextures.Length; i++)
        {
            Texture2D tex = emotionTextures[i];
            // Convert to Sprite
            Sprite sprite = Sprite.Create(tex, 
                                 new Rect(0, 0, tex.width, tex.height), 
                                 new Vector2(0.5f, 0.5f));
                                
            emotionSprites[i] = sprite;
        }

       
        
    
    }
    

    // Calculate the positions of the avatars so that they are sitting evenly distributed in a circle
    private void CalculatePositions()
    {
        float radius = 4f;
        avatarPositions = new Vector3[avatarCount];

        for (int i = 0; i < avatarCount; i++)
        {
            // Calculate angle in radians
            float angle = i * Mathf.PI * 2 / avatarCount;

            // Calculate x and z coordinates (y=0 for ground level)
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            Vector3 position = new Vector3(x, 0, z);

            // Store in array
            avatarPositions[i] = position;
        }
    }
}
