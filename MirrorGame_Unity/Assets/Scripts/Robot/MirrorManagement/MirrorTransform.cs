using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MirrorTransform : MonoBehaviour
{
    public Transform source;
    public Transform mirrorPlaneRoot;

    public bool mirrorX = true;
    public bool mirrorY = false;
    public bool mirrorZ = false;

    public Vector3 rotationOffset;

    void LateUpdate()
    {
        if (source == null || mirrorPlaneRoot == null) return;

        Vector3 localPos = mirrorPlaneRoot.InverseTransformPoint(source.position);

        if (mirrorX) localPos.x *= -1f;
        if (mirrorY) localPos.y *= -1f;
        if (mirrorZ) localPos.z *= -1f;

        transform.position = mirrorPlaneRoot.TransformPoint(localPos);

        Quaternion localRot = Quaternion.Inverse(mirrorPlaneRoot.rotation) * source.rotation;
        Vector3 euler = localRot.eulerAngles;

        if (mirrorX)
        {
            euler.y = -euler.y;
            euler.z = -euler.z;
        }

        if (mirrorY)
        {
            euler.x = -euler.x;
            euler.z = -euler.z;
        }

        if (mirrorZ)
        {
            euler.x = -euler.x;
            euler.y = -euler.y;
        }

        Quaternion mirroredRot = mirrorPlaneRoot.rotation * Quaternion.Euler(euler);
        transform.rotation = mirroredRot * Quaternion.Euler(rotationOffset);
    }
}