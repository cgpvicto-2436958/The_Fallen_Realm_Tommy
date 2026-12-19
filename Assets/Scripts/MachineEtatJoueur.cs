using System;
using UnityEngine;

public enum EtatJoueur
{
    Vivant,
    MidLife,
    Mort
}

public class MachineEtatsJoueur : MonoBehaviour
{
    [Tooltip("En dessous de ce ratio de vie (0 à 1), le joueur passe en MidLife")]
    [SerializeField, Range(0f, 1f)] private float seuilMidLife = 0.5f;

    public EtatJoueur EtatActuel { get; private set; } = EtatJoueur.Vivant;

    public event Action<EtatJoueur> EtatChange;

    public void MettreAJour(int pv, int pvMax)
    {
        EtatJoueur nouvelEtat = CalculerEtat(pv, pvMax);

        if (nouvelEtat != EtatActuel)
        {
            ChangerEtat(nouvelEtat);
        }
    }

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

    private void ChangerEtat(EtatJoueur nouvelEtat)
    {
        Debug.Log("État du joueur : " + EtatActuel + " -> " + nouvelEtat);

        EtatActuel = nouvelEtat;
        EtatChange?.Invoke(nouvelEtat);
    }
}