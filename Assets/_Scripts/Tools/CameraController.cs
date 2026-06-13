using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 2f;
    [SerializeField] private float height = 1.5f;
    [SerializeField] private float rotationSpeed = 1f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 5f;
    [SerializeField] private float smoothTime = 0.1f;

    [Header("Rotation Limits")]
    [SerializeField] private float minXAngle = -10f; // Limite basse (en degrés)
    [SerializeField] private float maxXAngle = 60f;  // Limite haute (en degrés)
    

    private float currentDistance;
    private float currentXAngle = 20f; // Angle vertical actuel (en degrés)
    private float currentYAngle = 0f; // Angle horizontal actuel (en degrés)
    private Vector3 velocity = Vector3.zero;

    void Start()
    {
        currentDistance = distance; // Positionnement initial de la caméra
    }

    void LateUpdate()
    {
        // 1. Zoom avec la molette
        if (Mathf.Abs(ReadInputs.Instance.zoom) > 0.1f) // Si l'input de zoom existe
        {
            currentDistance -= ReadInputs.Instance.zoom * zoomSpeed; // On rétrécit la distance entre la caméra et la target
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }

        // 2. Rotation avec la souris (UNIQUEMENT si clic droit)
        if (ReadInputs.Instance.rightClick)
        {
            // Rotation horizontale (Y) - libre : on peut tourner tout autour
            currentYAngle += ReadInputs.Instance.look.x * rotationSpeed;

            // Rotation verticale (X) - limitée pour éviter le problème à la verticale du target ou aller sous le sol
            currentXAngle -= ReadInputs.Instance.look.y * rotationSpeed;
            currentXAngle = Mathf.Clamp(currentXAngle, minXAngle, maxXAngle);
        }

        // 3. Conversion des angles en quaternion
        Quaternion rotation = Quaternion.Euler(currentXAngle, currentYAngle, 0f);

        // 4. Calcule la position d'arrivée que la caméra doit atteindre avec le décalage de distance et de hauteur
        Vector3 offset = new Vector3(0, height, -currentDistance);
        Vector3 targetPosition = target.position + rotation * offset;

        // 5. Déplace la caméra de manière fluide (Slerp pour la rotation et SmoothDamp pour la position, idéal pour les mouvements de follow camera)
        // https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Vector3.SmoothDamp.html
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 10f * Time.deltaTime);
    }
}