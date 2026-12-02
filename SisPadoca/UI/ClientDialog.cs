using System.Data;
using SisPadoca.Data;
using SisPadoca.Services;

namespace SisPadoca.UI;

public sealed class ClientDialog : DialogBase
{
    private readonly int? clientId;
    private readonly TextBox cpf = TextBox();
    private readonly TextBox name = TextBox();
    private readonly ComboBox sex = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker birth = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true };
    private readonly TextBox phone = TextBox();
    private readonly TextBox email = TextBox();
    private readonly TextBox cep = TextBox();
    private readonly TextBox address = TextBox();
    private readonly TextBox number = TextBox();
    private readonly TextBox neighborhood = TextBox();
    private readonly ComboBox state = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox municipality = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private DataItem[] states = Array.Empty<DataItem>();

    public ClientDialog(int? id) : base(id == null ? "Cadastro de cidadão" : "Editar cidadão", 700, 760)
    {
        clientId = id;
        sex.Items.AddRange(new object[] { "Não informado", "Feminino", "Masculino", "Outro" });
        AddField("CPF (11 números)", cpf);
        AddField("Nome completo", name);
        AddField("Sexo", sex);
        AddField("Nascimento", birth);
        AddField("Celular", phone);
        AddField("E-mail", email);
        AddField("CEP", cep);
        AddField("Endereço", address);
        AddField("Número", number);
        AddField("Bairro", neighborhood);
        AddField("Estado", state);
        AddField("Município", municipality);
        cpf.MaxLength = 11;
        cep.MaxLength = 8;
        state.SelectedIndexChanged += async (_, _) => await LoadMunicipalities();
        SaveButton.Click += Save;
        Load += async (_, _) => await InitializeForm();
    }

    private async Task InitializeForm()
    {
        states = await LocationService.GetStatesAsync();
        state.DisplayMember = nameof(DataItem.Name);
        state.ValueMember = nameof(DataItem.Id);
        state.DataSource = states;
        if (clientId == null) return;

        var dt = Repository.Query("SELECT * FROM clientes WHERE id=$id", ("$id", clientId));
        if (dt.Rows.Count == 0) return;
        var r = dt.Rows[0];
        cpf.Text = r["cpf"].ToString();
        cpf.Enabled = false;
        name.Text = r["nome"].ToString();
        sex.Text = r["sexo"].ToString();
        if (DateTime.TryParse(r["data_nasc"].ToString(), out var date)) { birth.Value = date; birth.Checked = true; }
        phone.Text = r["celular"].ToString();
        email.Text = r["email"].ToString();
        cep.Text = r["cep"].ToString();
        address.Text = r["endereco"].ToString();
        number.Text = r["numero"].ToString();
        neighborhood.Text = r["bairro"].ToString();
        var loc = Repository.Query("""
            SELECT e.id AS estado_id, e.sigla FROM municipios m
            JOIN estados e ON e.id=m.estado_id WHERE m.id=$id
            """, ("$id", r["municipio_id"]));
        if (loc.Rows.Count > 0)
        {
            state.SelectedValue = Convert.ToInt32(loc.Rows[0]["estado_id"]);
            await LoadMunicipalities();
            municipality.SelectedValue = Convert.ToInt32(r["municipio_id"]);
        }
    }

    private async Task LoadMunicipalities()
    {
        if (state.SelectedItem is not DataItem selected) return;
        var uf = selected.Name.Split(" - ").First();
        municipality.DataSource = null;
        var list = await LocationService.GetMunicipalitiesAsync(selected.Id, uf);
        municipality.DisplayMember = nameof(DataItem.Name);
        municipality.ValueMember = nameof(DataItem.Id);
        municipality.DataSource = list;
        if (list.Length == 0)
            MessageBox.Show("Não foi possível obter os municípios do IBGE. Verifique sua conexão com a internet e selecione o estado novamente.", "Localidades");
    }

    private void Save(object? sender, EventArgs e)
    {
        var digitsCpf = new string(cpf.Text.Where(char.IsDigit).ToArray());
        var digitsCep = new string(cep.Text.Where(char.IsDigit).ToArray());
        if (digitsCpf.Length != 11 || string.IsNullOrWhiteSpace(name.Text))
        {
            MessageBox.Show("Informe um CPF com 11 dígitos e o nome completo.");
            return;
        }
        if (municipality.SelectedValue == null)
        {
            MessageBox.Show("Selecione o estado e o município. A lista de municípios é carregada pela API do IBGE.");
            return;
        }
        try
        {
            var parameters = new (string, object?)[]
            {
                ("$cpf", digitsCpf), ("$nome", name.Text.Trim()), ("$sexo", sex.Text),
                ("$nasc", birth.Checked ? birth.Value.ToString("yyyy-MM-dd") : null),
                ("$cel", phone.Text.Trim()), ("$email", email.Text.Trim()), ("$cep", digitsCep),
                ("$municipio", Convert.ToInt32(municipality.SelectedValue)),
                ("$endereco", address.Text.Trim()), ("$numero", number.Text.Trim()), ("$bairro", neighborhood.Text.Trim())
            };
            if (clientId == null)
                Repository.Execute("""
                    INSERT INTO clientes(cpf,nome,sexo,data_nasc,celular,email,cep,municipio_id,endereco,numero,bairro)
                    VALUES($cpf,$nome,$sexo,$nasc,$cel,$email,$cep,$municipio,$endereco,$numero,$bairro)
                    """, parameters);
            else
                Repository.Execute("""
                    UPDATE clientes SET nome=$nome,sexo=$sexo,data_nasc=$nasc,celular=$cel,email=$email,
                    cep=$cep,municipio_id=$municipio,endereco=$endereco,numero=$numero,bairro=$bairro WHERE id=$id
                    """, parameters.Append(("$id", clientId)).ToArray());
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Falha ao salvar cidadão: {ex.Message}"); }
    }
}
