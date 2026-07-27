using UnityEngine;

/// <summary>
/// Calibra automáticamente la ESCALA del avatar comparando la altura real del jugador
/// (posición Y de la cámara del headset, con Tracking Origin Mode = Floor) contra la
/// altura de los ojos del avatar en su pose por defecto (medida una vez al arrancar).
///
/// Misma lógica que usa IKTargetFollowVRRig para las manos (todo se calcula en base a
/// una referencia real del jugador), pero aplicado a la escala completa del cuerpo en
/// vez de a la posición de un target.
///
/// Uso:
///  - Colócalo en el objeto raíz del avatar (el mismo que tiene "IK Target Follow VR Rig").
///  - Asigna 'playerCamera' (Main Camera del XR Origin) y 'avatarHeadBone' (el hueso
///    de la cabeza del avatar, ej. mixamorig2:Head o mixamorig2:Neck).
///  - Llama a CalibrateHeight() cuando quieras recalcular (al iniciar sesión, con un
///    botón del menú, o automáticamente en Start tras un pequeño delay).
/// </summary>
public class CalibrateAvatarHeight : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("La cámara del jugador (Main Camera dentro de XR Origin). Su posición Y " +
             "debe representar la altura real sobre el suelo (Tracking Origin Mode = Floor).")]
    public Transform playerCamera;

    [Tooltip("Hueso de la cabeza/cuello del avatar, usado para medir su altura de ojos por defecto.")]
    public Transform avatarHeadBone;

    [Tooltip("El transform cuya Scale se ajustará (normalmente la raíz del avatar, ej. VRCharacter IK).")]
    public Transform avatarRoot;

    [Header("Límites de seguridad")]
    [Tooltip("Escala mínima y máxima permitida, para evitar resultados absurdos si la medición falla.")]
    public Vector2 scaleClamp = new Vector2(0.7f, 1.3f);

    float defaultEyeHeight = -1f;

    void Awake()
    {
        // Medimos la altura de ojos del avatar en su escala original (1), ANTES de aplicar
        // cualquier calibración previa. Esto asume que avatarRoot empieza en Scale = 1
        // y en Position.y = altura del suelo (0 si el suelo está en Y=0).
        if (avatarHeadBone != null && avatarRoot != null)
        {
            defaultEyeHeight = avatarHeadBone.position.y - avatarRoot.position.y;
        }
    }

    /// <summary>
    /// Recalcula y aplica la escala del avatar según la altura real actual del jugador.
    /// Llamar, por ejemplo, tras pedir al paciente que se ponga de pie en pose neutra.
    /// </summary>
    public void CalibrateHeight()
    {
        if (playerCamera == null || avatarRoot == null || defaultEyeHeight <= 0f)
        {
            Debug.LogWarning("CalibrateAvatarHeight: faltan referencias o la medición inicial fue inválida.");
            return;
        }

        float realEyeHeight = playerCamera.position.y - avatarRoot.position.y;

        float scaleFactor = realEyeHeight / defaultEyeHeight;
        scaleFactor = Mathf.Clamp(scaleFactor, scaleClamp.x, scaleClamp.y);

        avatarRoot.localScale = Vector3.one * scaleFactor;

        Debug.Log($"CalibrateAvatarHeight: altura real={realEyeHeight:F2}m, " +
                  $"altura por defecto={defaultEyeHeight:F2}m, escala aplicada={scaleFactor:F2}");
    }
}