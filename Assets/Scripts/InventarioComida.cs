using UnityEngine;

public class InventarioComida
{
    private NodoComida comida;
    private NodoComida comidaEncontrada;


    public InventarioComida() //Constructor
    {

    }

    public void Insercion() //Para agregar objetos a la lista
    {

    }

    public void Busqueda(NodoComida comida, int comidaBuscada) //Buscar un elemento dividiendo la lista en dos partiendo desde la raiz. 
    {

        //comida buscada se refiere a que busca el Valor de la comida q se pide.

        if(comida == null)
        {
            comidaEncontrada = null;
            return;
        }

        if(comidaBuscada == comida.valor)
        {
            comidaEncontrada = comida;
            return;
        }


        if(comidaBuscada > comida.valor)
        {
            Busqueda(comida.derecha, comidaBuscada);
        }


        if(comidaBuscada < comida.valor)
        {
            Busqueda(comida.izquierda, comidaBuscada);
        }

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
        Debug.Log(actual.CurrentAmount); // Cambia 'CurrentAmount' por el dato que quer�is mostrar chicas, 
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
