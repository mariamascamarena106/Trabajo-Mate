using UnityEngine;

public class InventarioComida
{
    private NodoComida comida;


    public InventarioComida() //Constructor
    {

    }

    public void Insercion() //Para agregar objetos a la lista
    {

    }

    public void Busqueda()//Buscar un elemento dividiendo la lista en dos partiendo desde la raiz. 
    {

    }

    public void Recorridos() //InOrden, PostOrden e PreOrden
    {
        Debug.Log("IN-ORDEN");
        InOrden(comida);

        Debug.Log(" PRE-ORDEN ");
        PreOrden(comida);

        Debug.Log("POST-ORDEN ");
        PostOrden(comida);
    }

    private void  InOrden(NodoComida actual) //Izq - raiz - derecha
    {
        if (actual == null) 
        {
            return;
  
        }
        InOrden(actual.izquierda);
        Debug.Log(actual.CurrentAmount); // Cambia 'CurrentAmount' por el dato que queráis mostrar chicas, 
        InOrden(actual.derecha);         // esta rojo porque en Nodo comida hay que hacer las variables 



    }

    private void PreOrden(NodoComida actual) //raiz - derecha - izq
    {
        if (actual == null)
        {
            return;

        }

        Debug.Log(actual.CurrentAmount);
        PreOrden(actual.izquierda);
        PreOrden(actual.derecha);
    }

    private void PostOrden(NodoComida actual) // izq - derecha - raiz
    {
        if (actual == null)
        {
            return;

        }

        PostOrden(actual.izquierda);
        PostOrden(actual.derecha);
        Debug.Log(actual.CurrentAmount);
    }

    public void Eliminacion() 
    {
        //3 casos distintos; hoja, 1 hijo, 2 hijos
    }

    public void Altura() //Cantidad de hojas
    {

    }

    public void Equilibrio() //Cantidad de ramas
    {

    }
}
