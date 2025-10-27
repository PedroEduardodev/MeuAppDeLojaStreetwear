using StreetStyle.Views;
using StreetStyle.Model;
using System.Collections.ObjectModel;

namespace StreetStyle
{
    public partial class MainPage : ContentPage
    {
        // Aqui você declara a lista de produtos
        public ObservableCollection<Produto> Produtos { get; set; }

        public MainPage()
        {
            InitializeComponent();

            // Criando os produtos de roupas
            Produtos = new ObservableCollection<Produto>
            {
                new Produto { Id = 1, Nome = "Camisa", Descricao = "Camisa estilosa", Preco = 79.90m, Ativo = 1, Imagem = "camiseta.png" },
                new Produto { Id = 2, Nome = "Boné", Descricao = "Boné moderno", Preco = 49.90m, Ativo = 1, Imagem = "bone.jpg" },
                new Produto { Id = 3, Nome = "Calça", Descricao = "Calça confortável", Preco = 99.90m, Ativo = 1, Imagem = "calca.jpg" },
                new Produto { Id = 4, Nome = "Tênis", Descricao = "Tênis esportivo", Preco = 149.90m, Ativo = 1, Imagem = "tenis.jpg" },
            };

            // Isso permite que o XAML acesse a lista
            this.BindingContext = this;
        }

        private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
        {

        }

        private void TapGestureRecognizer_Tapped_1(object sender, TappedEventArgs e)
        {
            Navigation.PushAsync(new Sobre());
        }

        private void entrarbtn_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new Principal());
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new Usuario());
        }
        private void LoginGoogle_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new LoginPage());
        }
    }
}
