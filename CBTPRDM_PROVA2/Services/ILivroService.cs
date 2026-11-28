/*
Nome: Kaik Persike Maiorquino
Prontuário: CB3029689

Nome: Luiz Gustavo Verissimo Monteiro
Prontuário: CB3030326
*/

namespace CBTPRDM_PROVA2.Services
{
    internal interface ILivroService
    {
        Task InitializeAsync();
        Task<List<Data.Livro>> GetLivros();
        Task<Data.Livro> GetLivroById(int id);
        Task<int> AddLivro(Data.Livro livro);
        Task<int> UpdateLivro(Data.Livro livro);
        Task<int> DeleteLivro(Data.Livro livro);
    }
}
