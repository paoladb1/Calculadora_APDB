namespace Paola
{
    public partial class MainPage : ContentPage
    {
        string operador = "";
        double num1 = 0;
        bool nuevoNumero = true;
        public MainPage()
        {
            InitializeComponent();
        }
        private void AgregarCaracter(object sender, EventArgs e)
        {
            var boton = sender as Button;
            string caracter = boton.Text;
            if ("+-*/%".Contains(caracter))
            {
                if (double.TryParse(Pantalla.Text, out num1))
                {
                    operador = caracter;
                    nuevoNumero = true;
                }
                return;
            }
            if (caracter == "." && Pantalla.Text.Contains("."))
                return;
            if (Pantalla.Text == "0" || nuevoNumero)
            {
                Pantalla.Text = caracter;
                nuevoNumero = false;
            }
            else
            {
                Pantalla.Text += caracter;
            }
        }
        private void CalcularResultado(object sender, EventArgs e)
        {
            if (!double.TryParse(Pantalla.Text, out double num2))
            {
                Pantalla.Text = "Error: entrada inválida";
                return;
            }
            double resultado = 0;
            switch (operador)
            {
                case "+":
                    resultado = num1 + num2;
                    break;
                case "-":
                    resultado = num1 - num2;
                    break;
                case "*":
                    resultado = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        Pantalla.Text = "Error: división entre cero";
                        return;
                    }
                    resultado = num1 / num2;
                    break;
                case "%":
                    resultado = num1 * num2 / 100;
                    break;
                default:
                    Pantalla.Text = "Operador inválido";
                    return;
            }
            Pantalla.Text = resultado.ToString();
            nuevoNumero = true;
        }
        private void LimpiarPantalla(object sender, EventArgs e)
        {
            Pantalla.Text = "0";
            operador = "";
            num1 = 0;
            nuevoNumero = true;
        }
        private void BorrarUltimo(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Pantalla.Text) && Pantalla.Text.Length > 1)
                Pantalla.Text = Pantalla.Text.Substring(0, Pantalla.Text.Length - 1);
            else
                Pantalla.Text = "0";
        }


    }
}
