using SisPadoca.Data;

namespace SisPadoca.UI;

public sealed class ProductDialog : DialogBase
{
    private readonly int? productId;
    private readonly TextBox code = TextBox();
    private readonly TextBox description = TextBox();
    private readonly ComboBox category = new() { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly ComboBox unit = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox batch = TextBox();
    private readonly DateTimePicker expiry = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true };
    private readonly NumericUpDown quantity = new() { DecimalPlaces = 3, Maximum = 100000000, Minimum = 0, ThousandsSeparator = true };
    private readonly NumericUpDown minimum = new() { DecimalPlaces = 3, Maximum = 100000000, Minimum = 0, ThousandsSeparator = true };

    public ProductDialog(int? id) : base(id == null ? "Cadastrar alimento" : "Editar alimento", 620, 610)
    {
        productId = id;
        category.Items.AddRange(new object[] { "Grãos", "Hortifruti", "Laticínios", "Proteínas", "Padaria", "Enlatados", "Outros" });
        unit.Items.AddRange(new object[] { "un", "kg", "g", "L", "ml", "pacote", "caixa" });
        unit.SelectedIndex = 0;
        AddField("Código", code);
        AddField("Descrição", description);
        AddField("Categoria", category);
        AddField("Unidade", unit);
        AddField("Lote", batch);
        AddField("Validade", expiry);
        AddField("Quantidade", quantity);
        AddField("Estoque mínimo", minimum);
        SaveButton.Click += Save;
        Load += (_, _) => LoadProduct();
    }

    private void LoadProduct()
    {
        if (productId == null) return;
        var dt = Repository.Query("SELECT * FROM produtos WHERE id=$id", ("$id", productId));
        if (dt.Rows.Count == 0) return;
        var r = dt.Rows[0];
        code.Text = r["codigo"].ToString();
        code.Enabled = false;
        description.Text = r["descricao"].ToString();
        category.Text = r["categoria"].ToString();
        unit.Text = r["unidade"].ToString();
        batch.Text = r["lote"].ToString();
        if (DateTime.TryParse(r["validade"].ToString(), out var date)) { expiry.Value = date; expiry.Checked = true; }
        quantity.Value = Math.Min(quantity.Maximum, Convert.ToDecimal(r["quantidade"]));
        minimum.Value = Math.Min(minimum.Maximum, Convert.ToDecimal(r["estoque_minimo"]));
    }

    private void Save(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(code.Text) || string.IsNullOrWhiteSpace(description.Text))
        {
            MessageBox.Show("Informe o código e a descrição do alimento.");
            return;
        }
        try
        {
            var p = new (string, object?)[]
            {
                ("$codigo", code.Text.Trim()), ("$descricao", description.Text.Trim()),
                ("$categoria", category.Text.Trim()), ("$unidade", unit.Text),
                ("$lote", batch.Text.Trim()), ("$validade", expiry.Checked ? expiry.Value.ToString("yyyy-MM-dd") : null),
                ("$quantidade", Convert.ToDouble(quantity.Value)), ("$minimo", Convert.ToDouble(minimum.Value))
            };
            if (productId == null)
                Repository.Execute("""
                    INSERT INTO produtos(codigo,descricao,categoria,unidade,lote,validade,quantidade,estoque_minimo)
                    VALUES($codigo,$descricao,$categoria,$unidade,$lote,$validade,$quantidade,$minimo)
                    """, p);
            else
                Repository.Execute("""
                    UPDATE produtos SET descricao=$descricao,categoria=$categoria,unidade=$unidade,lote=$lote,
                    validade=$validade,quantidade=$quantidade,estoque_minimo=$minimo WHERE id=$id
                    """, p.Append(("$id", productId)).ToArray());
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) { MessageBox.Show($"Falha ao salvar alimento: {ex.Message}"); }
    }
}
