using UnityEngine;

public class NodoComida
{
    private int maxAmount { get; set; } //Tope de objetos que puede tener
    private int CurrentAmount { get; set; } //Almacenar la cantidad de dicho objeto

    public NodoComida(int amount) 
    {
        maxAmount = amount;
        CurrentAmount = 0;
    }

}
