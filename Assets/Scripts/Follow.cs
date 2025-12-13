using UnityEngine;

public class Follow : MonoBehaviour
{
    public GameObject objectToFollow;
    public Vector3 distance;

    // Update is called once per frame
    void Update()
    {
        transform.position = objectToFollow.transform.position;
        transform.rotation = objectToFollow.transform.rotation;
        if (distance != null)
        {
            transform.position = transform.position + distance;
        }
    }
}
