using UnityEngine;

[CreateAssetMenu(fileName = "NouveauPersonnage", menuName = "Jeu/Personnage")]

//Classe pour les sriptableObjects du joueur
public class PersonnageData : ScriptableObject
{
    public int pointsDeVie;
    public GameObject modele;
}
