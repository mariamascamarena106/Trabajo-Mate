using UnityEngine;

public class NodoComida
{
    private int maxAmount { get; set; } //Tope de objetos que puede tener
    public int CurrentAmount { get; set; } //Almacenar la cantidad de dicho objeto    // lo cambie para que que se pueda etrelazar mi codigo con este y poner asi las variables que queremos para el futuro
    public int valor { get; set; } //Esto es el valor de cada alimento en el árbol

    // Faltan estas dos l�neas para conectar los hijos del �rbol a�adi esto para que se pueda hacer los recorridos 
    public NodoComida izquierda;
    public NodoComida derecha;


    public NodoComida(int amount) 
    {
        maxAmount = amount;
        CurrentAmount = 0;
    }

}
