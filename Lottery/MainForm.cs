using Lottery.Classes;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lottery
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }
        private List<PrizeClass> prizes = new List<PrizeClass>();
        private List<TicketClass> tickets = new List<TicketClass>();
        private List<LotteryClass> lotteries = new List<LotteryClass>();
        public T DeserializeXml<T>(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                return (T)serializer.Deserialize(fs);
            }
        }
        public T DeserializeJson<T>(string filePath)
        {
            string jsonString = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(jsonString);
        }
        public T DeserializeFile<T>(string filePath)
        {
            string extension = Path.GetExtension(filePath).ToLower();
            if (extension == ".xml")
            {
                return DeserializeXml<T>(filePath);
            }
            else if (extension == ".json")
            {
                return DeserializeJson<T>(filePath);
            }
            throw new Exception("Неподдерживаемый формат файла");
        }

        private void toolStripButtonLoad_Click(object sender, EventArgs e)
        {
            if (ElementTree.SelectedNode == null)
            {
                MessageBox.Show("Сначала выберите категорию в дереве!");
                return;
            }
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Data Files|*.xml;*.json";

            if (ofd.ShowDialog() == DialogResult.OK)
            {

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LotteryDatabase db = DeserializeFile<LotteryDatabase>(ofd.FileName);
                    if (db.prizes != null) prizes = db.prizes;
                    if (db.tickets != null) tickets = db.tickets;
                    if (db.lotteries != null) lotteries = db.lotteries;
                    string selectedCategory = ElementTree.SelectedNode.Text;
                    dataGrid.DataSource = null;
                    if (selectedCategory == "Призы")
                        dataGrid.DataSource = prizes;
                    else if (selectedCategory == "Билеты")
                        dataGrid.DataSource = tickets;
                    else if (selectedCategory == "Лотереи")
                        dataGrid.DataSource = lotteries;
                }
            }
        }

        private void ElementTree_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;
            string selected = e.Node.Text;
            dataGrid.DataSource = null;
            if (selected == "Призы") dataGrid.DataSource = prizes;
            else if (selected == "Билеты") dataGrid.DataSource = tickets;
            else if (selected == "Лотереи") dataGrid.DataSource = lotteries;
            if (dataGrid.Columns.Count > 0)
            {
                RenameColumns(selected);
            }
        }

        private void RenameColumns(string category)
        {

            if (category == "Призы" && dataGrid.Columns.Contains("id"))
            {
                dataGrid.Columns["id"].HeaderText = "ID";
                dataGrid.Columns["availibility"].HeaderText = "В наличии";
                dataGrid.Columns["prize_info"].HeaderText = "Приз";
            }
            else if (category == "Билеты" && dataGrid.Columns.Contains("id"))
            {
                dataGrid.Columns["id"].HeaderText = "Номер";
                dataGrid.Columns["price"].HeaderText = "Цена";
                dataGrid.Columns["benefit"].HeaderText = "Выигрыш";
                dataGrid.Columns["owner"].HeaderText = "Владелец";
                dataGrid.Columns["circulation"].HeaderText = "Тираж";
            }
            else if (category == "Лотереи" && dataGrid.Columns.Contains("id"))
            {
                dataGrid.Columns["id"].HeaderText = "ID";
                dataGrid.Columns["type"].HeaderText = "Тип";
                dataGrid.Columns["name"].HeaderText = "Название";
                dataGrid.Columns["date"].HeaderText = "Период";
                dataGrid.Columns["prize_fund"].HeaderText = "Фонд";
            }

        }
        private void dataGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.Value == null) return;
            if (e.Value is info prizeInfo)
            {
                e.Value = $"{prizeInfo.name} ({prizeInfo.rank})";
                e.FormattingApplied = true;
            }
            else if (e.Value is Owner owner)
            {
                e.Value = owner.name;
                e.FormattingApplied = true;
            }
            else if (e.Value is PrizeFund fund)
            {
                e.Value = $"{fund.total_fund} руб.";
                e.FormattingApplied = true;
            }
            else if (e.Value is Date d)
            {
                e.Value = $"{d.start} - {d.end}";
                e.FormattingApplied = true;
            }
            else if (e.Value is Circulation circ)
            {
                e.Value = $"№{circ.number} ({circ.lottery_name})";
                e.FormattingApplied = true;
            }
        }

        private void toolStripButtonShow_Click(object sender, EventArgs e)
        {
            if (dataGrid.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выделите строку в таблице!");
                return;
            }
            var selected = dataGrid.SelectedRows[0].DataBoundItem;
            string details = "";
            if (selected is PrizeClass p)
            {
                details = $"--- ДЕТАЛИ ПРИЗА ---\n" +
                          $"ID: {p.id}\n" +
                          $"Название: {p.prize_info.name}\n" +
                          $"Ранг: {p.prize_info.rank}\n" +
                          $"Количество: {p.availibility}";
            }
            else if (selected is TicketClass t)
            {
                details = $"--- ДЕТАЛИ БИЛЕТА ---\n" +
                          $"ID: {t.id}\n" +
                          $"Цена: {t.price} руб.\n" +
                          $"Владелец: {t.owner.name} (дата покупки: {t.owner.date})\n" +
                          $"Тираж: №{t.circulation.number} ({t.circulation.lottery_name})";
            }
            else if (selected is LotteryClass l)
            {
                details = $"--- ДЕТАЛИ ЛОТЕРЕИ ---\n" +
                          $"ID: {l.id}\n" +
                          $"Название: {l.name}\n" +
                          $"Тип: {l.type}\n" +
                          $"Сроки: {l.date.start} - {l.date.end}\n" +
                          $"Фонд: {l.prize_fund.total_fund} руб. ({l.prize_fund.tickets_amount} шт.)";
            }
            ShowForm frm = new ShowForm(details);
            frm.ShowDialog();
        }

        private void toolStripButtonClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        }
}
