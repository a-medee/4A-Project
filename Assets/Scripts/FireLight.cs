using UnityEngine;

public class FireLight : MonoBehaviour
{
    private Light maLumiere;

    [Header("Réglages du Feu")]
    public float intensiteMin = 25f; // Lumière au plus faible
    public float intensiteMax = 35f; // Lumière au plus fort
    public float vitesse = 10.0f;     // Vitesse du scintillement

    void Start()
    {
        maLumiere = GetComponent<Light>();
    }

    void Update()
    {
        if (maLumiere != null)
        {
            // Mathf.PerlinNoise crée une variation douce et naturelle (pas robotique)
            float bruit = Mathf.PerlinNoise(Time.time * vitesse, 0);
            maLumiere.intensity = Mathf.Lerp(intensiteMin, intensiteMax, bruit);
        }
    }
}