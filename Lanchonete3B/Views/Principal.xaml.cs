using StreetStyle.Model;


namespace StreetStyle.Views;

public partial class Principal : ContentPage
{
	private Produto produto;
	public Principal()
	{
		InitializeComponent();

        var produtos = new List<Produto>
    {
        new Produto
        {
            Nome = "Boné",
            Descricao = "Boné streetwear com aba curva e design moderno. Ideal para o dia a dia.",
            Preco = 129.90m,
            Imagem = "bone.jpg"
        },
        new Produto
        {
            Nome = "Camisa",
            Descricao = "Camisa oversized com estampa urbana. Tecido leve e confortável.",
            Preco = 189.90m,
            Imagem = "camiseta.png"
        },
        new Produto
        {
            Nome = "Calça",
            Descricao = "Calça cargo de sarja com bolsos laterais e caimento solto. Estilo e conforto.",
            Preco = 249.90m,
            Imagem = "calca.jpg"
        },
        new Produto
        {
            Nome = "Tênis",
            Descricao = "Tênis street casual com sola alta e design contemporâneo. Perfeito para o rolê.",
            Preco = 399.90m,
            Imagem = "tenis.jpg"
        }
    };

        ProdutosCollectionView.ItemsSource = produtos;
    }
    //produto = new Produto();
    //GetAllProdutos();
}
	
	//protected async  void GetAllProdutos()
	//{
		
		
    //}
