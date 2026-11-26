

using System;
using System.Drawing;

namespace WindowsFormsApp3
{
    internal class ListaDoblementeEnlazada
    {
        // Primer nodo de la lista
        private NodoImagen Cabeza { get; set; }

        // Ultimo nodo de la lista
        private NodoImagen Cola { get; set; }

        // Puntero para navegar entre imágenes
        private NodoImagen actual;

        // Constructor 
        public ListaDoblementeEnlazada()
        {
            Cabeza = null;
            Cola = null;
            actual = null;
        }

        // Agregar una imagen al final de la lista
        public void AgregarImagen(string ruta)
        {
            NodoImagen nuevoNodo = new NodoImagen(ruta); // Crear un nuevo nodo con la imagen

            // Comprobar si la lista está vacía
            if (Cabeza == null)
            {
                Cabeza = nuevoNodo;
                Cola = nuevoNodo;
                actual = nuevoNodo;
                return;
            }

            // Conectar el nuevo nodo con el último
            nuevoNodo.Anterior = Cola;
            Cola.Siguiente = nuevoNodo;

            // Actualizar la cola
            Cola = nuevoNodo;
        }

        // Obtener la siguiente imagen
        public Image ObtenerSiguienteImagen()
        {
            if (actual == null)// Si la lista está vacía, no hay imagen siguiente
            {
                return null;
            }

            if (actual.Siguiente != null)// Si hay un nodo siguiente, avanzar al siguiente nodo
            {
                actual = actual.Siguiente;
            }

            return actual.Imagen;// Devolver la imagen del nodo actual
        }

        // Obtener la imagen actual
        public Image ObtenerImagenActual()
        {
            return actual?.Imagen; // Devolver la imagen del nodo actual, o null si no hay nodo actual
        }

        // Obtener la imagen anterior
        public Image ObtenerImagenAnterior()
        {
            if (actual == null)
            {
                return null;
            }

            // Retroceder utilizando la referencia Anterior
            if (actual.Anterior != null)
            {
                actual = actual.Anterior;// Avanzar al nodo anterior
            }

            return actual.Imagen;// Devolver la imagen del nodo actual
        }

        // Reiniciar la navegación al primer nodo
        public void Reiniciar() // Reiniciar la navegación al primer nodo
        {
            actual = Cabeza;
        }
    }
}

