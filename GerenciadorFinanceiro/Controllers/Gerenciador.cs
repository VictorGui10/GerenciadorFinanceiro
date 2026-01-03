using Dapper;
using System.Collections.Generic;
using System.Linq;
using GerenciadorFinanceiro.DataBase.References;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System;
using MySql.Data.MySqlClient;

namespace GerenciadorFinanceiro.DTOS
{
    public class Gerenciador
    {
        public void CadastroCategoria(string categoria, string tipo)
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                {
                    string sql = @"INSERT INTO vg_categorias (categoria, tipo) 
                               VALUES (@Categoria, @Tipo)";
                    conn.Execute(sql, new { Categoria = categoria, Tipo = tipo });
                }
            }
        }

        public List<string> ObterCategorias()
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = @"SELECT categoria FROM vg_categorias ORDER BY categoria";
                return conn.Query<string>(sql).ToList();
            }
        }

        public void SalvarReceitaDesp(string tipoEscolhido, string categoriaescolhida, DateTime data, string periodoescolhido, decimal valor)
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                {
                    string sql = @"INSERT INTO vg_valores (tipo, categoria,data,periodo,valor) 
                               VALUES (@tipoEscolhido,@categoriaescolhida,@data,@periodoescolhido,@valor)";
                    conn.Execute(sql, new {tipoEscolhido = tipoEscolhido, categoriaescolhida = categoriaescolhida, data = data, periodoescolhido = periodoescolhido, valor = valor });
                }
            }
        }

        public void ExcluirReceitaDeps(int idLancamento)
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = @"DELETE FROM vg_valores WHERE IdLancamento = @id";
                conn.Execute(sql, new { id = idLancamento });
            }
        }

        public List<ValoresCadastradosDTO> ObterValores()
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = @"SELECT * FROM vg_valores ORDER BY IdLancamento";
                return conn.Query<ValoresCadastradosDTO>(sql).ToList();
            }
        }

        public List<RelatorioDTO> Relatorio(string mesescolhido)
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = @"SELECT * FROM vg_valores WHERE periodo = @mesescolhido";
                return conn.Query<RelatorioDTO>(sql, new { mesescolhido = mesescolhido}).ToList();
            }
        }

        public List<string> ObterPeriodo()
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = @"SELECT periodo FROM vg_periodos ORDER BY codperiodo";
                return conn.Query<string>(sql).ToList();               
            }
        }

        public decimal ObterTotalReceitas()
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = "SELECT SUM(valor) FROM vg_valores WHERE tipo = 'Receita'";
                return conn.ExecuteScalar<decimal?>(sql) ?? 0;
            }
        }

        public decimal ObterTotalDespesas()
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();
                string sql = "SELECT SUM(valor) FROM vg_valores WHERE tipo = 'Despesa'";
                return conn.ExecuteScalar<decimal?>(sql) ?? 0;
            }
        }

        public Dictionary<string, decimal> ObterValoresPorCategoria()
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();

                string sql = "SELECT categoria, SUM(valor) as total FROM vg_valores GROUP BY categoria";
                var resultado = conn.Query(sql)
                                   .ToDictionary(row => (string)row.categoria, row => (decimal)row.total);
                return resultado;
            }
        }

        public void AtualizandoRegistro(ValoresCadastradosDTO item)
        {
            using (var conn = new Connection().GetConnection())
            {
                conn.Open();

                string sql = @"UPDATE vg_valores 
                       SET categoria = @Categoria,
                           tipo = @Tipo,
                           data = @Data,
                           valor = @Valor
                       WHERE IdLancamento = @IdLancamento";

                conn.Execute(sql, item);
            }
        }

        public string BuscarTipoPorCategoria(string nomeCategoria)
        {
            using (var conn = new Connection().GetConnection())
            {
                string sql = "SELECT Tipo FROM vg_categorias WHERE categoria = @categoria LIMIT 1";
                return conn.QueryFirstOrDefault<string>(sql, new { categoria = nomeCategoria });
            }
        }



    }
}
