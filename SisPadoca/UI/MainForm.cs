using System.Data;
using System.Drawing;
using SisPadoca.Data;
using SisPadoca.Services;

namespace SisPadoca.UI;

public sealed class MainForm : Form
{
    private readonly Color background = Color.FromArgb(19, 23, 29);
    private readonly Color panel = Color.FromArgb(31, 38, 47);
    private readonly Color red = Color.FromArgb(190, 45, 45);
    private readonly Color green = Color.FromArgb(107, 190, 130);
    private readonly TabControl tabs = new();
    private readonly DataGridView clientsGrid = Grid();
    private readonly DataGridView productsGrid = Grid();
    private readonly DataGridView distributionsGrid = Grid();
    private readonly Label status = new();

    public MainForm()
    {
        Text = "SISPADoca | Sistema de Gestão de Abastecimento";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 720);
        Size = new Size(1280, 820);
        BackColor = background;
        ForeColor = Color.Gainsboro;
        Font = new Font("Segoe UI", 10);
        BuildInterface();
        RefreshAll();
    }

    private void BuildInterface()
    {
        var header = new Panel { Dock = DockStyle.Top, Height = 100, BackColor = red, Padding = new Padding(24, 14, 20, 10) };
        var title = new Label { Text = "SISPADoca", Font = new Font("Segoe UI", 25, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(22, 10) };
        var subtitle = new Label { Text = "SISTEMA MUNICIPAL DE CADASTRO, ESTOQUE E DISTRIBUIÇÃO DE ALIMENTOS", Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.WhiteSmoke, AutoSize = true, Location = new Point(27, 58) };
        header.Controls.Add(title);
        header.Controls.Add(subtitle);
        tabs.Dock = DockStyle.Fill;
        tabs.Padding = new Point(16, 7);
        tabs.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        tabs.TabPages.Add(BuildDashboard());
        tabs.TabPages.Add(BuildClients());
        tabs.TabPages.Add(BuildProducts());
        tabs.TabPages.Add(BuildDistributions());
        status.Dock = DockStyle.Bottom;
        status.Height = 30;
        status.Padding = new Padding(12, 6, 0, 0);
        status.BackColor = panel;
        status.Text = $"Banco local: {Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SisPadoca", "sispadoca.db")}";
        Controls.Add(tabs);
        Controls.Add(status);
        Controls.Add(header);
    }

    private TabPage NewPage(string text)
    {
        var page = new TabPage(text) { BackColor = background, ForeColor = Color.Gainsboro, Padding = new Padding(14) };
        return page;
    }

    private TabPage BuildDashboard()
    {
        var page = NewPage("PAINEL");
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 3, Padding = new Padding(12) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        var heading = new Label { Text = "CENTRAL DE OPERAÇÕES", Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = green, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
        layout.Controls.Add(heading, 0, 0);
        layout.SetColumnSpan(heading, 2);
        var clients = MetricCard("CIDADÃOS CADASTRADOS", "0", "metricClients");
        var products = MetricCard("ITENS NO ESTOQUE", "0", "metricProducts");
        layout.Controls.Add(clients, 0, 1);
        layout.Controls.Add(products, 1, 1);
        var low = MetricCard("ESTOQUE ABAIXO DO MÍNIMO", "0", "metricLow");
        var delivered = MetricCard("DISTRIBUIÇÕES REGISTRADAS", "0", "metricDelivered");
        layout.Controls.Add(low, 0, 2);
        layout.Controls.Add(delivered, 1, 2);
        page.Controls.Add(layout);
        page.Tag = layout;
        return page;
    }

    private Panel MetricCard(string caption, string value, string name)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = panel, Margin = new Padding(8), Padding = new Padding(18), Name = name };
        card.Controls.Add(new Label { Text = caption, ForeColor = Color.Silver, Font = new Font("Segoe UI", 10, FontStyle.Bold), Dock = DockStyle.Top, Height = 28 });
        card.Controls.Add(new Label { Text = value, ForeColor = green, Font = new Font("Segoe UI", 27, FontStyle.Bold), Dock = DockStyle.Fill, Name = "value" });
        return card;
    }

    private TabPage BuildClients()
    {
        var page = NewPage("CIDADÃOS");
        var top = Toolbar("Novo cidadão", "Editar selecionado", "Excluir selecionado", "Atualizar");
        top.Controls[0].Click += (_, _) => EditClient();
        top.Controls[1].Click += (_, _) => EditClient(SelectedId(clientsGrid));
        top.Controls[2].Click += (_, _) => DeleteSelected(clientsGrid, "clientes", "cidadão");
        top.Controls[3].Click += (_, _) => LoadClients();
        clientsGrid.Dock = DockStyle.Fill;
        page.Controls.Add(clientsGrid);
        page.Controls.Add(top);
        return page;
    }

    private TabPage BuildProducts()
    {
        var page = NewPage("ALIMENTOS / ESTOQUE");
        var top = Toolbar("Novo alimento", "Editar selecionado", "Excluir selecionado", "Atualizar");
        top.Controls[0].Click += (_, _) => EditProduct();
        top.Controls[1].Click += (_, _) => EditProduct(SelectedId(productsGrid));
        top.Controls[2].Click += (_, _) => DeleteSelected(productsGrid, "produtos", "alimento");
        top.Controls[3].Click += (_, _) => LoadProducts();
        productsGrid.Dock = DockStyle.Fill;
        page.Controls.Add(productsGrid);
        page.Controls.Add(top);
        return page;
    }

    private TabPage BuildDistributions()
    {
        var page = NewPage("DISTRIBUIÇÃO");
        var top = Toolbar("Registrar distribuição", "Atualizar histórico");
        top.Controls[0].Click += (_, _) => RegisterDistribution();
        top.Controls[1].Click += (_, _) => LoadDistributions();
        distributionsGrid.Dock = DockStyle.Fill;
        page.Controls.Add(distributionsGrid);
        page.Controls.Add(top);
        return page;
    }

    private FlowLayoutPanel Toolbar(params string[] captions)
    {
        var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 58, BackColor = background, Padding = new Padding(0, 7, 0, 7), WrapContents = false };
        foreach (var caption in captions)
        {
            var button = new Button { Text = caption, AutoSize = true, Height = 38, FlatStyle = FlatStyle.Flat, BackColor = red, ForeColor = Color.White, Margin = new Padding(0, 0, 9, 0), Padding = new Padding(12, 3, 12, 3) };
            button.FlatAppearance.BorderSize = 0;
            bar.Controls.Add(button);
        }
        return bar;
    }

    private static DataGridView Grid()
    {
        return new DataGridView
        {
            ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(25, 30, 37), BorderStyle = BorderStyle.None,
            GridColor = Color.FromArgb(55, 63, 73), EnableHeadersVisualStyles = false,
            ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(55, 63, 73), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold) },
            DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(31, 38, 47), ForeColor = Color.Gainsboro, SelectionBackColor = Color.FromArgb(110, 45, 45), SelectionForeColor = Color.White },
            RowHeadersVisible = false, AutoGenerateColumns = true
        };
    }

    private void RefreshAll()
    {
        LoadClients();
        LoadProducts();
        LoadDistributions();
        UpdateMetrics();
    }

    private void LoadClients()
    {
        clientsGrid.DataSource = Repository.Query("""
            SELECT c.id AS ID, c.cpf AS CPF, c.nome AS Nome, c.celular AS Celular,
                   c.email AS Email, m.nome AS Município, e.sigla AS UF
            FROM clientes c
            LEFT JOIN municipios m ON m.id=c.municipio_id
            LEFT JOIN estados e ON e.id=m.estado_id
            ORDER BY c.nome
            """);
    }

    private void LoadProducts()
    {
        productsGrid.DataSource = Repository.Query("""
            SELECT id AS ID, codigo AS Código, descricao AS Alimento, categoria AS Categoria,
                   quantidade AS Estoque, unidade AS Unidade, estoque_minimo AS 'Estoque mínimo',
                   lote AS Lote, validade AS Validade
            FROM produtos ORDER BY descricao
            """);
    }

    private void LoadDistributions()
    {
        distributionsGrid.DataSource = Repository.Query("""
            SELECT d.id AS ID, d.data_hora AS Data, c.nome AS Cidadão, p.descricao AS Alimento,
                   d.quantidade AS Quantidade, p.unidade AS Unidade, d.responsavel AS Responsável,
                   d.observacao AS Observação
            FROM distribuicoes d
            JOIN clientes c ON c.id=d.cliente_id
            JOIN produtos p ON p.id=d.produto_id
            ORDER BY d.id DESC
            """);
    }

    private void UpdateMetrics()
    {
        var values = Repository.Query("""
            SELECT
              (SELECT COUNT(*) FROM clientes) AS clientes,
              (SELECT COUNT(*) FROM produtos WHERE quantidade > 0) AS produtos,
              (SELECT COUNT(*) FROM produtos WHERE quantidade <= estoque_minimo) AS baixo,
              (SELECT COUNT(*) FROM distribuicoes) AS distribuicoes
            """);
        if (values.Rows.Count == 0) return;
        var row = values.Rows[0];
        SetMetric("metricClients", row["clientes"].ToString()!);
        SetMetric("metricProducts", row["produtos"].ToString()!);
        SetMetric("metricLow", row["baixo"].ToString()!);
        SetMetric("metricDelivered", row["distribuicoes"].ToString()!);
    }

    private void SetMetric(string panelName, string value)
    {
        var card = tabs.TabPages[0].Controls.Find(panelName, true).FirstOrDefault();
        var label = card?.Controls.Find("value", true).FirstOrDefault() as Label;
        if (label != null) label.Text = value;
    }

    private static int? SelectedId(DataGridView grid)
    {
        if (grid.SelectedRows.Count == 0) return null;
        return Convert.ToInt32(grid.SelectedRows[0].Cells["ID"].Value);
    }

    private void DeleteSelected(DataGridView grid, string table, string item)
    {
        var id = SelectedId(grid);
        if (id == null) { MessageBox.Show($"Selecione um {item}."); return; }
        if (MessageBox.Show($"Excluir este {item}?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            Repository.Execute($"DELETE FROM {table} WHERE id=$id", ("$id", id.Value));
            RefreshAll();
        }
        catch (Exception ex) { MessageBox.Show($"Não foi possível excluir. O registro pode estar vinculado a uma distribuição.\n{ex.Message}"); }
    }

    private void EditClient(int? id = null)
    {
        using var dialog = new ClientDialog(id);
        if (dialog.ShowDialog(this) == DialogResult.OK) RefreshAll();
    }

    private void EditProduct(int? id = null)
    {
        using var dialog = new ProductDialog(id);
        if (dialog.ShowDialog(this) == DialogResult.OK) RefreshAll();
    }

    private void RegisterDistribution()
    {
        using var dialog = new DistributionDialog();
        if (dialog.ShowDialog(this) == DialogResult.OK) RefreshAll();
    }
}
