using System.Collections;
using System.Collections.Generic;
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

    // TODO: remove placeholders
    public int howMany; // has to be inferred by the numbers of emotion screenshots later
    public bool now = false; // placeholder for a call from the GameManager

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (now)
        {
            InstantiateAvatars();
            now = false;
        }
    }
    
    public void InstantiateAvatars()
    {
        for(int i = 0; i < howMany; i++)
        {
            GameObject avatar = GameObject.Instantiate(AvatarPrefab);
            var DCA = avatar.GetComponent<DynamicCharacterAvatar>();

            if (!string.IsNullOrEmpty(CharacteristicsString))
            {
                foreach (UMAWardrobeRecipe recipe in wardrobeItems)
                {
                    DCA.preloadWardrobeRecipes.recipes.Add(new DynamicCharacterAvatar.WardrobeRecipeListItem(recipe));
                }   

                DCA.LoadAvatarDefinition(CharacteristicsString);
            }

            avatar.transform.position = new Vector3(0f, 0.5f, 0f);
            avatar.SetActive(true);
        }
    }

    // Change the materials of the avatars' clothings so that they show "different emotions"
    private void ChangeMaterial()
    {

    }
    

    // Calculate the positions of the avatars so that they are sitting evenly distributed in a circle
    private Vector3[] CalculatePositions()
    {
        return new Vector3[0];
    }
}
