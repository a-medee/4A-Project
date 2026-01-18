using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public string nomSceneJeu = "SampleScene";

    public void LancerJeu()
    {
        SceneManager.LoadScene(nomSceneJeu);
    }

    public void QuitterJeu()
    {
        Debug.Log("Tentative de fermeture...");

        StopAllCoroutines();

#if UNITY_EDITOR
        // Dans l'éditeur, on arrête simplement le mode Play
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // Dans le vrai jeu (Build)
        Application.Quit();
#endif
    }
    private void OnApplicationQuit()
    {
        Debug.Log("L'application est en train de se fermer proprement.");
    }
}