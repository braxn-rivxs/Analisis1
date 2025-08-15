using System.Collections.ObjectModel;

namespace Analisis1
{
    public partial class MainPage : ContentPage
    {
        private Random random = new Random();
        private List<Frame> numerosFrames = new List<Frame>();

        // Paleta de colores vibrantes
        private Color[] coloresVibrantes = {
        Color.FromRgb(255, 107, 107),  // Rojo coral
        Color.FromRgb(78, 205, 196),   // Turquesa
        Color.FromRgb(255, 217, 61),   // Amarillo dorado
        Color.FromRgb(130, 88, 159),   // Púrpura
        Color.FromRgb(52, 152, 219),   // Azul cielo
        Color.FromRgb(46, 204, 113),   // Verde esmeralda
        Color.FromRgb(241, 196, 15),   // Amarillo brillante
        Color.FromRgb(230, 126, 34),   // Naranja
        Color.FromRgb(231, 76, 60),    // Rojo brillante
        Color.FromRgb(155, 89, 182),   // Violeta
        Color.FromRgb(22, 160, 133),   // Verde azulado
        Color.FromRgb(243, 156, 18),   // Naranja dorado
        Color.FromRgb(192, 57, 43),    // Rojo oscuro
        Color.FromRgb(142, 68, 173),   // Púrpura oscuro
        Color.FromRgb(41, 128, 185),   // Azul océano
        Color.FromRgb(39, 174, 96),    // Verde bosque
        Color.FromRgb(211, 84, 0),     // Naranja quemado
        Color.FromRgb(161, 196, 253),  // Azul pastel
        Color.FromRgb(255, 154, 162),  // Rosa coral
        Color.FromRgb(123, 237, 159)   // Verde menta
    };



        public MainPage()
        {
            InitializeComponent();
            GenerarNumerosPares();
        }

        private void GenerarNumerosPares()
        {
            // Limpiar contenedor
            NumerosContainer.Children.Clear();
            numerosFrames.Clear();

            // Crear grid manual con filas
            for (int fila = 0; fila < 10; fila++) // 10 filas de 5 números cada una
            {
                var filaLayout = new StackLayout
                {
                    Orientation = StackOrientation.Horizontal,
                    HorizontalOptions = LayoutOptions.Center,
                    Spacing = 8
                };

                for (int col = 0; col < 5; col++)
                {
                    int numeroIndex = fila * 5 + col;
                    if (numeroIndex < 50) // Solo 50 números pares
                    {
                        int numeroPar = (numeroIndex + 1) * 2; // Genera 2, 4, 6, 8... hasta 100
                        var numeroFrame = CrearNumeroFrame(numeroPar);
                        numerosFrames.Add(numeroFrame);
                        filaLayout.Children.Add(numeroFrame);
                    }
                }

                NumerosContainer.Children.Add(filaLayout);
            }
        }

        private Frame CrearNumeroFrame(int numero)
        {
            // Seleccionar color y emoji aleatorio
            var colorAleatorio = coloresVibrantes[random.Next(coloresVibrantes.Length)];
            
            // Crear el frame principal
            var frame = new Frame
            {
                BackgroundColor = colorAleatorio,
                CornerRadius = 20,
                HasShadow = true,
                Padding = 0,
                HeightRequest = 60,
                WidthRequest = 60,
                Margin = 2
            };

            // Crear grid interno para organizar elementos
            var grid = new Grid
            {
                RowDefinitions = new RowDefinitionCollection
            {
                new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }
            }
            };

            // Label para el número
            var labelNumero = new Label
            {
                Text = numero.ToString(),
                FontSize = 18,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.White,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            

            // Agregar elementos al grid
            grid.Children.Add(labelNumero);
           

            // Agregar grid al frame
            frame.Content = grid;

            return frame;
        }

    }
}