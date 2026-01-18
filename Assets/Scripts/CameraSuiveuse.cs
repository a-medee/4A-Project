using UnityEngine;

public class CameraSuiveuse : MonoBehaviour
{
    [Header("Cible")]
    public Transform cible;

    [Header("Réglages Position")]
    public Vector3 offset = new Vector3(-0.2f, 0.2f, -2f);
    public float fluiditeMouvement = 0.125f;

    [Header("Réglages Rotation")]
    public bool rotationAutomatique = false;
    public float fluiditeRotation = 0.05f;

    // On supprime "hauteurRegard" pour la rotation car on veut rester PLAT.

    void LateUpdate()
    {
        if (cible == null) return;

        // --- 1. POSITION (Inchangé) ---
        Vector3 positionFinale;
        if (rotationAutomatique)
        {
            Vector3 forwardPlat = cible.forward;
            forwardPlat.y = 0f; forwardPlat.Normalize();
            positionFinale = cible.position - (forwardPlat * Mathf.Abs(offset.z)) + (Vector3.up * offset.y);
        }
        else
        {
            positionFinale = cible.position + offset;
        }
        transform.position = Vector3.Lerp(transform.position, positionFinale, fluiditeMouvement);

        // --- 2. ROTATION (CORRECTION "CHARIOT PLAT") ---

        // On calcule la direction vers la cible
        Vector3 direction = cible.position - transform.position;

        // 🛑 STOP ! On écrase la hauteur.
        // On force la direction à être strictement horizontale.
        // Le XR Origin ne penchera plus jamais vers le sol.
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            // On calcule la rotation (qui sera purement horizontale, autour de Y)
            Quaternion rotationCible = Quaternion.LookRotation(direction, Vector3.up);

            // On applique
            transform.rotation = Quaternion.Slerp(transform.rotation, rotationCible, fluiditeRotation);
        }
    }
}