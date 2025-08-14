using AutoMapper;
using DottiWebAPI.DTOs;


namespace GestãoAluguel.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<CpjMariaDbDTO, CpjDTO>()
                .ForMember(dest => dest.CODCPJ, opt => opt.MapFrom(src => src.codigo))
                .ForMember(dest => dest.CPJ, opt => opt.MapFrom(src => src.classificacao))
                .ForMember(dest => dest.DESCRICAO, opt => opt.MapFrom(src => src.descricao.ToUpper()))
                .ForMember(dest => dest.CODUSUARIOCAD, opt => opt.MapFrom(src => "1"))
                .ForMember(dest => dest.DTCRIACAO, opt => opt.MapFrom(src => DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")))
                .ForMember(dest => dest.ATIVO, opt => opt.MapFrom(src => true))
                .ReverseMap();


            CreateMap<CPagarMdbDTO, CPagarDTO>()
                .ForMember(dest => dest.DTLANCAMENTO, opt => opt.MapFrom(src => src.DataLancamento))
                .ForMember(dest => dest.DTVENCIMENTO, opt => opt.MapFrom(src => src.DataVencimento))
                .ForMember(dest => dest.DTBAIXA, opt => opt.MapFrom(src => src.DataBaixa))
                .ForMember(dest => dest.FORNECEDOR, opt => opt.MapFrom(src => src.Fornecedor.ToUpper()))
                .ForMember(dest => dest.DOCUMENTO, opt => opt.MapFrom(src => src.Documento.ToUpper()))
                .ForMember(dest => dest.CONTADRE, opt => opt.MapFrom(src => src.ContaDre.ToUpper()))
                .ForMember(dest => dest.COMPLEMENTO, opt => opt.MapFrom(src => src.Complemento.ToUpper()))
                .ForMember(dest => dest.VBRUTO, opt => opt.MapFrom(src => src.ValorBruto))
                .ForMember(dest => dest.FPAGAMENTO, opt => opt.MapFrom(src => src.FormaPagamento.ToUpper()))
                .ForMember(dest => dest.CANCELADO, opt => opt.MapFrom(src => src.Cancelado.ToUpper()))
                .ForMember(dest => dest.MOTIVOCANC, opt => opt.MapFrom(src => src.MotivoCancelamento.ToUpper()))
                .ForMember(dest => dest.CODUSUARIOCAD, opt => opt.MapFrom(src => "1"))
                .ForMember(dest => dest.DTCRIACAO, opt => opt.MapFrom(src => DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")))
                .ForMember(dest => dest.NOME_BANCO, opt => opt.MapFrom(src => src.Nome_Banco.ToUpper()))
                .ReverseMap();


                CreateMap<CReceberMdbDTO, CReceberDTO>()
                    .ForMember(dest => dest.TITULO, opt => opt.MapFrom(src => src.Titulo))
                    .ForMember(dest => dest.EMISSAONF, opt => opt.MapFrom(src => src.EmissaoNF))
                    .ForMember(dest => dest.DTLANCAMENTO, opt => opt.MapFrom(src => src.DataLancamento))
                    .ForMember(dest => dest.CLIENTE, opt => opt.MapFrom(src => src.Cliente.ToUpper()))
                    .ForMember(dest => dest.DTVENCIMENTO, opt => opt.MapFrom(src => src.DataVencimento))
                    .ForMember(dest => dest.DTBAIXA, opt => opt.MapFrom(src => src.DataBaixa))
                    .ForMember(dest => dest.DOCUMENTO, opt => opt.MapFrom(src => src.Documento.ToUpper()))
                    .ForMember(dest => dest.CONTADRE, opt => opt.MapFrom(src => src.ContaDre.ToUpper()))
                    .ForMember(dest => dest.COMPLEMENTO, opt => opt.MapFrom(src => src.Complemento.ToUpper()))
                    .ForMember(dest => dest.VBRUTO, opt => opt.MapFrom(src => src.ValorBruto))
                    .ForMember(dest => dest.VALOR, opt => opt.MapFrom(src => src.Valor))
                    .ForMember(dest => dest.CENTROCUSTO, opt => opt.MapFrom(src => src.CentroDeCusto))
                    .ForMember(dest => dest.PORCCENTROCUSTO, opt => opt.MapFrom(src => src.PercentCentroDeCusto))
                    .ForMember(dest => dest.DESCRICAOCC, opt => opt.MapFrom(src => src.DescricaoCC.ToUpper()))
                    .ForMember(dest => dest.VALORCC, opt => opt.MapFrom(src => src.ValorCC))
                    .ForMember(dest => dest.FPAGAMENTO, opt => opt.MapFrom(src => src.FormaPagamento.ToUpper()))
                    .ForMember(dest => dest.CANCELADO, opt => opt.MapFrom(src => src.Cancelado.ToUpper()))
                    .ForMember(dest => dest.MOTIVOCANC, opt => opt.MapFrom(src => src.MotivoCancelamento.ToUpper()))
                    .ForMember(dest => dest.DTCRIACAO, opt => opt.MapFrom(src => DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")))
                    .ForMember(dest => dest.CODUSUARIOCAD, opt => opt.MapFrom(src => "1"))
                    .ReverseMap();


        }
    }
}
