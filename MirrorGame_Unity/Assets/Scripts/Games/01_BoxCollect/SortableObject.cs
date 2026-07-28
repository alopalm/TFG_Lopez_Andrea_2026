using UnityEngine;

public class SortableObject : MonoBehaviour
{
    public enum ColorType { Blue, Orange }
    public ColorType colorType;

    [HideInInspector] public bool scored = false;
    [HideInInspector] public Vector3 startPosition;
    [HideInInspector] public Quaternion startRotation;
}