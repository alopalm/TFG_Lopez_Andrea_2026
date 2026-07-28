using UnityEngine;

public class MirrorPlaneHideController : MonoBehaviour
{
    public Transform mirrorPlane;
    public Transform trackedTarget;
    public GameObject visualToHide;

    public float hideThreshold = 0.08f;
    public bool hideWhenCrossingPositiveX = true;

    void Update()
    {
        if (mirrorPlane == null || trackedTarget == null || visualToHide == null)
            return;

        Vector3 localPos = mirrorPlane.InverseTransformPoint(trackedTarget.position);

        bool shouldHide;

        if (hideWhenCrossingPositiveX)
            shouldHide = localPos.x > hideThreshold;
        else
            shouldHide = localPos.x < -hideThreshold;

        visualToHide.SetActive(!shouldHide);
    }
}