using UnityEngine;
using TMPro;
using System.Collections;

public class MerchantController : MonoBehaviour
{
    [Header("Route & Configuration")]
    public Transform pointDepart;
    public Transform pointArret;
    public Transform pointFin;
    public GameObject chariotModele;
    public Collider zoneExpedition;

    [Header("Statistiques (Interface)")]
    public TextMeshProUGUI txtArgent;   
    public TextMeshProUGUI txtEpees;    
    public TextMeshProUGUI txtChaises;  
    public TextMeshProUGUI txtInfo;     

    [Header("Réglages Jeu")]
    public float vitesse = 4.0f;
    public float tempsChargement = 3.0f;
    public float delaiRetour = 15.0f;

    [Header("Conditions de Victoire")]
    public int objectifOr = 100;

    [Header("Audio")]
    public AudioSource sourceAudioChariot; 
    public AudioClip sonOr; // Le bruit des pièces

    
    private int totalOr = 0;
    private int totalEpees = 0;
    private int totalChaises = 0;

    // États
    private float timer;
    private bool enRoute = false;
    private bool aLArret = false;
    private bool repart = false;


   
    void Start()
    {
        timer = delaiRetour;
        if (chariotModele != null) chariotModele.SetActive(false);
        UpdateUI(); // Met à jour les textes à 0 au début
    }

    void Update()
    {
        // 1. Timer avant arrivée
        if (!enRoute && !aLArret && !repart)
        {
            timer -= Time.deltaTime;
            if (txtInfo != null) txtInfo.text = "Marchand : " + Mathf.Ceil(timer) + "s";
            if (timer <= 0) LancerMarchand();
        }

        // 2. Déplacement du chariot
        if (enRoute && chariotModele != null) DeplacerChariot();
    }

    void LancerMarchand()
    {
        enRoute = true;
        chariotModele.SetActive(true);
        chariotModele.transform.position = pointDepart.position;
        chariotModele.transform.LookAt(pointArret);
        if (txtInfo != null) txtInfo.text = "Le marchand arrive !";
    }

    void DeplacerChariot()
    {
        Vector3 cible = repart ? pointFin.position : pointArret.position;
        chariotModele.transform.position = Vector3.MoveTowards(chariotModele.transform.position, cible, vitesse * Time.deltaTime);

        if (Vector3.Distance(chariotModele.transform.position, cible) < 0.1f)
        {
            if (!repart) StartCoroutine(ProcessusVente());
            else ResetCycle();
        }
    }

    IEnumerator ProcessusVente()
    {
        aLArret = true;
        enRoute = false;
        if (txtInfo != null) txtInfo.text = "Inspection...";

        yield return new WaitForSeconds(1.0f);


        VendreObjets();

        if (txtInfo != null) txtInfo.text = "Chargement...";
        yield return new WaitForSeconds(tempsChargement);

        aLArret = false;
        enRoute = true;
        repart = true;
        chariotModele.transform.LookAt(pointFin);
        if (txtInfo != null) txtInfo.text = "Au revoir !";
    }

    void VendreObjets()
    {
        Vector3 centre = zoneExpedition.bounds.center;
        Vector3 taille = zoneExpedition.bounds.extents;

        Collider[] objets = Physics.OverlapBox(centre, taille, zoneExpedition.transform.rotation);

        int gainCeTour = 0;

        foreach (Collider col in objets)
        {
            if (col.CompareTag("ProduitFini"))
            {
                // ANALYSE DU NOM (C'est ici qu'on fait la différence !)
                string nomObjet = col.name.ToLower(); // On met tout en minuscule pour éviter les erreurs

                if (nomObjet.Contains("epee") || nomObjet.Contains("sword"))
                {
                    totalEpees++;
                    gainCeTour += 15; // Une épée vaut 15 Or
                }
                else if (nomObjet.Contains("chaise") || nomObjet.Contains("chair"))
                {
                    totalChaises++;
                    gainCeTour += 10; // Une chaise vaut 10 Or
                }
                else
                {
                    // Objet inconnu mais fini 
                    gainCeTour += 5;
                }

                Destroy(col.gameObject); // Le marchand prend l'objet
            }
        }
      
        totalOr += gainCeTour;

        if (gainCeTour > 0 && sourceAudioChariot != null && sonOr != null)
        {
            sourceAudioChariot.PlayOneShot(sonOr);
        }

        if (GameManager.instance != null)
        {
            if (totalOr >= objectifOr)
            {
                GameManager.instance.DeclencherVictoire();
            }
        }
        else
        {
            Debug.LogWarning("Attention : Pas de GameManager trouvé dans la scène !");
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (txtArgent != null) txtArgent.text = "Or Total : " + totalOr;
        if (txtEpees != null) txtEpees.text = "Épées vendues : " + totalEpees;
        if (txtChaises != null) txtChaises.text = "Chaises \nvendues : " + totalChaises;
    }

    void ResetCycle()
    {
        enRoute = false;
        repart = false;
        chariotModele.SetActive(false);
        timer = delaiRetour;
    }
}