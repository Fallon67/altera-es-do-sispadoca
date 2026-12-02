using SisPadoca.Data;

namespace SisPadoca.UI;

public sealed class DistributionDialog : DialogBase
{
    private readonly ComboBox client = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox product = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown quantity = new() { DecimalPlaces = 3, Minimum = 0.001M, Maximum = 1000000, Value = 1, ThousandsSeparator = true };
    private readonly TextBox responsible = TextBox();
    private readonly TextBox note = TextBox();

    public DistributionDialog() : base("Registrar distribuição de alimentos", 650, 480)
    {
        AddField("Cidadão", client);
        AddField("Alimento", product);
        AddField("Quantidade", quantity);
        AddField("Responsável", responsible);
        AddField("Observação", note);
        SaveButton.Click += Save;
        Load += (_, _) => LoadLists();
    }

    private void LoadLists()
    {
        var clients = Repository.Query("SELECT id, nome || ' — CPF ' || cpf AS display FROM clientes ORDER BY nome");
        client.DisplayMember = "display";
        client.ValueMember = "id";
        client.DataSource = clients;
        var products = Repository.Query("SELECT id, descricao || ' (' || quantidade || ' ' || unidade || ')' AS display FROM produtos WHERE quantidade > 0 ORDER BY descricao");
        product.DisplayMember = "display";
        product.ValueMember = "id";
        product.DataSource = products;
    }

    private void Save(object? sender, EventArgs e)
    {
        if (client.SelectedValue == null || product.SelectedValue == null)
        {
            MessageBox.Show("Cadastre pelo menos um cidadão e um alimento com estoque antes de distribuir.");
            return;
        }
        using var connection = Database.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            using var check = connection.CreateCommand();
            check.Transaction = transaction;
            check.CommandText = "SELECT quantidade FROM produtos WHERE id=$id";
            check.Parameters.AddWithValue("$id", Convert.ToInt32(product.SelectedValue));
            var available = Convert.ToDecimal(check.ExecuteScalar() ?? 0);
            if (quantity.Value > available)
            {
                MessageBox.Show($"Estoque insuficiente. Disponível: {available}.");
                return;
            }
            using var update = connection.CreateCommand();
            update.Transaction = transaction;
            update.CommandText = "UPDATE produtos SET quantidade=quantidade-$q WHERE id=$id";
            update.Parameters.AddWithValue("$q", Convert.ToDouble(quantity.Value));
            update.Parameters.AddWithValue("$id", Convert.ToInt32(product.SelectedValue));
            update.ExecuteNonQuery();
            using var insert = connection.CreateCommand();
            insert.Transaction = transaction;
            insert.CommandText = """
                INSERT INTO distribuicoes(cliente_id,produto_id,quantidade,data_hora,responsavel,observacao)
                VALUES($cliente,$produto,$quantidade,$data,$responsavel,$observacao)
                """;
            insert.Parameters.AddWithValue("$cliente", Convert.ToInt32(client.SelectedValue));
            insert.Parameters.AddWithValue("$produto", Convert.ToInt32(product.SelectedValue));
            insert.Parameters.AddWithValue("$quantidade", Convert.ToDouble(quantity.Value));
            insert.Parameters.AddWithValue("$data", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            insert.Parameters.AddWithValue("$responsavel", responsible.Text.Trim());
            insert.Parameters.AddWithValue("$observacao", note.Text.Trim());
            insert.ExecuteNonQuery();
            transaction.Commit();
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            MessageBox.Show($"Falha ao registrar distribuição: {ex.Message}");
        }
    }
}
