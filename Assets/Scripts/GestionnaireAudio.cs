using UnityEngine;

public class GestionnaireAudio : MonoBehaviour
{
    [SerializeField] private AudioSource musique;
    [SerializeField] private AudioSource attaqueBoss;

    /// <summary>
    /// Se fait une fois au lancement du jeu
    /// </summary>
    private void Start()
    {
        musique.Play();
    }

    /// <summary>
    /// Permet de faire jouer le son d'une attaque du boss
    /// </summary>
    public void JouerAttaqueBoss()
    {
        attaqueBoss.Play();
    }
}