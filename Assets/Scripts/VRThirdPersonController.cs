using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(CharacterController))]
public class VRThirdPersonController : MonoBehaviour
{
    [Header("Réglages")]
    public float vitesse = 4.0f;
    public float rayonAimant = 1.5f;

    [Header("Inputs VR")]
    public ActionBasedController manetteController;
    public InputActionProperty inputDeplacement;
    public InputActionProperty inputAction;

    [Header("Zones de Spawn")]
    public Transform pointSpawnEpee;
    public Transform pointSpawnChaise;

    [Header("Références")]
    public GameObject prefabEpee, prefabChaise, fxEtincelle, fxSciure;
    public Transform mains;
    public TextMeshProUGUI txtInventaire;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip sonMarteau, sonPrendre;

    private CharacterController cc;
    private Animator anim;
    private string typeEnMain = "";
    private int stock = 0;
    private int progressionCraft = 0;
    private GameObject objetPorte;
    private bool actionLock = false;

    // NOUVEAU : Timer pour ne pas reprendre l'objet tout de suite
    private float cooldownAimant = 0f;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (GameManager.instance != null && GameManager.instance.jeuTermine) return;

        // GESTION DU TIMER COOL-DOWN
        if (cooldownAimant > 0)
        {
            cooldownAimant -= Time.deltaTime;
        }

        // --- 1. MOUVEMENT ---
        Vector2 input = inputDeplacement.action?.ReadValue<Vector2>() ?? Vector2.zero;
        if (input == Vector2.zero)
        {
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Z)) input.y = 1;
            if (Input.GetKey(KeyCode.S)) input.y = -1;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.Q)) input.x = -1;
            if (Input.GetKey(KeyCode.D)) input.x = 1;
        }

        Vector3 dir = new Vector3(input.x, 0, input.y).normalized;

        if (dir.magnitude >= 0.1f)
        {
            cc.Move(dir * vitesse * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), 10f * Time.deltaTime);
            anim.SetFloat("Vitesse", 1);
        }
        else { anim.SetFloat("Vitesse", 0); }

        cc.Move(Vector3.down * 9.8f * Time.deltaTime);

        // --- 2. SYSTÈME AIMANT (Avec Sécurité Timer) ---
        // On active l'aimant SEULEMENT si le cooldown est fini (<= 0)
        if (objetPorte == null && cooldownAimant <= 0)
        {
            DetecterRamassageAuto();
        }

        // --- 3. ACTION MANUELLE (Déposer / Récolter) ---
        bool press = (inputAction.action?.IsPressed() ?? false) || Input.GetKey(KeyCode.Space);
        if (press && !actionLock)
        {
            TenterInteractionManuelle();
            actionLock = true;
        }
        else if (!press) { actionLock = false; }
    }

    void DetecterRamassageAuto()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, rayonAimant);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("ProduitFini"))
            {
                string nomObjet = hit.gameObject.name.ToLower();

                // Uniquement les épées en auto
                if (nomObjet.Contains("epee") || nomObjet.Contains("sword"))
                {
                    Ramasser(hit.gameObject);
                    return;
                }
            }
        }
    }

    void TenterInteractionManuelle()
    {
        // CAS 1 : On porte un objet -> On le pose
        if (objetPorte)
        {
            Lacher();
            return;
        }

        // CAS 2 : Mains vides -> On agit sur l'environnement
        Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * 0.8f, 0.8f);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("SourceBois")) { Recolter("Bois"); return; }
            if (hit.CompareTag("SourceFer")) { Recolter("Fer"); return; }
            if (hit.CompareTag("Anvil")) { Crafter(); return; }

            // Ramassage manuel (pour les chaises ou si l'aimant a raté)
            if (hit.CompareTag("ProduitFini")) { Ramasser(hit.gameObject); return; }
        }
        anim.SetTrigger("Travail");
    }

    void Recolter(string type)
    {
        anim.SetTrigger("Ramasser");
        EnvoyerVibration(0.3f, 0.1f);
        typeEnMain = type;
        stock++;
        if (audioSource) audioSource.PlayOneShot(sonPrendre);
        UpdateUI();
    }

    void Crafter()
    {
        int coutRessource = (typeEnMain == "Bois") ? 5 : 3;
        Transform pointEffet = (typeEnMain == "Fer") ? pointSpawnEpee : pointSpawnChaise;
        if (pointEffet == null) pointEffet = transform;

        if (typeEnMain == "" || stock < coutRessource)
        {
            EnvoyerVibration(0.2f, 0.05f);
            return;
        }

        anim.SetTrigger("Travail");
        if (audioSource) audioSource.PlayOneShot(sonMarteau);
        EnvoyerVibration(0.8f, 0.15f);
        Instantiate(typeEnMain == "Fer" ? fxEtincelle : fxSciure, pointEffet.position, Quaternion.identity);

        progressionCraft++;

        if (progressionCraft >= 3)
        {
            if (typeEnMain == "Fer") Instantiate(prefabEpee, pointSpawnEpee.position, Quaternion.identity);
            else Instantiate(prefabChaise, pointSpawnChaise.position, Quaternion.identity);

            stock -= coutRessource;
            progressionCraft = 0;
            if (stock <= 0) { typeEnMain = ""; stock = 0; }
            EnvoyerVibration(0.5f, 0.5f);
            UpdateUI();
        }
    }

    void Ramasser(GameObject obj)
    {
        EnvoyerVibration(0.3f, 0.1f);
        objetPorte = obj;
        obj.transform.SetParent(mains);
        obj.transform.localPosition = Vector3.zero;
        obj.transform.localRotation = Quaternion.identity;
        obj.GetComponent<Rigidbody>().isKinematic = true;
        obj.GetComponent<Collider>().enabled = false;
    }

    void Lacher()
    {
        if (!objetPorte) return;

        EnvoyerVibration(0.2f, 0.1f);

        // 1. On libère l'objet
        objetPorte.transform.SetParent(null);
        objetPorte.GetComponent<Rigidbody>().isKinematic = false;
        objetPorte.GetComponent<Collider>().enabled = true;
        objetPorte = null;

        // 2. IMPORTANT : On lance le Cooldown
        // Pendant 2 secondes, l'aimant ne marchera plus.
        cooldownAimant = 2.0f;
    }

    void UpdateUI()
    {
        if (txtInventaire)
        {
            string info = typeEnMain;
            if (typeEnMain == "Bois") info += " (" + stock + "/5)";
            else if (typeEnMain == "Fer") info += " (" + stock + "/3)";
            else info = "Mains vides";
            txtInventaire.text = info;
        }
    }

    void EnvoyerVibration(float force, float duree)
    {
        if (manetteController != null) manetteController.SendHapticImpulse(force, duree);
    }
}