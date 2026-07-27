using UnityEngine;

public class MirrorControllerPoseV2 : MonoBehaviour
{
    public Transform source;
    public Transform mirrorPlaneRoot;

    [Header("Ejes de Espejo")]
    public bool mirrorX = true;
    public bool mirrorY = false;
    public bool mirrorZ = false;

    public Vector3 rotationOffset;

    [Header("Cubo de Movimiento Seguro (Unity, respecto al pecho)")]
    public float minX_Unity = -0.40f;
    public float maxX_Unity = 0.40f;
    public float minY_Unity = -0.30f;
    public float maxY_Unity = 0.40f;
    public float minZ_Unity = 0.25f;
    public float maxZ_Unity = 0.80f;

    [Header("Registro de métricas")]
    public float intervaloRegistroMetricas = 0.5f;
    private float tiempoUltimoRegistro = 0f;
    void Start()
    {
        if (SessionManager.Instance != null)
        {
            var c = SessionManager.Instance.CurrentConfig;
            minX_Unity = c.calMinX;
            maxX_Unity = c.calMaxX;
            minY_Unity = c.calMinY;
            maxY_Unity = c.calMaxY;
            minZ_Unity = c.calMinZ;
            maxZ_Unity = c.calMaxZ;
        }
    }
    void LateUpdate()
    {
        if (source == null || mirrorPlaneRoot == null) return;

        // ---- POSICIÓN ----
        Vector3 localPos = mirrorPlaneRoot.InverseTransformPoint(source.position);

        if (mirrorX) localPos.x *= -1f;
        if (mirrorY) localPos.y *= -1f;
        if (mirrorZ) localPos.z *= -1f;

        // Clamp de seguridad
        localPos.x = Mathf.Clamp(localPos.x, minX_Unity, maxX_Unity);
        localPos.y = Mathf.Clamp(localPos.y, minY_Unity, maxY_Unity);
        localPos.z = Mathf.Clamp(localPos.z, minZ_Unity, maxZ_Unity);

        transform.position = mirrorPlaneRoot.TransformPoint(localPos);

        // ---- ROTACIÓN (reflexión real) ----
        Quaternion localRot = Quaternion.Inverse(mirrorPlaneRoot.rotation) * source.rotation;
        Vector3 euler = localRot.eulerAngles;

        if (mirrorX) { euler.y = -euler.y; euler.z = -euler.z; }
        if (mirrorY) { euler.x = -euler.x; euler.z = -euler.z; }
        if (mirrorZ) { euler.x = -euler.x; euler.y = -euler.y; }

        Quaternion mirroredRot = mirrorPlaneRoot.rotation * Quaternion.Euler(euler);
        transform.rotation = mirroredRot * Quaternion.Euler(rotationOffset);

        // Debug visual
        Debug.DrawLine(mirrorPlaneRoot.position, source.position, Color.green);
        Debug.DrawLine(mirrorPlaneRoot.position, transform.position, Color.red);

        // ---- Registro periódico de métricas (usa localPos, NO mirroredLocalPos) ----
        if (Time.time - tiempoUltimoRegistro >= intervaloRegistroMetricas)
        {
            RegistrarAmplitudMovimiento(localPos);
            tiempoUltimoRegistro = Time.time;
        }
    }

    public void RegistrarAmplitudMovimiento(Vector3 posicionLocal)
    {
        float distanciaDesdeCentroX = Mathf.Abs(posicionLocal.x);
        float distanciaDesdeCentroZ = posicionLocal.z - minZ_Unity;

        if (MetricsManager.Instance != null)
        {
            MetricsManager.Instance.RegistrarAmplitud(distanciaDesdeCentroX, distanciaDesdeCentroZ, posicionLocal);
        }
    }
}