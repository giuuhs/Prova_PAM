using AppCopaHAS.ViewModels;
namespace AppCopaHAS.Views.Jogadores;


public partial class ListagemJogadorView : ContentPage
{
    ListagemJogadorViewModel viewModel;

    public ListagemJogadorView()
    {
        InitializeComponent();

        viewModel = new ListagemJogadorViewModel();
        BindingContext = viewModel;
        Title = "Listagem de Jogadores";


    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.ObterJogadores();
    }
}

