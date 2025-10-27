namespace StreetStyle.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}
    private void Entrar_Clicked(object sender, EventArgs e)
    {
        string usuario = usuarioEntry.Text;
        string senha = senhaEntry.Text;

        // Exemplo simples de validação
        if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
        {
            DisplayAlert("Erro", "Por favor, preencha todos os campos.", "OK");
        }
        else
        {
            DisplayAlert("Login", $"Bem-vindo, {usuario}!", "OK");
            // Aqui depois você pode redirecionar para outra página:
            // Navigation.PushAsync(new Principal());
        }
    }
}
