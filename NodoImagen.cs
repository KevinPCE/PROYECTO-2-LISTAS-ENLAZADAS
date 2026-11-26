


using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace WindowsFormsApp3
{
    internal class NodoImagen
    {
        // Imagen almacenada en el nodo
        public Image Imagen { get; set; }

        // Referencia al siguiente nodo
        public NodoImagen Siguiente { get; set; }

        // Referencia al nodo anterior
        public NodoImagen Anterior { get; set; }

        // Constructor del nodo
        public NodoImagen(string ruta)

        // Constructor del nodo que carga la imagen desde la ruta especificada
        {
            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException(
                    "No se encontró la imagen: " + ruta);// Lanzar excepción si la imagen no se encuentra
            }

            // Cargar la imagen original
            using (Image original = Image.FromFile(ruta))
            {
                // Calcular escala para crear una miniatura
                double escala = Math.Min(
                    1.0,
                    Math.Min(
                        300.0 / original.Width,
                        200.0 / original.Height
                    )
                );

                int ancho = Math.Max(
                    1, (int)(original.Width * escala));

                int alto = Math.Max(
                    1, (int)(original.Height * escala));

                // Crear miniatura
                Bitmap miniatura = new Bitmap(ancho, alto);

                // Dibujar la imagen original escalada en la miniatura
                using (Graphics g = Graphics.FromImage(miniatura))
                {
                    g.InterpolationMode =
                        InterpolationMode.HighQualityBicubic;// Establecer modo de interpolación para alta calidad

                    g.DrawImage(
                        original,
                        0,
                        0,
                        ancho,
                        alto
                    );
                }

                Imagen = miniatura;
            }

            // Inicializar referencias
            Siguiente = null;
            Anterior = null;
        }
    }
}
