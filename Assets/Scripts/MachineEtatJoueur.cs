using System;
using UnityEngine;

/// <summary>
/// Les 3 états possibles du joueur
/// </summary>
public enum EtatJoueur
{
    Vivant,
    MidLife,
    Mort
}

/// <summary>
/// Calcule l'état du joueur
/// </summary>
public class MachineEtatsJoueur : MonoBehaviour
{
    [Tooltip("En dessous de ce ratio de vie (0 à 1), le joueur passe en MidLife")]
    [SerializeField, Range(0f, 1f)] private float seuilMidLife = 0.5f;

    /// <summary>
    /// État actuel de joueur
    /// </summary>
    public EtatJoueur EtatActuel { get; private set; } = EtatJoueur.Vivant;

    /// <summary>
    /// Événement déclenché quand l'état change
    /// </summary>
    public event Action<EtatJoueur> EtatChange;

    /// <summary>
    /// Recalcule et Met à jour l'état du joueur
    /// </summary>
    /// <param name="pv">Les pv du joueur</param>
    /// <param name="pvMax">Les pv max du joueur</param>
    public void MettreAJour(int pv, int pvMax)
    {
        EtatJoueur nouvelEtat = CalculerEtat(pv, pvMax);

        if (nouvelEtat != EtatActuel)
        {
            ChangerEtat(nouvelEtat);
        }
    }

    /// <summary>
    /// Recalcule l'état du joueur
    /// </summary>
    /// <param name="pv">les pv du joueur</param>
    /// <param name="pvMax">les pv max du joueur</param>
    /// <returns>L'état du joueur</returns>
    private EtatJoueur CalculerEtat(int pv, int pvMax)
    {
        if (pv <= 0)
        {
            return EtatJoueur.Mort;
        }

        if ((float)pv / pvMax <= seuilMidLife)
        {
            return EtatJoueur.MidLife;
        }

        return EtatJoueur.Vivant;
    }

    /// <summary>
    /// Change l'état du joueur
    /// </summary>
    /// <param name="nouvelEtat">le nouvel état du joueur</param>
    private void ChangerEtat(EtatJoueur nouvelEtat)
    {
        Debug.Log("État du joueur : " + EtatActuel + " -> " + nouvelEtat);

        EtatActuel = nouvelEtat;
        EtatChange?.Invoke(nouvelEtat);
    }
}