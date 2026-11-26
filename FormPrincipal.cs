
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp3;

namespace ListaEnlazadaImagenes

// Clase principal del formulario
{
    public partial class FormPrincipal : Form // Formulario principal de la aplicación
    {
        private ListaDoblementeEnlazada galeriaImagenes;   // Lista enlazada para almacenar las imágenes


        // Constructor del formulario   
        public FormPrincipal()
        {
            InitializeComponent();

            // Inicializar la lista enlazada y cargar imágenes
            InicializarGaleria();
        }

        // Método para inicializar la galería de imágenes
        private void InicializarGaleria()

        // Crear la lista enlazada y agregar imágenes
        {
            galeriaImagenes = new ListaDoblementeEnlazada(); 

            // La carpeta "Imagenes" se copia junto al .exe, así la ruta
            // funciona en cualquier máquina (antes estaba escrita a mano
            // con la ruta del disco de una persona y en las demás no cargaba).
            string carpeta = Application.StartupPath + @"\Imagenes\";

            galeriaImagenes.AgregarImagen(carpeta + "dragon ball.jpg");

            galeriaImagenes.AgregarImagen(carpeta + "1.jpg");

            galeriaImagenes.AgregarImagen(carpeta + "571106.jpg");

            galeriaImagenes.AgregarImagen(
                carpeta + "fondods-de-naruto-para-telefono-9u92fkijhfv1tx0t.jpg");

            // Mostrar la primera imagen
            ActualizarPictureBox(
                galeriaImagenes.ObtenerImagenActual());
        }

        // Actualizar PictureBox y liberar memoria anterior
        private void ActualizarPictureBox(Image img)

        // Actualizar la imagen mostrada en el PictureBox y liberar la memoria de la imagen anterior
        {
            Image nuevaImagen = null;

            if (img != null)
            {
                // Crear una copia independiente de la imagen
                nuevaImagen = (Image)img.Clone();
            }

            // Guardar la imagen anterior
            Image imagenAnterior = pictureBoxImagen.Image;

            // Mostrar la nueva imagen
            pictureBoxImagen.Image = nuevaImagen;

            // Liberar memoria de la imagen anterior
            if (imagenAnterior != null)
            {
                imagenAnterior.Dispose();
            }
        }


        // Liberar recursos al cerrar el formulario
        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }

        // BOTON SIGUIENTE
        private void btnSiguiente_Click(object sender, EventArgs e)


        // Obtener la siguiente imagen de la lista y actualizar el PictureBox
        {
            Image siguienteImg =
                galeriaImagenes.ObtenerSiguienteImagen();

            ActualizarPictureBox(siguienteImg);
        }

        // BOTON REINICIAR
        private void btnReiniciar_Click(object sender, EventArgs e)

        // Reiniciar la navegación al primer nodo y actualizar el PictureBox con la imagen actual
        {
            galeriaImagenes.Reiniciar();

            ActualizarPictureBox(
                galeriaImagenes.ObtenerImagenActual());
        }

        // BOTON ANTERIOR
        private void btnAnterior_Click(object sender, EventArgs e)

        // Obtener la imagen anterior de la lista y actualizar el PictureBox
        {
            Image anteriorImg =
                galeriaImagenes.ObtenerImagenAnterior();

            ActualizarPictureBox(anteriorImg);
        }

        // Liberar recursos al cerrar el formulario
        protected override void OnFormClosed(FormClosedEventArgs e)

        // Liberar recursos al cerrar el formulario
        {
            if (pictureBoxImagen.Image != null)
            {
                pictureBoxImagen.Image.Dispose();
                pictureBoxImagen.Image = null;
            }

            base.OnFormClosed(e);
        }
    }
}

