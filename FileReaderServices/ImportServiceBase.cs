using IMPORTADOR_CLIPSE.DB;
using IMPORTADOR_CLIPSE.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace IMPORTADOR_CLIPSE.FileReaderServices
{
    public abstract class ImportServiceBase
    {
        protected readonly DataBaseService _dataBaseService;

        protected ImportServiceBase()
        {
            _dataBaseService = new DataBaseService();
        }

        protected void RegistrarErro(string errMsg)
        {
            string logFilePath = "log-erro.txt";
            try
            {
                using var arquivo = new StreamWriter(logFilePath, true);
                arquivo.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {errMsg}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao escrever no arquivo de log: " + ex.Message);
            }
        }

        protected async Task<bool> ExisteProdutoAsync(int plu)
        {
            var produtos = await _dataBaseService.GetAllProdutosAsync();
            return produtos.Any(p => p.Plu == plu);
        }

        protected async Task<bool> ComparaDBAsync(int plu, string descricao, double preco, int venda, int validade)
        {
            var produtos = await _dataBaseService.GetAllProdutosAsync();
            var produtoDb = produtos.FirstOrDefault(p => p.Plu == plu);
            if (produtoDb == null) return false;
            return produtoDb.Descricao == descricao &&
                   Math.Abs(produtoDb.Preco - preco) < 0.01 &&
                   produtoDb.Venda == venda &&
                   produtoDb.Validade == validade;
        }

        protected async Task EditProductAsync(Produto produto)
        {
            await _dataBaseService.EditarProdutoAsync(produto);
        }

        protected async Task CriaNovoProdutoAsync(Produto produto)
        {
            await _dataBaseService.InsertIntoProdutosAsync(produto);
        }
    }
}
