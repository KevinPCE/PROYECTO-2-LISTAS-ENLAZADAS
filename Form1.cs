using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ListaSimplementeEnlazadaVideo
{
    public partial class Form1 : Form
    {
        // Lista doblemente enlazada circular (hecha a mano)
        private ListaDoblementeEnlazadaCircularCanales galeriaCanales;

        public Form1()
        {
            InitializeComponent();
            InicializarCanales();
        }

        private void InicializarCanales()
        {
            galeriaCanales = new ListaDoblementeEnlazadaCircularCanales();

            // Estos son canales REALES que transmiten en vivo por internet.
            // Son links directos .m3u8 (HLS), que es lo que entiende el
            // reproductor de Windows Media Player.
            // Los links de YouTube o Twitch NO funcionan porque necesitan
            // un navegador.

            galeriaCanales.AgregarCanal("Canal 1 - DW Español",
                "https://dwamdstream103.akamaized.net/hls/live/2015526/dwstream103/index.m3u8");

            galeriaCanales.AgregarCanal("Canal 2 - DW English",
                "https://dwamdstream102.akamaized.net/hls/live/2015525/dwstream102/index.m3u8");

            galeriaCanales.AgregarCanal("Canal 3 - Red Bull TV",
                "https://rbmn-live.akamaized.net/hls/live/590964/BoRB-AT/master.m3u8");

            galeriaCanales.AgregarCanal("Canal 4 - TRT World",
                "https://tv-trtworld.medya.trt.com.tr/master.m3u8");

            galeriaCanales.AgregarCanal("Canal 5 - Arirang TV",
                "https://amdlive-ch01-ctnd-com.akamaized.net/arirang_1ch/smil:arirang_1ch.smil/playlist.m3u8");

            // Iniciar con el primer canal
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }

        private void ReproducirCanal(NodoCanal canal)
        {
            if (canal != null)
            {
                // Mostrar el nombre del canal y la posición
                lblNombreCanal.Text = "EN VIVO: " + canal.Nombre;
                lblContador.Text = "Canal " + galeriaCanales.ObtenerPosicion() +
                                   " de " + galeriaCanales.ContarCanales();

                // Cargar y reproducir el stream
                axWindowsMediaPlayer1.URL = canal.UrlStream;
            }
            else
            {
                lblNombreCanal.Text = "LISTA DE CANALES VACÍA";
                lblContador.Text = "-";
                axWindowsMediaPlayer1.URL = string.Empty;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // BOTON SIGUIENTE
        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            NodoCanal siguienteCanal = galeriaCanales.ObtenerSiguienteCanal();

            ReproducirCanal(siguienteCanal);
        }

        // BOTON ANTERIOR
        private void btnAnterior_Click(object sender, EventArgs e)
        {
            NodoCanal anteriorCanal = galeriaCanales.ObtenerCanalAnterior();

            ReproducirCanal(anteriorCanal);
        }

        // BOTON REINICIAR
        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            galeriaCanales.Reiniciar();
            ReproducirCanal(galeriaCanales.ObtenerCanalActual());
        }
    }
}
