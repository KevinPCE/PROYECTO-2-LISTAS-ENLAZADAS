using System;

namespace ListaSimplementeEnlazadaVideo
{
    // Lista doblemente enlazada CIRCULAR hecha a mano
    internal class ListaDoblementeEnlazadaCircularCanales
    {
        private NodoCanal Cabeza { get; set; }
        private NodoCanal actual;

        public ListaDoblementeEnlazadaCircularCanales()
        {
            Cabeza = null;
            actual = null;
        }

        // Método para agregar un nuevo canal al final
        public void AgregarCanal(string nombre, string url)
        {
            NodoCanal nuevoNodo = new NodoCanal(nombre, url);

            if (Cabeza == null)
            {
                // Lista vacía: el nodo se apunta a sí mismo
                nuevoNodo.Siguiente = nuevoNodo;
                nuevoNodo.Anterior = nuevoNodo;
                Cabeza = nuevoNodo;
                actual = Cabeza;
                return;
            }

            // Como es circular, el último es Cabeza.Anterior
            NodoCanal ultimo = Cabeza.Anterior;

            // Se enlaza el nuevo nodo entre el último y la cabeza
            ultimo.Siguiente = nuevoNodo;
            nuevoNodo.Anterior = ultimo;
            nuevoNodo.Siguiente = Cabeza;
            Cabeza.Anterior = nuevoNodo;
        }

        // Obtiene el nodo actual
        public NodoCanal ObtenerCanalActual()
        {
            return actual;
        }

        // Avanza al siguiente canal (después del último vuelve al primero)
        public NodoCanal ObtenerSiguienteCanal()
        {
            if (actual != null)
            {
                actual = actual.Siguiente;
            }
            return actual;
        }

        // Retrocede al canal anterior (desde el primero va al último)
        public NodoCanal ObtenerCanalAnterior()
        {
            if (actual != null)
            {
                actual = actual.Anterior;
            }
            return actual;
        }

        // Vuelve al primer canal de la lista
        public void Reiniciar()
        {
            actual = Cabeza;
        }

        // Cuenta los canales. Se usa do-while porque es circular
        public int ContarCanales()
        {
            if (Cabeza == null)
            {
                return 0;
            }

            int contador = 0;
            NodoCanal temp = Cabeza;

            do
            {
                contador++;
                temp = temp.Siguiente;
            }
            while (temp != Cabeza);

            return contador;
        }

        // Posición del canal actual (1, 2, 3...)
        public int ObtenerPosicion()
        {
            if (actual == null)
            {
                return 0;
            }

            int posicion = 1;
            NodoCanal temp = Cabeza;

            while (temp != actual)
            {
                posicion++;
                temp = temp.Siguiente;
            }

            return posicion;
        }
    }
}
