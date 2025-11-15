namespace ds10rec
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {

                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);

                string msg = "";

                if (etanol <= (0.7 * gasolina))
                {
                    msg = "O etanol está compensando para a sua Marca e Modelo";
                } else
                {
                    msg = "A gasolina está compensando para a sua Marca e Modelo";
                }


                DisplayAlert("Calculadora", msg, "ok");
            } catch (Exception ex)
            {
                DisplayAlert("Ops", ex.Message, "Fechar");
            }

        }//Fecha metodo
    }// fecha class
}//fecha namespace
