using AppCopaHAS.ViewModels;

namespace AppCopaHAS.Views.Jogadores;

public partial class CadastroJogadorView : ContentPage
{
    public CadastroJogadorView()
    {
        InitializeComponent();
        BindingContext = new CadastroJogadorViewModel();
    }
}