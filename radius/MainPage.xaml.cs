using Microsoft.Extensions.Primitives;
using System.Security.Cryptography.X509Certificates;

namespace radius
{
    public partial class MainPage : ContentPage
    {

        public double radius;
        public int number;


        public MainPage()
        {
            InitializeComponent();
        }

        // display message
        public void displayErr(string message) {
        
            errorLabel.Text = message;
            errorLabel.TextColor = Colors.Red;
        }

        // claculation
        public void calculate() 
        {

            errorLabel.TextColor = Colors.Transparent;



            


            double r = radius;
            double c = 2 * Math.PI * r;
            double a = Math.PI * (r * r);
            double v = 4.0 / 3.0 * Math.PI * (r * r * r);



            int radiusNumber = Convert.ToInt32(radius); // Example radius from 1–100
            int scale = (int)((radiusNumber / 100.0) * 200);


            resultRadius.Text = radius.ToString();
            lblSlideValue.Text = radius.ToString();
            resultCircum.Text =  c.ToString();
            resultArea.Text = a.ToString();
            resultVolume.Text = v.ToString();

            radiusCircle.WidthRequest = scale;
            radiusCircle.HeightRequest = scale;




        }

        private void radiusTxt_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(radiusTxt.Text))
            {

                displayErr("Radius is required");
                return;
            }


            string firstChar = radiusTxt.Text.Substring(0, 1);

            errorLabel.TextColor = Colors.Red;
            errorLabel.Text = $"{firstChar == "."}";

            if (firstChar == ".")
            {
                radiusTxt.Text = "";
                errorLabel.Text = "first character should not be dicimal";

                return;
            }

            if (radiusTxt.Text == "-")
            {
                displayErr("positive number only");
                return;
            }











            if (Convert.ToInt32(radiusTxt.Text) > 100) 
            {
                displayErr("number must be betwwen 1-100");
                return;
            }

            


           

            /*

            if (radius < 0) {
                displayErr("positive numbetr only");
                return;
            }
            */




            radius = Convert.ToDouble(radiusTxt.Text);
            number = Convert.ToInt32(radius);

            sldRadius.Value = number;
            radiusTxt.Text = number.ToString();
           



            calculate();
        }

        
        private void sldRadius_ValueChanged(object sender, ValueChangedEventArgs e)
        {

            radius = Convert.ToDouble(sldRadius.Value);
            number = Convert.ToInt32(radius);

            sldRadius.Value = number;
            radiusTxt.Text = number.ToString();


            calculate();

        }


        // hanlde btn
        private void btnNumber_Clicked(object sender, EventArgs e)
        {
            Button btn = sender as Button; 
             
            if (btn.Text == "Reset")
            {
                errorLabel.Text = "";
                sldRadius.Value = 0;
                radiusTxt.Text = "";
                return;
            }


            if (btn != null )
            {
                sldRadius.Value = Convert.ToDouble(btn.Text);
            }
        }
    }
}
