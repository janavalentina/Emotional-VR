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
    // Characteristics of avatar
    [TextArea(3, 12)]
    public string CharacteristicsString;
    Material[] emotionMaterials;

    // TODO: remove placeholders
    public bool createAvatars = false; // placeholder for a call from the GameManager
    public bool changeMaterial = false;

    private GameObject[] avatars;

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
        if (changeMaterial)
        {
            changeMaterial = false;
            ChangeMaterials();
        }
    }

    public void InstantiateAvatars()
    {
        emotionMaterials = GetEmotionMaterials();
        avatars = new GameObject[emotionMaterials.Length];
        for (int i = 0; i < emotionMaterials.Length; i++)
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
            
            avatar.transform.position = new Vector3(0f, 0.5f, 0f);
            //avatar.SetActive(true);

            
            avatars[i] = avatar;
        }
    }
    

    // Change the materials of the avatars' clothings so that they show "different emotions"
    private void ChangeMaterials()
    {
        foreach(GameObject avatar in avatars)
        {
            Debug.Log(avatar);
            DynamicCharacterAvatar DCA = avatar.GetComponent<DynamicCharacterAvatar>();
            foreach (SlotData slot in DCA.umaData.umaRecipe.slotDataList)
                {
                    if (slot == null) continue;
                    if (slot.asset == null) continue;

                    // Change UMA material's Unity material
                    if (slot.material != null && emotionMaterials[0] != null)
                    {
                        slot.material.material = emotionMaterials[0];
                    }

                }
        }
    }


    private Material[] GetEmotionMaterials()
    {
        Debug.Log(Directory.GetCurrentDirectory());
        Material[] emotionMaterials = Resources.LoadAll<Material>("EmotionMaterials");
        return emotionMaterials;
    }
    

    // Calculate the positions of the avatars so that they are sitting evenly distributed in a circle
    private Vector3[] CalculatePositions()
    {
        return new Vector3[0];
    }
}
