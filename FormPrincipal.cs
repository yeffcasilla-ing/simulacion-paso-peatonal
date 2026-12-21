using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace PASO_PEATONAL
{
    public partial class FormPrincipal : Form
    {
        #region Variables Privadas

        // Posiciones y velocidades de la simulación
        private int X;
        private int Y;
        private int Subir = 2;       // Velocidad del carro (píxeles por tick hacia arriba)
        private int Derecha = 3;     // Velocidad del autobús (píxeles por tick hacia la derecha)
        private int Bajar = 2;       // Velocidad de la persona (píxeles por tick hacia abajo)

        // Contadores de recorrido
        private int contadorCarro = 0;
        private int contadorBus = 0;

        #endregion

        #region Constructor

        public FormPrincipal()
        {
            InitializeComponent();
            
            // Activar doble buffer para evitar el parpadeo en las animaciones
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | 
                          ControlStyles.UserPaint | 
                          ControlStyles.AllPaintingInWmPaint, true);
            this.UpdateStyles();
            this.FormClosing += FormPrincipal_FormClosing;
        }

        private void FormPrincipal_FormClosing(object? sender, FormClosingEventArgs e)
        {
            timer_carro.Stop();
            timer_bus.Stop();
            timer_persona.Stop();
            LiberarImagen(pic_carro);
            LiberarImagen(pic_bus);
            LiberarImagen(pic_persona);
            LiberarImagen(pic_accidente);
        }

        private static void LiberarImagen(PictureBox pb)
        {
            if (pb.Image != null)
            {
                var img = pb.Image;
                pb.Image = null;
                img.Dispose();
            }
        }

        private static Image CargarImagenSinBloqueo(string path)
        {
            byte[] bytes = File.ReadAllBytes(path);
            using var ms = new MemoryStream(bytes);
            using var temp = Image.FromStream(ms);
            return new Bitmap(temp);
        }

        #endregion

        #region Eventos del Formulario

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            InicializarEscenario();
            InicializarControles();
            CargarRecursos();
            ResetearSimulacion();
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            ResetearSimulacion();

            // Iniciar los tres timers de movimiento
            timer_carro.Start();
            timer_bus.Start();
            timer_persona.Start();
        }

        private void timer_carro_Tick(object sender, EventArgs e)
        {
            MoverCarro();
            ActualizarContadores();
            DetectarColision();
        }

        private void timer_bus_Tick(object sender, EventArgs e)
        {
            MoverBus();
            ActualizarContadores();
            DetectarColision();
        }

        private void timer_persona_Tick(object sender, EventArgs e)
        {
            MoverPersona();
        }

        #endregion

        #region Métodos de Inicialización y Recursos

        /// <summary>
        /// Inicializa y diseña estéticamente el escenario de simulación.
        /// </summary>
        private void InicializarEscenario()
        {
            // El fondo ya está configurado como gris oscuro en el designer.
            // Aquí podemos ajustar bordes o estilos adicionales de los paneles si fuera necesario.
            pan_verde_sup_izq.BorderStyle = BorderStyle.None;
            pan_verde_sup_der.BorderStyle = BorderStyle.None;
            pan_verde_inf_izq.BorderStyle = BorderStyle.None;
            pan_verde_inf_der.BorderStyle = BorderStyle.None;
        }

        /// <summary>
        /// Configura los parámetros iniciales de los controles de la interfaz.
        /// </summary>
        private void InicializarControles()
        {
            // Configurar los contadores en la interfaz a cero
            lb_carro.Text = "0";
            lb_bus.Text = "0";
            
            // Asegurar que el botón tenga un diseño plano y moderno
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 144, 255);
        }

        /// <summary>
        /// Carga o genera las imágenes PNG de la simulación.
        /// </summary>
        private void CargarRecursos()
        {
            // Determinar la ruta local de recursos
            string resourcesDir = Path.Combine(Application.StartupPath, "Resources");
            if (!Directory.Exists(resourcesDir))
            {
                Directory.CreateDirectory(resourcesDir);
            }

            string pathCarro = Path.Combine(resourcesDir, "carro.png");
            string pathBus = Path.Combine(resourcesDir, "bus.png");
            string pathPersona = Path.Combine(resourcesDir, "persona.png");
            string pathAccidente = Path.Combine(resourcesDir, "accidente.png");

            // Generar las imágenes por código si no existen físicamente en disco.
            // Esto garantiza que el proyecto sea 100% autoejecutable.
            if (!File.Exists(pathCarro)) { CrearImagenCarro(pathCarro); }
            if (!File.Exists(pathBus)) { CrearImagenBus(pathBus); }
            if (!File.Exists(pathPersona)) { CrearImagenPersona(pathPersona); }
            if (!File.Exists(pathAccidente)) { CrearImagenAccidente(pathAccidente); }

            // Cargar las imágenes en los PictureBox sin bloquear los archivos PNG en disco
            try
            {
                LiberarImagen(pic_carro);
                LiberarImagen(pic_bus);
                LiberarImagen(pic_persona);
                LiberarImagen(pic_accidente);

                pic_carro.Image = CargarImagenSinBloqueo(pathCarro);
                pic_bus.Image = CargarImagenSinBloqueo(pathBus);
                pic_persona.Image = CargarImagenSinBloqueo(pathPersona);
                pic_accidente.Image = CargarImagenSinBloqueo(pathAccidente);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los recursos de simulación: " + ex.Message, 
                                "Error de Recursos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region Métodos de Movimiento de Actores

        /// <summary>
        /// Controla el movimiento vertical ascendente del carro en su carril.
        /// </summary>
        private void MoverCarro()
        {
            // El carro se desplaza hacia arriba disminuyendo su coordenada Top
            pic_carro.Top -= Subir;
            
            // Guardar posición en la variable Y especificada
            Y = pic_carro.Top;

            // Incrementar contador de ticks recorridos
            contadorCarro++;

            // Detener el timer del carro cuando llegue al recorrido exacto de 198 ticks
            if (contadorCarro >= 198)
            {
                timer_carro.Stop();
            }
        }

        /// <summary>
        /// Controla el movimiento horizontal derecho del autobús en su carril.
        /// </summary>
        private void MoverBus()
        {
            // El autobús se desplaza hacia la derecha aumentando su coordenada Left
            pic_bus.Left += Derecha;

            // Guardar posición en la variable X especificada
            X = pic_bus.Left;

            // Incrementar contador de ticks recorridos
            contadorBus++;

            // Detener el timer del autobús cuando llegue al recorrido exacto de 500 ticks
            if (contadorBus >= 500)
            {
                timer_bus.Stop();
            }
        }

        /// <summary>
        /// Controla el movimiento vertical descendente del peatón cruzando la calle.
        /// </summary>
        private void MoverPersona()
        {
            // El peatón camina hacia abajo aumentando su coordenada Top
            pic_persona.Top += Bajar;

            // Si cruza completamente la pantalla, se detiene
            if (pic_persona.Top > this.ClientSize.Height)
            {
                timer_persona.Stop();
            }
        }

        #endregion

        #region Métodos de Simulación

        /// <summary>
        /// Actualiza la visualización de los contadores de recorrido en las etiquetas de interfaz.
        /// </summary>
        private void ActualizarContadores()
        {
            lb_carro.Text = contadorCarro.ToString();
            lb_bus.Text = contadorBus.ToString();
        }

        /// <summary>
        /// Evalúa la intersección física (colisión) entre el autobús y el carro.
        /// </summary>
        private void DetectarColision()
        {
            // Comprobación geométrica de colisión
            if (pic_bus.Bounds.IntersectsWith(pic_carro.Bounds))
            {
                // 1. Detener inmediatamente toda la simulación
                timer_carro.Stop();
                timer_bus.Stop();
                timer_persona.Stop();

                // 2. Ocultar los vehículos colisionados
                pic_carro.Visible = false;
                pic_bus.Visible = false;

                // 3. Posicionar el panel de accidente (explosión) justo en el centro del choque
                int centroX = (pic_bus.Left + pic_bus.Right) / 2;
                int centroY = (pic_carro.Top + pic_carro.Bottom) / 2;
                
                pic_accidente.Location = new Point(centroX - (pic_accidente.Width / 2), 
                                                   centroY - (pic_accidente.Height / 2));
                pic_accidente.Visible = true;
                pic_accidente.BringToFront();

                // 4. Reproducir el efecto de sonido nativo del choque
                SystemSounds.Hand.Play();
            }
        }

        /// <summary>
        /// Detiene la simulación y restablece todas las variables y posiciones por defecto.
        /// </summary>
        private void ResetearSimulacion()
        {
            // Detener timers
            timer_carro.Stop();
            timer_bus.Stop();
            timer_persona.Stop();

            // Restablecer contadores
            contadorCarro = 0;
            contadorBus = 0;
            ActualizarContadores();

            // Restablecer posiciones de inicio de los actores
            pic_carro.Location = new Point(440, 520);
            pic_bus.Location = new Point(10, 305);
            pic_persona.Location = new Point(372, 150);

            // Restablecer visibilidad
            pic_carro.Visible = true;
            pic_bus.Visible = true;
            pic_persona.Visible = true;
            pic_accidente.Visible = false;
        }

        /// <summary>
        /// Método alias para Reiniciar solicitado en el pliego de requerimientos.
        /// </summary>
        private void Reiniciar()
        {
            ResetearSimulacion();
        }

        #endregion

        #region Generación Programática de Imágenes de Pixel-Art

        /// <summary>
        /// Dibuja programáticamente un hermoso carro rojo en vista superior y lo guarda en PNG.
        /// </summary>
        private void CrearImagenCarro(string path)
        {
            using (Bitmap bmp = new Bitmap(50, 90))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    // Chasis/Cuerpo Principal (Rojo Deportivo)
                    using (SolidBrush carBrush = new SolidBrush(Color.FromArgb(220, 20, 60)))
                    {
                        g.FillRoundedRectangle(carBrush, 5, 10, 40, 70, 8);
                    }

                    // Techo del carro (Rojo Oscuro)
                    using (SolidBrush roofBrush = new SolidBrush(Color.FromArgb(150, 0, 20)))
                    {
                        g.FillRoundedRectangle(roofBrush, 10, 25, 30, 35, 5);
                    }

                    // Parabrisas Frontal (Celeste Glaseado)
                    using (SolidBrush windowBrush = new SolidBrush(Color.FromArgb(135, 206, 250)))
                    {
                        g.FillRoundedRectangle(windowBrush, 12, 22, 26, 8, 2);
                    }

                    // Ventana Trasera (Celeste Glaseado)
                    using (SolidBrush windowBrush = new SolidBrush(Color.FromArgb(135, 206, 250)))
                    {
                        g.FillRoundedRectangle(windowBrush, 12, 57, 26, 6, 2);
                    }

                    // Neumáticos Laterales (Gris Oscuro / Negro)
                    using (SolidBrush tireBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
                    {
                        g.FillRoundedRectangle(tireBrush, 1, 15, 5, 14, 3);   // Frontal Izq
                        g.FillRoundedRectangle(tireBrush, 44, 15, 5, 14, 3);  // Frontal Der
                        g.FillRoundedRectangle(tireBrush, 1, 60, 5, 14, 3);   // Trasero Izq
                        g.FillRoundedRectangle(tireBrush, 44, 60, 5, 14, 3);  // Trasero Der
                    }

                    // Luces Frontales / Faros (Amarillos)
                    using (SolidBrush lightBrush = new SolidBrush(Color.Yellow))
                    {
                        g.FillEllipse(lightBrush, 8, 8, 8, 5);
                        g.FillEllipse(lightBrush, 34, 8, 8, 5);
                    }

                    // Luces Traseras / Frenos (Rojo Neón)
                    using (SolidBrush brakeBrush = new SolidBrush(Color.FromArgb(255, 69, 0)))
                    {
                        g.FillRectangle(brakeBrush, 8, 79, 6, 3);
                        g.FillRectangle(brakeBrush, 36, 79, 6, 3);
                    }
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        /// <summary>
        /// Dibuja programáticamente un autobús de pasajeros en vista superior y lo guarda en PNG.
        /// </summary>
        private void CrearImagenBus(string path)
        {
            using (Bitmap bmp = new Bitmap(120, 55))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    // Cuerpo Principal (Amarillo Escolar Clásico)
                    using (SolidBrush busBrush = new SolidBrush(Color.FromArgb(255, 190, 0)))
                    {
                        g.FillRoundedRectangle(busBrush, 5, 5, 110, 45, 6);
                    }

                    // Techo del Autobús (Amarillo ligeramente más claro)
                    using (SolidBrush roofBrush = new SolidBrush(Color.FromArgb(255, 215, 0)))
                    {
                        g.FillRoundedRectangle(roofBrush, 12, 10, 96, 35, 4);
                    }

                    // Parabrisas Frontal (Celeste Cristalino, a la derecha porque se mueve hacia allá)
                    using (SolidBrush glassBrush = new SolidBrush(Color.FromArgb(173, 216, 230)))
                    {
                        g.FillRoundedRectangle(glassBrush, 105, 10, 6, 35, 2);
                    }

                    // Luneta Trasera (A la izquierda)
                    using (SolidBrush glassBrush = new SolidBrush(Color.FromArgb(173, 216, 230)))
                    {
                        g.FillRoundedRectangle(glassBrush, 9, 10, 4, 35, 2);
                    }

                    // Ventanillas Laterales de Pasajeros
                    using (SolidBrush winBrush = new SolidBrush(Color.FromArgb(100, 149, 237)))
                    {
                        int startX = 20;
                        for (int i = 0; i < 5; i++)
                        {
                            g.FillRoundedRectangle(winBrush, startX, 8, 12, 4, 1);  // Fila Superior
                            g.FillRoundedRectangle(winBrush, startX, 43, 12, 4, 1); // Fila Inferior
                            startX += 16;
                        }
                    }

                    // Neumáticos del autobús (Negro)
                    using (SolidBrush tireBrush = new SolidBrush(Color.FromArgb(20, 20, 20)))
                    {
                        g.FillRoundedRectangle(tireBrush, 20, 1, 16, 5, 2);   // Delantero Sup
                        g.FillRoundedRectangle(tireBrush, 20, 49, 16, 5, 2);  // Delantero Inf
                        g.FillRoundedRectangle(tireBrush, 85, 1, 16, 5, 2);   // Trasero Sup
                        g.FillRoundedRectangle(tireBrush, 85, 49, 16, 5, 2);  // Trasero Inf
                    }

                    // Espejos Retrovisores (Negro)
                    using (SolidBrush mirrorBrush = new SolidBrush(Color.FromArgb(40, 40, 40)))
                    {
                        g.FillRectangle(mirrorBrush, 108, 1, 4, 5);
                        g.FillRectangle(mirrorBrush, 108, 49, 4, 5);
                    }

                    // Luces Frontales (Amarillo Brillante a la derecha)
                    using (SolidBrush lightBrush = new SolidBrush(Color.Yellow))
                    {
                        g.FillEllipse(lightBrush, 114, 10, 3, 6);
                        g.FillEllipse(lightBrush, 114, 39, 3, 6);
                    }
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        /// <summary>
        /// Dibuja programáticamente un peatón en vista superior y lo guarda en PNG.
        /// </summary>
        private void CrearImagenPersona(string path)
        {
            using (Bitmap bmp = new Bitmap(30, 50))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    // Brazos (Color piel)
                    using (SolidBrush skinBrush = new SolidBrush(Color.FromArgb(255, 218, 185)))
                    {
                        g.FillEllipse(skinBrush, 2, 12, 6, 12);  // Brazo Izquierdo
                        g.FillEllipse(skinBrush, 22, 12, 6, 12); // Brazo Derecho
                    }

                    // Hombros/Torso (Camisa Azul)
                    using (SolidBrush shirtBrush = new SolidBrush(Color.FromArgb(30, 144, 255)))
                    {
                        g.FillRoundedRectangle(shirtBrush, 5, 10, 20, 25, 4);
                    }

                    // Pantalones (Marrón, visibles abajo)
                    using (SolidBrush pantsBrush = new SolidBrush(Color.FromArgb(139, 69, 19)))
                    {
                        g.FillRoundedRectangle(pantsBrush, 7, 32, 16, 10, 2);
                    }

                    // Zapatos (Negros)
                    using (SolidBrush shoeBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
                    {
                        g.FillEllipse(shoeBrush, 6, 40, 8, 8);  // Zapato Izquierdo
                        g.FillEllipse(shoeBrush, 16, 40, 8, 8); // Zapato Derecho
                    }

                    // Cabeza (Vista superior, Cabello Castaño)
                    using (SolidBrush hairBrush = new SolidBrush(Color.FromArgb(100, 50, 10)))
                    {
                        g.FillEllipse(hairBrush, 9, 6, 12, 12);
                    }

                    // Rostro / Cuello (Piel visible al frente)
                    using (SolidBrush skinBrush = new SolidBrush(Color.FromArgb(255, 218, 185)))
                    {
                        g.FillEllipse(skinBrush, 11, 14, 8, 5);
                    }
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        /// <summary>
        /// Dibuja programáticamente un espectacular efecto de explosión 2D para la colisión.
        /// </summary>
        private void CrearImagenAccidente(string path)
        {
            using (Bitmap bmp = new Bitmap(100, 100))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.Transparent);

                    // Dibujar ráfagas de humo gris oscuro de fondo
                    using (SolidBrush smokeBrush = new SolidBrush(Color.FromArgb(180, 50, 50, 50)))
                    {
                        g.FillEllipse(smokeBrush, 25, 10, 50, 50);
                        g.FillEllipse(smokeBrush, 10, 25, 50, 50);
                        g.FillEllipse(smokeBrush, 40, 30, 50, 50);
                        g.FillEllipse(smokeBrush, 25, 40, 50, 50);
                    }

                    // Capa Exterior del Fuego (Rojo de gran tamaño)
                    PointF[] pointsRed = ObtenerEstrella(50, 50, 48, 18, 16);
                    using (SolidBrush fireRed = new SolidBrush(Color.FromArgb(255, 69, 0)))
                    {
                        g.FillPolygon(fireRed, pointsRed);
                    }

                    // Capa Intermedia del Fuego (Naranja)
                    PointF[] pointsOrange = ObtenerEstrella(50, 50, 35, 12, 16);
                    using (SolidBrush fireOrange = new SolidBrush(Color.FromArgb(255, 140, 0)))
                    {
                        g.FillPolygon(fireOrange, pointsOrange);
                    }

                    // Capa Interna y Núcleo de la Explosión (Amarillo brillante)
                    PointF[] pointsYellow = ObtenerEstrella(50, 50, 22, 8, 16);
                    using (SolidBrush fireYellow = new SolidBrush(Color.Yellow))
                    {
                        g.FillPolygon(fireYellow, pointsYellow);
                    }

                    // Detalle del destello central (Blanco)
                    using (SolidBrush flashBrush = new SolidBrush(Color.White))
                    {
                        g.FillEllipse(flashBrush, 42, 42, 16, 16);
                    }
                }
                bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        /// <summary>
        /// Helper trigonométrico para trazar formas de estrellas (explosiones multipuntas).
        /// </summary>
        private PointF[] ObtenerEstrella(float cx, float cy, float rExterior, float rInterior, int puntas)
        {
            int totalPuntos = puntas * 2;
            PointF[] points = new PointF[totalPuntos];
            double angleStep = Math.PI / puntas;

            for (int i = 0; i < totalPuntos; i++)
            {
                double angle = i * angleStep;
                float r = (i % 2 == 0) ? rExterior : rInterior;
                points[i] = new PointF(
                    cx + (float)(Math.Cos(angle) * r),
                    cy + (float)(Math.Sin(angle) * r)
                );
            }

            return points;
        }

        #endregion
    }

    #region Clases de Extensión Estética para GDI+

    public static class GraphicsExtensions
    {
        /// <summary>
        /// Dibuja un rectángulo con esquinas redondeadas en GDI+.
        /// </summary>
        public static void FillRoundedRectangle(this Graphics graphics, Brush brush, float x, float y, float width, float height, float radius)
        {
            if (graphics == null) throw new ArgumentNullException(nameof(graphics));
            if (brush == null) throw new ArgumentNullException(nameof(brush));

            using (GraphicsPath path = new GraphicsPath())
            {
                float diameter = radius * 2;
                RectangleF rect = new RectangleF(x, y, width, height);

                if (radius <= 0.0F)
                {
                    path.AddRectangle(rect);
                }
                else
                {
                    path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
                    path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
                    path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
                    path.CloseFigure();
                }

                graphics.FillPath(brush, path);
            }
        }
    }

    #endregion
}
