using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Objetivo a seguir")]
    public Transform target;

    [Header("Distancia (Offset)")]

    public Vector3 offset = new Vector3(0f, 4f, -6f);

    void LateUpdate()
    {
        if (target != null)
        {

            transform.position = target.position + offset;
        }
    }
}