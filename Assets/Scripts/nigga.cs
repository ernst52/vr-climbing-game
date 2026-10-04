using UnityEngine;

public class SetClipPlane : MonoBehaviour
{
    void Start()
    {
        GetComponent<Camera>().farClipPlane = 10000f;
    }
}