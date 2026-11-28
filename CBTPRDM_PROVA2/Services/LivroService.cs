/*
Nome: Kaik Persike Maiorquino
Prontuário: CB3029689

Nome: Luiz Gustavo Verissimo Monteiro
Prontuário: CB3030326
*/
using CBTPRDM_PROVA2.Data;
using SQLite;

namespace CBTPRDM_PROVA2.Services
{
    public class LivroService : ILivroService
    {
        private SQLiteAsyncConnection _dbConnection;

        public async Task InitializeAsync()
        {
            await SetUpDb();
        }

        private async Task SetUpDb()
        {
            if (_dbConnection == null)
            {
                string dbPath =
                    Path.Combine(FileSystem.Current.AppDataDirectory, "livros.db3");

                _dbConnection = new SQLiteAsyncConnection(dbPath);

                await _dbConnection.CreateTableAsync<Livro>();

                // Verifica se existem livros cadastrados
                var quantidade = await _dbConnection.Table<Livro>().CountAsync();

                // Insere livros de demonstração somente se o banco estiver vazio
                if (quantidade == 0)
                {
                    var livrosIniciais = new List<Livro>
                    {
                        new Livro
                        {
                            Nome = "Dom Casmurro",
                            Autor = "Machado de Assis",
                            Email = "machado@example.com",
                            ISBN = "9788535902778"
                        },

                        new Livro
                        {
                            Nome = "O Pequeno Principe",
                            Autor = "Antoine de Saint-Exupery",
                            Email = "antoine@example.com",
                            ISBN = "9780156012195"
                        },

                        new Livro
                        {
                            Nome = "A Revolucao dos Bichos",
                            Autor = "George Orwell",
                            Email = "george@example.com",
                            ISBN = "9780451526342"
                        },

                        new Livro
                        {
                            Nome = "O Hobbit",
                            Autor = "J. R. R. Tolkien",
                            Email = "tolkien@example.com",
                            ISBN = "9780547928227"
                        },

                        new Livro
                        {
                            Nome = "1984",
                            Autor = "George Orwell",
                            Email = "george@example.com",
                            ISBN = "9780451524935"
                        }
                    };

                    await _dbConnection.InsertAllAsync(livrosIniciais);
                }
            }
        }

        public async Task<int> AddLivro(Livro livro)
        {
            return await _dbConnection.InsertAsync(livro);
        }

        public async Task<int> DeleteLivro(Livro livro)
        {
            return await _dbConnection.DeleteAsync(livro);
        }

        public async Task<int> UpdateLivro(Livro livro)
        {
            return await _dbConnection.UpdateAsync(livro);
        }

        public async Task<List<Livro>> GetLivros()
        {
            return await _dbConnection.Table<Livro>().ToListAsync();
        }

        public async Task<Livro> GetLivroById(int id)
        {
            return await _dbConnection.FindAsync<Livro>(id);
        }
    }
}
