using System;

namespace ListaSimplementeEnlazadaVideo
{
    internal class NodoCanal
    {
        public string Nombre { get; set; }
        public string UrlStream { get; set; }

        // En la lista doblemente enlazada hay 2 punteros
        public NodoCanal Siguiente { get; set; }
        public NodoCanal Anterior { get; set; }

        public NodoCanal(string nombre, string url)
        {
            Nombre = nombre;
            UrlStream = url;
            Siguiente = null;
            Anterior = null;
        }
    }
}
