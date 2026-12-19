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

    void Start()
    {
        if (ecranMort != null)
            ecranMort.SetActive(false);

        if (menuPause != null)
            menuPause.SetActive(false);

        if (barreBoss != null)
            barreBoss.SetActive(false);
    }

    void Update()
    {

    }

    public void ChangerBossBattu(string texte)
    {
        bossBattuTexte.text = texte;
    }

    public void ChangerTipsTexte(string texte)
    {
        tipsTexte.text = texte;
    }

    public void ResetTipsTexte()
    {
        tipsTexte.text = "";
    }

    public void ChangerNomBoss(string texte)
    {
        nomBoss.text = texte;
    }

    public void ResetNomBoss()
    {
        nomBoss.text = "";
    }

    public void ChangerRemplissageJoueur(float ratio)
    {
        remplissageJoueur.fillAmount = Mathf.Clamp01(ratio);
    }

    public void ChangerRemplissageBoss(float ratio)
    {
        remplissageBoss.fillAmount = Mathf.Clamp01(ratio);
    }

    public void AfficherEcranMort()
    {
        if (ecranMort != null)
            ecranMort.SetActive(true);

        if (barreJoueur != null)
            barreJoueur.SetActive(false);
    }

    public void CacherEcranMort()
    {
        if (ecranMort != null)
            ecranMort.SetActive(false);

        if (barreJoueur != null)
            barreJoueur.SetActive(true);
    }

    public void AfficherMenuPause()
    {
        if (menuPause != null)
            menuPause.SetActive(true);
    }

    public void CacherMenuPause()
    {
        if (menuPause != null)
            menuPause.SetActive(false);
    }

    public void AfficherBarreBoss(bool valeur)
    {
        if (barreBoss.activeInHierarchy == valeur)
            return;

        barreBoss.SetActive(valeur);
    }

    public void ActiverSon()
    {
        if(sourceAudio != null)
            sourceAudio.SetActive(!sourceAudio.activeInHierarchy);
    }

}