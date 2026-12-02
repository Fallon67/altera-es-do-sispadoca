using System.Net.Http;
using System.Text.Json;
using SisPadoca.Data;

namespace SisPadoca.Services;

public sealed class LocationService
{
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(20) };

    public static async Task<DataItem[]> GetStatesAsync()
    {
        var local = Repository.Query("SELECT id, sigla || ' - ' || nome AS nome FROM estados ORDER BY nome");
        return local.Rows.Cast<System.Data.DataRow>()
            .Select(r => new DataItem(Convert.ToInt32(r["id"]), r["nome"].ToString()!, r["nome"].ToString()!.Split(" - ")[0]))
            .ToArray();
    }

    public static async Task<DataItem[]> GetMunicipalitiesAsync(int stateId, string uf)
    {
        var local = Repository.Query(
            "SELECT id, nome FROM municipios WHERE estado_id=$id ORDER BY nome",
            ("$id", stateId));
        if (local.Rows.Count > 0)
            return local.Rows.Cast<System.Data.DataRow>()
                .Select(r => new DataItem(Convert.ToInt32(r["id"]), r["nome"].ToString()!, r["nome"].ToString()!))
                .ToArray();

        try
        {
            var json = await Http.GetStringAsync(
                $"https://servicodados.ibge.gov.br/api/v1/localidades/estados/{Uri.EscapeDataString(uf)}/municipios?orderBy=nome");
            using var document = JsonDocument.Parse(json);
            var result = new List<DataItem>();
            foreach (var item in document.RootElement.EnumerateArray())
            {
                var id = item.GetProperty("id").GetInt32();
                var name = item.GetProperty("nome").GetString() ?? "";
                Repository.Execute(
                    "INSERT OR IGNORE INTO municipios(estado_id,nome,ibge_id) VALUES($estado,$nome,$ibge)",
                    ("$estado", stateId), ("$nome", name), ("$ibge", id));
            }
            var saved = Repository.Query(
                "SELECT id, nome FROM municipios WHERE estado_id=$id ORDER BY nome",
                ("$id", stateId));
            return saved.Rows.Cast<System.Data.DataRow>()
                .Select(r => new DataItem(Convert.ToInt32(r["id"]), r["nome"].ToString()!, r["nome"].ToString()!))
                .ToArray();
        }
        catch
        {
            return Array.Empty<DataItem>();
        }
    }
}

public sealed record DataItem(int Id, string Name, string Value);
