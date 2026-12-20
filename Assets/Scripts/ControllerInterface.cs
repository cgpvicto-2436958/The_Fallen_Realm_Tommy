using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControllerInterface : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI tipsTexte;
    [SerializeField] private TextMeshProUGUI nomBoss;
    [SerializeField] private TextMeshProUGUI bossBattuTexte;
    [SerializeField] private Image remplissageJoueur;
    [SerializeField] private Image remplissageBoss;

    [SerializeField] private GameObject ecranMort;

    [SerializeField] private GameObject barreJoueur;

    [SerializeField] private GameObject menuPause;
    [SerializeField] private GameObject barreBoss;
    [SerializeField] private GameObject sourceAudio;

    /// <summary>
    /// S'exécute une fois au lancement
    /// </summary>
    void Start()
    {
        if (ecranMort != null)
            ecranMort.SetActive(false);

        if (menuPause != null)
            menuPause.SetActive(false);

        if (barreBoss != null)
            barreBoss.SetActive(false);
    }

    /// <summary>
    /// S'exécute à chaque frame
    /// </summary>
    void Update()
    {

    }

    /// <summary>
    /// Change le texte qui affiche quel boss a été battu
    /// </summary>
    /// <param name="texte">Nouveau texte</param>
    public void ChangerBossBattu(string texte)
    {
        bossBattuTexte.text = texte;
    }

    /// <summary>
    /// Change le texte de tips
    /// </summary>
    /// <param name="texte">Nouveau texte</param>
    public void ChangerTipsTexte(string texte)
    {
        tipsTexte.text = texte;
    }

    /// <summary>
    /// Réinitialise le texte de tips
    /// </summary>
    public void ResetTipsTexte()
    {
        tipsTexte.text = "";
    }

    /// <summary>
    /// Change le nom du boss
    /// </summary>
    /// <param name="texte">Nouveau texte</param>
    public void ChangerNomBoss(string texte)
    {
        nomBoss.text = texte;
    }

    /// <summary>
    /// Réinitialise le nom du boss
    /// </summary>
    public void ResetNomBoss()
    {
        nomBoss.text = "";
    }

    /// <summary>
    /// Change le remplissage de la vie du joueur
    /// </summary>
    /// <param name="ratio">Le ratio de remplissage</param>
    public void ChangerRemplissageJoueur(float ratio)
    {
        remplissageJoueur.fillAmount = Mathf.Clamp01(ratio);
    }

    /// <summary>
    /// Change le remplissage de vie du boss
    /// </summary>
    /// <param name="ratio">Le ratio de remplissage</param>
    public void ChangerRemplissageBoss(float ratio)
    {
        remplissageBoss.fillAmount = Mathf.Clamp01(ratio);
    }

    /// <summary>
    /// Affiche l'écran de mort du joueur
    /// </summary>
    public void AfficherEcranMort()
    {
        if (ecranMort != null)
            ecranMort.SetActive(true);

        if (barreJoueur != null)
            barreJoueur.SetActive(false);
    }

    /// <summary>
    /// Ferme l'écran de mort du joueur
    /// </summary>
    public void CacherEcranMort()
    {
        if (ecranMort != null)
            ecranMort.SetActive(false);

        if (barreJoueur != null)
            barreJoueur.SetActive(true);
    }

    /// <summary>
    /// Affiche le menu de pause
    /// </summary>
    public void AfficherMenuPause()
    {
        if (menuPause != null)
            menuPause.SetActive(true);
    }

    /// <summary>
    /// Cache le menu de pause
    /// </summary>
    public void CacherMenuPause()
    {
        if (menuPause != null)
            menuPause.SetActive(false);
    }

    /// <summary>
    /// Affiche la barre de vie et de nom du boss
    /// </summary>
    /// <param name="valeur">si elle doit être activée ou non</param>
    public void AfficherBarreBoss(bool valeur)
    {
        if (barreBoss.activeInHierarchy == valeur)
            return;

        barreBoss.SetActive(valeur);
    }

    /// <summary>
    /// Change l'état du son
    /// </summary>
    public void ActiverSon()
    {
        if(sourceAudio != null)
            sourceAudio.SetActive(!sourceAudio.activeInHierarchy);
    }

}