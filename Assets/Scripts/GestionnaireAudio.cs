using UnityEngine;

public class GestionnaireAudio : MonoBehaviour
{
    [SerializeField] private AudioSource musique;
    [SerializeField] private AudioSource attaqueBoss;

    private void Start()
    {
        musique.Play();
    }

    public void JouerAttaqueBoss()
    {
        attaqueBoss.Play();
    }
}