// Assessment Task Two - Astronomical Processing Project
// Student Name: Kate Odabas
// Student ID: P28800
// Date: 20/04/2026
//
using AstroProto;
using ClientApp.Resources;
using Grpc.Net.Client;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using Application = System.Windows.Application;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Color = System.Windows.Media.Color;
using FontFamily = System.Windows.Media.FontFamily;
using Forms = System.Windows.Forms;
using MessageBox = System.Windows.MessageBox;

namespace ClientApp
{
    // Main window for client application.
    // Handles user input, validation, gRPC calls, and UI updates.
    public partial class MainWindow : Window
    {
        // Server address for gRPC connection.
        // HTTPS is used so gRPC can run with HTTP/2.
        private const string GrpcServerAddress = "https://localhost:7001";

        // gRPC objects used for server communication.
        private readonly GrpcChannel _channel;
        private readonly AstroService.AstroServiceClient _client;

        // Starts the client application.
        // Creates the gRPC connection.
        // Loads UI text and default theme.
        public MainWindow()
        {
            // Create connection to server using HTTPS.
            // HTTPS allows HTTP/2 which is required for gRPC.
            _channel = GrpcChannel.ForAddress(GrpcServerAddress);

            // Create client object to call server methods.
            _client = new AstroService.AstroServiceClient(_channel);

            // Build all controls from XAML.
            InitializeComponent();

            // Load labels, menus, and buttons from resource files.
            ApplyResources();

            // Apply default UI appearance.
            ApplyDefaultTheme();
        }

        // Calls server method safely.
        // Prevents application crash if server is offline.
        // Shows error message instead of stopping the program.
        private async Task<T?> SafeCall<T>(Func<Task<T>> action) where T : class
        {
            try
            {
                // Try to call server method.
                return await action();
            }
            catch
            {
                // Show error if server is not available.
                MessageBox.Show(
                    Strings.MsgServerUnavailable,
                    Strings.MsgInputError,
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                return null;
            }
        }

        // Converts text input to a number.
        // Removes spaces and checks if the value is valid.
        private bool TryGetDouble(string text, out double value) =>
            double.TryParse(text.Trim(), out value);

        // Updates the status bar text.
        // Gives user feedback during processing.
        private void SetStatus(string text) => txtStatusBar.Text = text;

        // Loads all visible text from resource files.
        // Resource files support English, French, and German.
        private void ApplyResources()
        {
            // Main title
            Title = txtMainTitle.Text = Strings.AppTitle;

            // Menu text
            menuLanguage.Header = Strings.MenuLanguage;
            menuEnglish.Header = Strings.MenuEnglish;
            menuFrench.Header = Strings.MenuFrench;
            menuGerman.Header = Strings.MenuGerman;
            menuTheme.Header = Strings.MenuTheme;
            menuFont.Header = Strings.MenuFont;

            // Customisation menu
            menuCustomise.Header = Strings.MenuCustomise;
            menuBackgroundColour.Header = Strings.MenuBackgroundColour;
            menuLabelColour.Header = Strings.MenuLabelColour;
            menuTextBoxColour.Header = Strings.MenuTextBoxColour;
            menuAbout.Header = Strings.MenuAbout;
            menuAboutApp.Header = Strings.MenuAboutApp;
            menuLightTheme.Header = Strings.MenuLightTheme;
            menuDarkTheme.Header = Strings.MenuDarkTheme;
            menuBlueTheme.Header = Strings.MenuBlueTheme;

            // Group headings
            grpVelocity.Header = Strings.GrpVelocity;
            grpDistance.Header = Strings.GrpDistance;
            grpTemperature.Header = Strings.GrpTemperature;
            grpRadius.Header = Strings.GrpRadius;

            // Buttons
            btnVelocity.Content = Strings.BtnCalculateVelocity;
            btnDistance.Content = Strings.BtnCalculateDistance;
            btnTemperature.Content = Strings.BtnConvertTemperature;
            btnRadius.Content = Strings.BtnCalculateHorizon;

            // Labels
            lblObserved.Text = Strings.LblObserved;
            lblRest.Text = Strings.LblRest;
            lblVelocity.Text = Strings.LblVelocity;
            lblParallax.Text = Strings.LblParallax;
            lblParsecs.Text = Strings.LblParsecs;
            lblLightYears.Text = Strings.LblLightYears;
            lblKm.Text = Strings.LblKm;
            lblCelsius.Text = Strings.LblCelsiusFull;
            lblKelvin.Text = Strings.LblKelvin;
            lblMass.Text = Strings.LblMass;
            lblRadius.Text = Strings.LblRadius;

            // Default ready message
            SetStatus(Strings.StatusReady);
        }

        // Sets selected application language.
        // Saves the language so it can be used again later.
        private void SetLanguage(string cultureCode)
        {
            // Create selected culture
            var culture = new CultureInfo(cultureCode);

            // Apply culture for UI text
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            // Save selected language
            Properties.Settings.Default.Language = cultureCode;
            Properties.Settings.Default.Save();
        }

        // Reopens the window to refresh the selected language.
        private void RefreshWindow()
        {
            var w = new MainWindow();
            Application.Current.MainWindow = w;
            w.Show();
            Close();
        }

        // Language menu actions
        private void English_Click(object sender, RoutedEventArgs e) {
            SetLanguage("en");
            RefreshWindow(); 
        }
        private void French_Click(object sender, RoutedEventArgs e) {
            SetLanguage("fr-FR");
            RefreshWindow();
        }
        private void German_Click(object sender, RoutedEventArgs e) {
            SetLanguage("de-DE");
            RefreshWindow();
        }

        // Applies the default light theme.
        // Good for normal daytime use.
        private void ApplyDefaultTheme()
        {
            // Main background colours
            MainDock.Background = Brushes.White;
            MainMenu.Background = Brushes.WhiteSmoke;
            MainStatusBar.Background = Brushes.WhiteSmoke;

            // Main title colour
            txtMainTitle.Foreground = Brushes.Black;

            // Apply colours to grouped controls
            ApplyLabelColour(Brushes.Black);
            ApplyButtonBackground(Brushes.LightGray);
            ApplyTextBoxBackground(Brushes.White);

            // Default font settings
            FontFamily = new FontFamily("Segoe UI");
            FontSize = 13;
        }

        // Applies dark theme.
        // Useful for low light or night mode.
        private void ApplyDarkTheme()
        {
            // Main background colours
            MainDock.Background = MakeBrush(34, 34, 34);
            MainMenu.Background = MakeBrush(45, 45, 45);
            MainStatusBar.Background = MakeBrush(45, 45, 45);

            // Main title colour
            txtMainTitle.Foreground = Brushes.White;

            // Apply colours to grouped controls
            ApplyLabelColour(Brushes.White);
            ApplyButtonBackground(MakeBrush(70, 70, 70));
            ApplyTextBoxBackground(MakeBrush(55, 55, 55));
        }

        // Applies blue theme.
        // Gives another visual option for the user.
        private void ApplyBlueTheme()
        {
            // Main background colours
            MainDock.Background = MakeBrush(230, 240, 255);
            MainMenu.Background = MakeBrush(200, 220, 245);
            MainStatusBar.Background = MakeBrush(200, 220, 245);

            // Main title colour
            txtMainTitle.Foreground = Brushes.DarkBlue;

            // Apply colours to grouped controls
            ApplyLabelColour(Brushes.DarkBlue);
            ApplyButtonBackground(MakeBrush(173, 216, 230));
            ApplyTextBoxBackground(Brushes.White);
        }

        // Creates a colour brush from RGB values.
        private static SolidColorBrush MakeBrush(byte r, byte g, byte b) =>
            new SolidColorBrush(Color.FromRgb(r, g, b));

        // Theme menu actions
        private void LightTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyDefaultTheme();
            SetStatus("Light theme applied");
        }

        private void DarkTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyDarkTheme();
            SetStatus("Dark theme applied");
        }

        private void BlueTheme_Click(object sender, RoutedEventArgs e)
        {
            ApplyBlueTheme();
            SetStatus("Blue theme applied");
        }

        // Opens system colour picker.
        // Returns selected colour for UI changes.
        private Brush? PickColour()
        {
            var dialog = new Forms.ColorDialog();

            if (dialog.ShowDialog() != Forms.DialogResult.OK)
                return null;

            var c = dialog.Color;
            return new SolidColorBrush(Color.FromArgb(c.A, c.R, c.G, c.B));
        }

        // Changes the main window background colour.
        private void BackgroundColour_Click(object sender, RoutedEventArgs e)
        {
            var brush = PickColour();
            if (brush == null) return;

            MainDock.Background = brush;
            SetStatus("Background colour updated");
        }

        // Changes label colours across the form.
        private void LabelColour_Click(object sender, RoutedEventArgs e)
        {
            var brush = PickColour();
            if (brush == null) return;

            ApplyLabelColour(brush);
            SetStatus("Label colour updated");
        }

        // Changes textbox background colours across the form.
        private void TextBoxColour_Click(object sender, RoutedEventArgs e)
        {
            var brush = PickColour();
            if (brush == null) return;

            ApplyTextBoxBackground(brush);
            SetStatus("Textbox colour updated");
        }

        // Opens font dialog.
        // Lets the user change font family and size.
        private void Font_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Forms.FontDialog();
            if (dialog.ShowDialog() != Forms.DialogResult.OK) return;

            FontFamily = new FontFamily(dialog.Font.Name);
            FontSize = dialog.Font.Size;
            SetStatus("Font updated");
        }

        // Shows application information.
        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                Strings.AboutMessage,
                Strings.AboutTitle,
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        // Applies selected colour to all labels and group titles.
        private void ApplyLabelColour(Brush colour)
        {
            // Loop through labels and apply colour
            foreach (var lbl in new[]
            {
                lblObserved, lblRest, lblVelocity, lblParallax,
                lblParsecs, lblLightYears, lblKm, lblCelsius,
                lblKelvin, lblMass, lblRadius
            })
            {
                lbl.Foreground = colour;
            }

            // Loop through group boxes and apply colour
            foreach (var grp in new[]
            {
                grpVelocity, grpDistance, grpTemperature, grpRadius
            })
            {
                grp.Foreground = colour;
            }

            // Apply colour to status bar text
            txtStatusBar.Foreground = colour;
        }

        // Applies selected colour to all buttons.
        private void ApplyButtonBackground(Brush colour)
        {
            foreach (var btn in new[]
            {
                btnVelocity, btnDistance, btnTemperature, btnRadius
            })
            {
                btn.Background = colour;
            }
        }

        // Applies selected colour to all textboxes.
        private void ApplyTextBoxBackground(Brush colour)
        {
            foreach (var txt in new[]
            {
                txtObserved, txtRest, txtVelocity, txtParallax,
                txtParsecs, txtLightYears, txtKm, txtCelsius,
                txtKelvin, txtMass, txtRadius
            })
            {
                txt.Background = colour;
            }
        }

        // Calculates star velocity using Doppler shift.
        // Validates input before sending data to server.
        private async void BtnVelocity_Click(object sender, RoutedEventArgs e)
        {
            // Step 1: validate observed wavelength
            if (!TryGetDouble(txtObserved.Text, out double observed))
            {
                MessageBox.Show(
                    Strings.MsgInvalidObserved,
                    Strings.MsgInputError,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 2: validate rest wavelength
            if (!TryGetDouble(txtRest.Text, out double rest))
            {
                MessageBox.Show(
                    Strings.MsgInvalidRest,
                    Strings.MsgInputError,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 3: prevent zero value that would cause invalid calculation
            if (rest == 0)
            {
                MessageBox.Show(
                    Strings.MsgRestZero,
                    Strings.MsgOutOfRangeTitle,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 4: disable button to prevent repeated clicks
            btnVelocity.IsEnabled = false;

            // Step 5: update status
            SetStatus("Processing velocity...");

            // Step 6: send request to server using gRPC
            var response = await SafeCall(() =>
                _client.CalculateVelocityAsync(new VelocityRequest
                {
                    ObservedWavelength = observed,
                    RestWavelength = rest
                }).ResponseAsync);

            // Step 7: enable button again
            btnVelocity.IsEnabled = true;

            // Stop if server call failed
            if (response == null) return;

            // Step 8: show result in scientific notation
            txtVelocity.Text = response.Velocity.ToString("E6");
            SetStatus("Velocity calculated successfully");
        }

        // Calculates star distance using parallax.
        // Shows result in parsecs, light years, and kilometres.
        private async void BtnDistance_Click(object sender, RoutedEventArgs e)
        {
            // Step 1: validate parallax input
            if (!TryGetDouble(txtParallax.Text, out double parallax))
            {
                MessageBox.Show(
                    Strings.MsgInvalidParallax,
                    Strings.MsgInputError,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 2: parallax must be greater than zero
            if (parallax <= 0)
            {
                MessageBox.Show(
                    Strings.MsgParallaxRange,
                    Strings.MsgOutOfRangeTitle,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 3: disable button during processing
            btnDistance.IsEnabled = false;

            // Step 4: update status
            SetStatus("Processing distance...");

            // Step 5: send request to server
            var response = await SafeCall(() =>
                _client.CalculateDistanceAsync(new DistanceRequest
                {
                    Parallax = parallax
                }).ResponseAsync);

            // Step 6: enable button again
            btnDistance.IsEnabled = true;

            // Stop if server call failed
            if (response == null) return;

            // Step 7: display returned values
            txtParsecs.Text = response.Parsecs.ToString("E6");
            txtLightYears.Text = response.LightYears.ToString("E6");
            txtKm.Text = response.Km.ToString("E6");
            SetStatus("Distance calculated successfully");
        }

        // Converts Celsius to Kelvin.
        // Prevents values below absolute zero.
        private async void BtnTemp_Click(object sender, RoutedEventArgs e)
        {
            // Step 1: validate Celsius input
            if (!TryGetDouble(txtCelsius.Text, out double celsius))
            {
                MessageBox.Show(
                    Strings.MsgInvalidCelsius,
                    Strings.MsgInputError,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 2: prevent values below absolute zero
            if (celsius < -273.15)
            {
                MessageBox.Show(
                    Strings.MsgCelsiusRange,
                    Strings.MsgOutOfRangeTitle,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 3: disable button during processing
            btnTemperature.IsEnabled = false;

            // Step 4: update status
            SetStatus("Processing temperature...");

            // Step 5: send request to server
            var response = await SafeCall(() =>
                _client.ConvertTemperatureAsync(new TemperatureRequest
                {
                    Celsius = celsius
                }).ResponseAsync);

            // Step 6: enable button again
            btnTemperature.IsEnabled = true;

            // Stop if server call failed
            if (response == null) return;

            // Step 7: display Kelvin result
            txtKelvin.Text = response.Kelvin.ToString("E6");
            SetStatus("Temperature converted successfully");
        }

        // Calculates black hole event horizon radius.
        // Uses mass value from user input.
        private async void BtnRadius_Click(object sender, RoutedEventArgs e)
        {
            // Step 1: validate mass input
            if (!TryGetDouble(txtMass.Text, out double mass))
            {
                MessageBox.Show(
                    Strings.MsgInvalidMass,
                    Strings.MsgInputError,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 2: mass must be positive
            if (mass <= 0)
            {
                MessageBox.Show(
                    Strings.MsgMassRange,
                    Strings.MsgOutOfRangeTitle,
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Step 3: disable button during processing
            btnRadius.IsEnabled = false;

            // Step 4: update status
            SetStatus("Processing radius...");

            // Step 5: send request to server
            var response = await SafeCall(() =>
                _client.CalculateRadiusAsync(new RadiusRequest
                {
                    Mass = mass
                }).ResponseAsync);

            // Step 6: enable button again
            btnRadius.IsEnabled = true;

            // Stop if server call failed
            if (response == null) return;

            // Step 7: display result in scientific notation
            txtRadius.Text = response.Radius.ToString("E6");
            SetStatus("Radius calculated successfully");
        }

        // Closes gRPC connection safely when application exits.
        protected override void OnClosed(EventArgs e)
        {
            _channel.Dispose();
            base.OnClosed(e);
        }
    }
}