using Conexion_Externa.Servicio;
using Conexion_Externa.Models;
namespace Conexion_Externa
{
    public partial class MainPage : ContentPage
    {
        private readonly Database _db = new();

        public MainPage()
        {
            InitializeComponent();
            cargar();
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
        }
        private async Task cargar()
        {
            var empleo = await _db.Obtener();
            listado.ItemsSource = empleo;
        }
        private List<Empleados> Obtengo()
        {
            return ((List<Empleados>)listado.ItemsSource)
                .Where(e => e.opcion)
                .ToList();
        }
        private async void agrego(object sender, EventArgs a)
        {
            if(string.IsNullOrWhiteSpace(txtNombre.Text)||
                string.IsNullOrWhiteSpace(txtEmail.Text)||
                string.IsNullOrWhiteSpace(txtSalario.Text))
            {
                await DisplayAlert("Error","Faltan datos","OK");
                return;
            }
            if(!decimal.TryParse(txtSalario.Text,out decimal salario))
            {
                await DisplayAlert("Error","Salario invalido","OK");
                return;
            }
            await _db.crear(txtNombre.Text, txtEmail.Text, salario);
            await DisplayAlert("Exito","Empleado agregado","OK");  

            txtNombre.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtSalario.Text = string.Empty;
            await cargar();
        }

        private async void actualizo(object sender, EventArgs a)
        {
            var empleados = Obtengo();
            if(!empleados.Any())
            {
                await DisplayAlert("Error","No hay empleados seleccionados","OK");
                return;
            }
            foreach(var emp in empleados)
            {
                await _db.Actualizo(emp.ID, emp.Nombre, emp.Email, (decimal)emp.Salario);
            }
            await DisplayAlert("Exito","Empleados actualizados","OK");
            await cargar();
        }
        private async void elimino(object sender, EventArgs a)
        {
            var empleados = Obtengo();
            if(!empleados.Any())
            {
                await DisplayAlert("Error","No hay empleados seleccionados","OK");
                return;
            }
            foreach(var emp in empleados)
            {
                await _db.Elimino(emp.ID);
            }
            await DisplayAlert("Exito","Empleados eliminados","OK");
            await cargar();
        }

    }
}
