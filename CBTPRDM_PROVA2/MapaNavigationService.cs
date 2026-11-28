/*
Nome: Kaik Persike Maiorquino
Prontuário: CB3029689

Nome: Luiz Gustavo Verissimo Monteiro
Prontuário: CB3030326
*/
namespace CBTPRDM_PROVA2;

public class MapaNavigationService
{
    public async Task AbrirMapa()
    {
        var pagina = Application.Current?.Windows[0].Page;

        if (pagina is NavigationPage navigationPage)
        {
            await navigationPage.PushAsync(new MapaPage());
        }
    }
}
