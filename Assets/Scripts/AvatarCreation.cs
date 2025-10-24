using System.Collections;
using System.Collections.Generic;
using System;
using System.IO;
using UnityEngine;
using UMA;
using UMA.CharacterSystem;

public class AvatarCreation : MonoBehaviour
{
    public RuntimeAnimatorController raceController; // TODO: check if needed
    public List<UMAWardrobeRecipe> wardrobeItems;
    public GameObject AvatarPrefab;
    public GameObject ChairPrefab;
    // Characteristics of avatar
    [TextArea(3, 12)]
    public string CharacteristicsString = "AA* R:HumanFemale W:FemaleShirt1,FemalePants2,FemaleTallShoes_White, C:Hair,3=0,FF2D1010; C:Eyes,3=0,FF46FF1D;2,FFFFFFFF,9A221F1F;C:Skin,3=0,FFFFE5E6;C:Pants1,3=0,FF376AB9;C:Undies,3=2,FFFFFFFF,80BFBFBF;C:Shirt,3=0,FFFBFBFB;2,FFFFFFFF,85FFFFFF;C:Pants,3=0,FF1C1A18;C:Pants Accent,3=0,FFD39E65;2,FFFFFFFF,9A221F1F;C:Lipstick,3=0,FFFF0000;2,FFFFFFFF,92880000;C:Shirt1,3=0,FFE43737;D:height=1726;headWidth=176A;upperWeight=1335;lowerWeight=1651;legsSize=137A;belly=1B5B;noseSize=154C;noseCurve=1D4C;noseInclination=ED8;nosePosition=158B;nosePronounced=FDC;noseFlatten=1111;chinSize=1414;chinPronounced=1D16;chinPosition=160E;mandibleSize=11F8;cheekSize=19A4;lowCheekPronounced=97F;lipsSize=E64;mouthSize=1C5D;eyeRotation=228D;eyeSize=1D8D;breastSize=1;breastCleavage=1;eyeSpacing=1B07;";
    private Material[] emotionMaterials;
    private Vector3[] avatarPositions;

    private int avatarCount;

    // TODO: remove placeholders
    public bool createAvatars = false; // placeholder for a call from the GameManager
    public bool changeMaterials = false; //

    GameObject[] avatars;



    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (createAvatars)
        {
            createAvatars = false;
            InstantiateAvatars();
        }
        if (changeMaterials)
        {
            changeMaterials = false;
            ChangeMaterials();
        }
    }

    public void InstantiateAvatars()
    {
        GetEmotionMaterials();
        CalculatePositions();
        

        avatars = new GameObject[avatarCount];
        for (int i = 0; i < avatarCount; i++)
        {
            GameObject avatar = GameObject.Instantiate(AvatarPrefab);
            DynamicCharacterAvatar DCA = avatar.GetComponent<DynamicCharacterAvatar>();

            if (!string.IsNullOrEmpty(CharacteristicsString))
            {
                DCA.LoadAvatarDefinition(CharacteristicsString);  // old breastSize:578, breastcleveage: 1E64
                foreach (UMAWardrobeRecipe recipe in wardrobeItems) // TODO: does not work at the moment
                {
                    DCA.preloadWardrobeRecipes.recipes.Add(new DynamicCharacterAvatar.WardrobeRecipeListItem(recipe));
                }
            }

            DCA.BuildCharacter(true);

            avatars[i] = avatar;


            // Instantiate a chair for the avatar to sit on
            GameObject chair = GameObject.Instantiate(ChairPrefab);
            chair.transform.position = avatarPositions[i];
            // Make the chair face towards the center
            chair.transform.LookAt(Vector3.zero);  // TODO: fix chairs not facing center
            // Put the avatar on the chair
            Transform seatPoint = chair.transform.Find("SeatPoint");
            avatar.transform.position = seatPoint.position;
            // Make the avatar face the chair's forward
            avatar.transform.LookAt(Vector3.zero);
        }
    }


    



    private void ChangeMaterials()
    {
        for (int i = 0; i < avatars.Length; i++)
        {
            DynamicCharacterAvatar DCA = avatars[i].GetComponent<DynamicCharacterAvatar>();
            // Change the material of the avatar to an emotion material
            foreach (SlotData slot in DCA.umaData.umaRecipe.slotDataList)
            {
                if (slot == null || slot.asset == null) continue;
                if (slot.slotName != "FemaleTshirt01" && slot.slotName != "FemaleTallShoes" && slot.slotName != "FemalePants1") continue;

                if (slot.material != null && emotionMaterials[i] != null)
                {
                    Material matInstance = Instantiate(emotionMaterials[i]); // TODO: fix avatars wearing the same emotion material
                    slot.material.material = matInstance;
                }

            }
            DCA.BuildCharacter(true);
        }
    }




    // From a local folder, load the emotion screenshots and create a material from them.
    // Store the emotion materials in an array.
    // TODO: get emotion screenshots and create a material from them
    private void GetEmotionMaterials()
    {
        Texture2D[] emotionTextures = Resources.LoadAll<Texture2D>("EmotionTextures");
        emotionMaterials = Resources.LoadAll<Material>("EmotionMaterials");
        avatarCount = emotionMaterials.Length;
    }
    

    // Calculate the positions of the avatars so that they are sitting evenly distributed in a circle
    private void CalculatePositions()
    {
        float radius = 5f;
        avatarPositions = new Vector3[avatarCount];

        for (int i = 0; i < avatarCount; i++)
        {
            // Calculate angle in radians
            float angle = i * Mathf.PI * 2 / avatarCount;

            // Calculate x and z coordinates (keeping y = 0 for ground level)
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            Vector3 position = new Vector3(x, 0, z);

            // Store in array
            avatarPositions[i] = position;
        }
    }
}
