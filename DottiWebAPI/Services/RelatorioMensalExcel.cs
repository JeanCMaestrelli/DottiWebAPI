using ClosedXML.Excel;
using System.Globalization;

namespace DottiWebAPI.Services;

public record ResumoMensalSocio(string Nome, DateTime Inicio, DateTime Fim, List<DistribuicaoMensal> Meses);

public static class RelatorioMensalExcel
{
    public static byte[] Gerar(IReadOnlyList<ResumoMensalSocio> socios)
    {
        if (socios.Count == 0) throw new ArgumentException("Nenhum sócio informado.");
        var inicio = socios[0].Inicio;
        var fim = socios[0].Fim;
        if (socios.Any(x => x.Inicio != inicio || x.Fim != fim))
            throw new ArgumentException("Os sócios devem ter o mesmo período de referência.");
        var meses = new List<DateTime>();
        for (var mes = new DateTime(inicio.Year, inicio.Month, 1);
             mes <= new DateTime(fim.Year, fim.Month, 1); mes = mes.AddMonths(1)) meses.Add(mes);
        if (meses.Count == 0 || meses.Count > 16382) throw new ArgumentException("Período inválido para exportação.");

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Relatório mensal");
        var verde = XLColor.FromHtml("#024638");
        var dourado = XLColor.FromHtml("#85714D");
        var claro = XLColor.FromHtml("#EAF1EC");
        var cultura = CultureInfo.GetCultureInfo("pt-BR");
        var ultimaColuna = meses.Count + 2;
        const string moeda = "\"R$\" #,##0.00;[Red](\"R$\" #,##0.00);\"R$\" 0.00";
        sheet.Style.Font.FontName = "Arial";
        sheet.Style.Font.FontSize = 10;
        sheet.Column(1).Width = 39;
        sheet.Columns(2, ultimaColuna).Width = 18;
        sheet.SheetView.FreezeRows(3);
        sheet.SheetView.FreezeColumns(1);
        sheet.ShowGridLines = false;

        sheet.Range(1, 1, 1, ultimaColuna).Merge().Value = "Dotti • Relatório mensal de distribuição de lucros";
        sheet.Range(1, 1, 1, ultimaColuna).Style.Fill.BackgroundColor = verde;
        sheet.Range(1, 1, 1, ultimaColuna).Style.Font.FontColor = XLColor.White;
        sheet.Range(1, 1, 1, ultimaColuna).Style.Font.Bold = true;
        sheet.Range(1, 1, 1, ultimaColuna).Style.Font.FontSize = 15;
        sheet.Row(1).Height = 34;
        sheet.Range(2, 1, 2, ultimaColuna).Merge().Value = $"Período: {inicio:dd/MM/yyyy} a {fim:dd/MM/yyyy}";
        sheet.Row(2).Height = 24;
        sheet.Range(3, 1, 3, ultimaColuna).Merge().Value = "Fonte: mapas de distribuição dos sócios selecionados.";
        sheet.Row(3).Height = 20;
        var linha = 5;
        var linhasBruto = new List<int>();
        var linhasIR = new List<int>();
        var linhasAdiantamento = new List<int>();
        var linhasLiquido = new List<int>();

        foreach (var socio in socios)
        {
            sheet.Range(linha, 1, linha, ultimaColuna).Merge().Value = socio.Nome;
            sheet.Range(linha, 1, linha, ultimaColuna).Style.Font.Bold = true;
            sheet.Range(linha, 1, linha, ultimaColuna).Style.Font.FontColor = verde;
            sheet.Range(linha, 1, linha, ultimaColuna).Style.Fill.BackgroundColor = claro;
            sheet.Range(linha, 1, linha, ultimaColuna).Style.Alignment.WrapText = true;
            sheet.Row(linha++).Height = 30;
            sheet.Cell(linha, 1).Value = "Descrição";
            for (var i = 0; i < meses.Count; i++)
                sheet.Cell(linha, i + 2).Value = cultura.TextInfo.ToTitleCase(meses[i].ToString("MMMM/yyyy", cultura));
            sheet.Cell(linha, ultimaColuna).Value = "Total do período";
            var cabecalho = sheet.Range(linha, 1, linha, ultimaColuna);
            cabecalho.Style.Fill.BackgroundColor = verde;
            cabecalho.Style.Font.FontColor = XLColor.White;
            cabecalho.Style.Font.Bold = true;
            cabecalho.Style.Alignment.WrapText = true;
            sheet.Row(linha++).Height = 30;
            var bruto = linha++;
            var ir = linha++;
            var temAdiantamentos = socio.Meses.Any(x => x.Adiantamentos != 0);
            int? adiantamento = temAdiantamentos ? linha++ : null;
            var liquido = linha++;
            linhasBruto.Add(bruto); linhasIR.Add(ir); linhasLiquido.Add(liquido);
            if (adiantamento.HasValue) linhasAdiantamento.Add(adiantamento.Value);
            var aliquotas = socio.Meses.SelectMany(x =>
                x.AliquotasIR?.Any(v => v != 0) == true ? x.AliquotasIR! : x.AliquotasConfiguradas ?? Array.Empty<decimal>())
                .Where(x => x != 0).Distinct().OrderBy(x => x).ToArray();
            var descricaoIR = aliquotas.Length == 0 ? "Retenção IR" : "Retenção IR (" +
                string.Join(" / ", aliquotas.Select(x => x.ToString("0.##", cultura) + "%")) + ")";
            sheet.Cell(bruto, 1).Value = "Valor bruto da distribuição de lucros";
            sheet.Cell(ir, 1).Value = descricaoIR;
            if (adiantamento.HasValue) sheet.Cell(adiantamento.Value, 1).Value = "Adiantamentos";
            sheet.Cell(liquido, 1).Value = "Valor líquido a receber";
            var descricoes = sheet.Range(bruto, 1, liquido, 1);
            descricoes.Style.Fill.BackgroundColor = dourado;
            descricoes.Style.Font.FontColor = XLColor.White;
            descricoes.Style.Alignment.WrapText = true;
            for (var i = 0; i < meses.Count; i++)
            {
                var mes = socio.Meses.SingleOrDefault(x => x.Mes == meses[i]);
                var coluna = i + 2;
                sheet.Cell(bruto, coluna).Value = mes?.Bruto ?? 0;
                sheet.Cell(ir, coluna).Value = mes?.IR ?? 0;
                if (adiantamento.HasValue) sheet.Cell(adiantamento.Value, coluna).Value = mes?.Adiantamentos ?? 0;
                var letra = XLHelper.GetColumnLetterFromNumber(coluna);
                sheet.Cell(liquido, coluna).FormulaA1 = $"{letra}{bruto}-{letra}{ir}" +
                    (adiantamento.HasValue ? $"-{letra}{adiantamento}" : "");
            }
            for (var r = bruto; r <= liquido; r++)
            {
                sheet.Row(r).Height = 32;
                var ultimaLetra = XLHelper.GetColumnLetterFromNumber(ultimaColuna - 1);
                sheet.Cell(r, ultimaColuna).FormulaA1 = $"SUM(B{r}:{ultimaLetra}{r})";
            }
            sheet.Range(bruto, 2, liquido, ultimaColuna).Style.NumberFormat.Format = moeda;
            sheet.Range(bruto, 2, liquido, ultimaColuna).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            sheet.Range(bruto, ultimaColuna, liquido, ultimaColuna).Style.Font.Bold = true;
            sheet.Range(liquido, 2, liquido, ultimaColuna).Style.Fill.BackgroundColor = claro;
            sheet.Range(liquido, 1, liquido, ultimaColuna).Style.Font.Bold = true;
            sheet.Range(bruto, 1, liquido, ultimaColuna).Style.Border.InsideBorder = XLBorderStyleValues.Hair;
            sheet.Range(bruto, 1, liquido, ultimaColuna).Style.Border.InsideBorderColor = XLColor.FromHtml("#E0E5E0");
            linha += 2;
        }

        sheet.Range(linha, 1, linha, ultimaColuna).Merge().Value = "Total dos sócios selecionados";
        sheet.Range(linha, 1, linha, ultimaColuna).Style.Fill.BackgroundColor = verde;
        sheet.Range(linha, 1, linha, ultimaColuna).Style.Font.FontColor = XLColor.White;
        sheet.Range(linha, 1, linha, ultimaColuna).Style.Font.Bold = true;
        sheet.Row(linha++).Height = 28;
        foreach (var total in new[] {
            ("Valor bruto", linhasBruto), ("Retenção IR", linhasIR),
            ("Adiantamentos", linhasAdiantamento), ("Valor líquido", linhasLiquido) })
        {
            sheet.Cell(linha, 1).Value = total.Item1;
            sheet.Row(linha).Height = 25;
            for (var c = 2; c <= ultimaColuna; c++)
            {
                var letra = XLHelper.GetColumnLetterFromNumber(c);
                sheet.Cell(linha, c).FormulaA1 = total.Item2.Count == 0 ? "0" :
                    "SUM(" + string.Join(',', total.Item2.Select(r => $"{letra}{r}")) + ")";
                sheet.Cell(linha, c).Style.NumberFormat.Format = moeda;
            }
            sheet.Range(linha, 1, linha, ultimaColuna).Style.Fill.BackgroundColor = claro;
            sheet.Range(linha, 1, linha, ultimaColuna).Style.Font.Bold = true;
            linha++;
        }
        sheet.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        sheet.PageSetup.PagesWide = 1;
        sheet.PageSetup.PagesTall = 0;
        workbook.RecalculateAllFormulas();
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}
