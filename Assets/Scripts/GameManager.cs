using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Interface")]
    public GameObject panneauVictoire;      // Ton Canvas 2D "Bravo"
    public GameObject texteZoneExpedition;  // Ton Canvas 3D "Zone Expédition" (NOUVEAU)

    // Variable pour savoir si c'est fini
    public bool jeuTermine = false;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    void Start()
    {
        // État initial
        if (panneauVictoire != null) panneauVictoire.SetActive(false);
        if (texteZoneExpedition != null) texteZoneExpedition.SetActive(true); // On s'assure qu'il est là au début

        Time.timeScale = 1;
        jeuTermine = false;
    }

    public void DeclencherVictoire()
    {
        Debug.Log("Victoire !");
        jeuTermine = true;

        // 1. AFFICHER L'ÉCRAN DE FIN
        if (panneauVictoire != null) panneauVictoire.SetActive(true);

        // 2. CACHER LE TEXTE 3D (C'est ici que ça se passe)
        if (texteZoneExpedition != null) texteZoneExpedition.SetActive(false);

        // 3. ARRÊTER LE TEMPS
        // L'Avatar et le Marchand seront figés.
        // La Caméra continuera de voler (car elle utilise unscaledDeltaTime).
        Time.timeScale = 0;
    }

    public void RetourMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}