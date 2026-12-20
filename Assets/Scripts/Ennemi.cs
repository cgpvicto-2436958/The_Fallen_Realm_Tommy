using UnityEngine;

/// <summary>
/// Aucun ennemi n'a été implémenté pour l'instant
/// </summary>
public class Ennemi : MonoBehaviour
{

    [SerializeField] private int degats;
    [SerializeField] private float vitesse;
    [SerializeField] private Transform joueur;
    private Rigidbody rb;
    private int pv;
    private bool vivant;

    /// <summary>
    /// Méthode qui se fait une fois au lancement
    /// </summary>
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        vivant = false;
    }

    /// <summary>
    /// Se fait une fois par frame au moment de faire la physique
    /// </summary>
    void FixedUpdate()
    {
        Avancer();
    }

    /// <summary>
    /// Permet à un ennemi de recevoir des dégats
    /// </summary>
    /// <param name="degatsRecus">le nombre de dégats</param>
    private void RecevoirDegats(int degatsRecus) 
    {
        if (pv <= 0) 
        {
            vivant = false;
        }
        pv -= degatsRecus;
    }

    /// <summary>
    /// Permet à un ennemi d'infliger des dégats
    /// </summary>
    /// <param name="vieAutre">La vie de l'autre</param>
    /// <returns>La vie restante à l'autre</returns>
    private int InfligerDegats(int vieAutre) 
    {
        return vieAutre -= degats;
    }

    /// <summary>
    /// Fait avancer l'ennemi vers le joueur
    /// </summary>
    private void Avancer() 
    {
        float xJoueur = joueur.position.x;
        float zJoueur = joueur.position.z;

        float yEnnemi = transform.position.y;

        Vector3 force = new Vector3(xJoueur, 0, zJoueur);
        rb.AddForce(force * vitesse);
    }
}
