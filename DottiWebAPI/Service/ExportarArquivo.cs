using ConversorBeneficios.DTO;
using Dapper;
using DottiWebAPI.Context;
using DottiWebAPI.DTOs;

namespace DottiWebAPI.Service
{
    public class ExportarArquivo
    {
        private readonly DapperContext _context;
        public ExportarArquivo(DapperContext context)
        {
            _context = context;
        }

        public List<PessoaDTO> ExportarArquivos(List<DiariasEventosDTO> DiariasEventosDTO)
        {
            var listpessoa = new List<PessoaDTO>();

            using (var connection = _context.CreateConnection())
            {
                foreach (var pess in DiariasEventosDTO)
                {
                    var pessoa = new PessoaDTO();
                    pessoa.CodColigada = pess.CODCOLIGADA;
                    pessoa.Chapa = pess.CODCOLAB;
                    pessoa.Nome = pess.NOME;

                    if (pess.COORDENADOR == "1")
                        pessoa.Valor = pess.VDCOORDENADOR;
                    else
                        pessoa.Valor = pess.VALORDIARIA;

                    var colab = GetDadosColaborador(pess.CODCOLAB);
                    if (colab.Item1)
                    {
                        pessoa.Chapa = colab.Item2.Chapa == null ? "0" : colab.Item2.Chapa;
                    }

                    listpessoa.Add(pessoa);

                    var result = connection.Execute($"update diariasevento set EXPORTADO = '1' where CODIGO = '{pess.CODIGO}'");
                }

                connection.Close();
            }


            return listpessoa;
        }

        public Tuple<bool, PessoaDTO, string> GetDadosColaborador(string codpessoa)
        {
            var query = "select pfunc.codcoligada,pfunc.chapa,ppessoa.nome from rm.pfunc,rm.ppessoa " +
                    "where rm.pfunc.codpessoa = rm.ppessoa.codigo and " +
                    $"rm.pfunc.codpessoa = '{codpessoa}' and rm.pfunc.codcoligada = 20";

            using (var connection = _context.CreateConnection())
            {
                var result = connection.Query<PessoaDTO>(query);
                connection.Close();

                var pessoa = result.FirstOrDefault();

                if (pessoa != null)
                {
                    if (pessoa.Chapa != null && pessoa.Chapa != "")
                        return new Tuple<bool, PessoaDTO, string>(true, pessoa, "");
                    else
                        return new Tuple<bool, PessoaDTO, string>(false, pessoa, "Dependente não encontrado.");
                }
                else
                    return new Tuple<bool, PessoaDTO, string>(false, new PessoaDTO(), "Dependente não encontrado.");
            }
        }
    }
}
