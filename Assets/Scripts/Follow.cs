using UnityEngine;

public class Follow : MonoBehaviour
{
    public GameObject objectToFollow;
    public float distance;
    public bool rotate = false;
    public bool hideObjectOnDisable = true;

    // Update is called once per frame
    void Update()
    {
        transform.position = objectToFollow.transform.position;
        if (rotate) transform.rotation = objectToFollow.transform.rotation;
        if (distance != null)
        {
            transform.position = transform.position - (-transform.up * distance);
        }
    }

    void OnDisable()
    {
        if (hideObjectOnDisable) objectToFollow.SetActive(false);
    }

    void OnEnable()
    {
        if (hideObjectOnDisable) objectToFollow.SetActive(true);
    }
}
