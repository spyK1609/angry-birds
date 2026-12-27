using UnityEngine;

public class ParallaxEffectScript : MonoBehaviour
{
    [Range(0f, 1f)] public float factor = 0.5f;
    private Transform cam;
    private Vector3 startPos, camStartPos;
    void Start()
    {
        cam = Camera.main.transform;
        startPos = transform.position;
        camStartPos = cam.position;
    }

    void LateUpdate()
    {
        transform.position = startPos + (cam.position - camStartPos) * factor;
    }
}
