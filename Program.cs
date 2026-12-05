using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace Lab8_WinForms_Delivery
{
    // ==========================================
    // ВЛАСНЕ ВИКЛЮЧЕННЯ
    // ==========================================
    public class ПомилкаДанихДоставки : Exception
    {
        public ПомилкаДанихДоставки(string message) : base(message) { }
    }

    // ==========================================
    // КЛАС "ДОСТАВКА"
    // ==========================================
    public class ЗаписДоставки
    {
        private string номерПосилки;
        private string одержувач;
        private double вагаКг;
        private decimal цінаГрн;
        private bool експрес;

        public string НомерПосилки
        {
            get => номерПосилки;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ПомилкаДанихДоставки("Номер посилки не може бути порожнім.");
                номерПосилки = value.Trim();
            }
        }

        public string Одержувач
        {
            get => одержувач;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ПомилкаДанихДоставки("Прізвище одержувача не може бути порожнім.");
                одержувач = value.Trim();
            }
        }

        public double ВагаКг
        {
            get => вагаКг;
            set
            {
                if (value <= 0)
                    throw new ПомилкаДанихДоставки("Вага посилки має бути більшою за 0.");
                вагаКг = value;
            }
        }

        public decimal ЦінаГрн
        {
            get => цінаГрн;
            set
            {
                if (value < 0)
                    throw new ПомилкаДанихДоставки("Вартість доставки не може бути від'ємною.");
                цінаГрн = value;
            }
        }

        public bool Експрес
        {
            get => експрес;
            set => експрес = value;
        }

        public ЗаписДоставки()
        {
            НомерПосилки = "TN-0000";
            Одержувач = "Невідомо";
            ВагаКг = 1.0;
            ЦінаГрн = 100.0m;
            Експрес = false;
        }

        public ЗаписДоставки(string номерПосилки, string одержувач, double вагаКг, decimal цінаГрн, bool експрес)
        {
            НомерПосилки = номерПосилки;
            Одержувач = одержувач;
            ВагаКг = вагаКг;
            ЦінаГрн = цінаГрн;
            Експрес = експрес;
        }

        public string ToFileString()
        {
            return $"{НомерПосилки};{Одержувач};{ВагаКг};{ЦінаГрн};{Експрес}";
        }

        public static ЗаписДоставки FromFileString(string line)
        {
            if (string.IsNullOrWhiteSpace(line)) return null;
            string[] parts = line.Split(';');
            if (parts.Length < 5) return null;

            return new ЗаписДоставки(
                parts[0],
                parts[1],
                double.Parse(parts[2]),
                decimal.Parse(parts[3]),
                bool.Parse(parts[4])
            );
        }
    }

    // ==========================================
    // МЕНЕДЖЕР КОЛЕКЦІЇ (Робота з файлом)
    // ==========================================
    public class МенеджерДоставки
    {
        private readonly string filePath = "delivery_db.txt";

        public void EnsureFileExists()
        {
            bool needWrite = true;
            if (File.Exists(filePath))
            {
                string[] existingLines = File.ReadAllLines(filePath, Encoding.UTF8);
                if (existingLines.Length >= 6) needWrite = false;
            }

            if (needWrite)
            {
                using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    sw.WriteLine("TN-1001;Шевченко Т.;2,5;150,00;False");
                    sw.WriteLine("TN-1002;Коваленко О.;0,8;90,50;True");
                    sw.WriteLine("TN-1003;Петренко А.;5,0;300,00;False");
                    sw.WriteLine("TN-1004;Мельник І.;1,2;110,00;True");
                    sw.WriteLine("TN-1005;Бондар С.;3,4;220,00;False");
                    sw.WriteLine("TN-1006;Гриценко Н.;0,5;75,00;True");
                }
            }
        }

        public List<ЗаписДоставки> Load()
        {
            EnsureFileExists();
            List<ЗаписДоставки> list = new List<ЗаписДоставки>();
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            foreach (string line in lines)
            {
                ЗаписДоставки rec = ЗаписДоставки.FromFileString(line);
                if (rec != null) list.Add(rec);
            }
            return list;
        }

        public void Save(List<ЗаписДоставки> list)
        {
            using (StreamWriter sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var r in list)
                {
                    sw.WriteLine(r.ToFileString());
                }
            }
        }
    }

    // ==========================================
    // ДОДАТКОВЕ ВІКНО ДЛЯ ВВЕДЕННЯ/РЕДАГУВАННЯ ЗАПИСУ
    // ==========================================
    public class ФормаЗапису : Form
    {
        private TextBox txtTracking;
        private TextBox txtRecipient;
        private TextBox txtWeight;
        private TextBox txtPrice;
        private CheckBox chkExpress;
        private Button btnOk;
        private Button btnCancel;

        public ЗаписДоставки Запис { get; private set; }

        public ФормаЗапису(ЗаписДоставки existing = null)
        {
            Text = existing == null ? "Додати посилку" : "Редагувати посилку";
            Width = 360;
            Height = 290;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;

            BackColor = Color.FromArgb(232, 221, 209);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            Color textColor = Color.FromArgb(78, 52, 46);
            Color inputBg = Color.FromArgb(252, 248, 243);

            Label lbl1 = new Label() { Text = "Номер посилки:", Left = 20, Top = 20, Width = 120, ForeColor = textColor };
            txtTracking = new TextBox() { Left = 150, Top = 20, Width = 170, BackColor = inputBg, ForeColor = textColor };

            Label lbl2 = new Label() { Text = "Одержувач:", Left = 20, Top = 60, Width = 120, ForeColor = textColor };
            txtRecipient = new TextBox() { Left = 150, Top = 60, Width = 170, BackColor = inputBg, ForeColor = textColor };

            Label lbl3 = new Label() { Text = "Вага (кг):", Left = 20, Top = 100, Width = 120, ForeColor = textColor };
            txtWeight = new TextBox() { Left = 150, Top = 100, Width = 170, BackColor = inputBg, ForeColor = textColor };

            Label lbl4 = new Label() { Text = "Ціна (грн):", Left = 20, Top = 140, Width = 120, ForeColor = textColor };
            txtPrice = new TextBox() { Left = 150, Top = 140, Width = 170, BackColor = inputBg, ForeColor = textColor };

            chkExpress = new CheckBox() { Text = "Експрес-доставка", Left = 150, Top = 180, Width = 170, ForeColor = textColor, BackColor = Color.FromArgb(232, 221, 209) };

            btnOk = new Button()
            {
                Text = "Зберегти",
                Left = 90,
                Top = 215,
                Width = 110,
                Height = 32,
                BackColor = Color.FromArgb(111, 78, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.FlatAppearance.BorderSize = 0;

            btnCancel = new Button()
            {
                Text = "Скасувати",
                Left = 210,
                Top = 215,
                Width = 110,
                Height = 32,
                BackColor = Color.FromArgb(195, 178, 163),
                ForeColor = Color.FromArgb(78, 52, 46),
                FlatStyle = FlatStyle.Flat
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.DialogResult = DialogResult.Cancel;

            if (existing != null)
            {
                txtTracking.Text = existing.НомерПосилки;
                txtRecipient.Text = existing.Одержувач;
                txtWeight.Text = existing.ВагаКг.ToString();
                txtPrice.Text = existing.ЦінаГрн.ToString();
                chkExpress.Checked = existing.Експрес;
            }

            btnOk.Click += (s, e) =>
            {
                try
                {
                    Запис = new ЗаписДоставки(
                        txtTracking.Text,
                        txtRecipient.Text,
                        double.Parse(txtWeight.Text),
                        decimal.Parse(txtPrice.Text),
                        chkExpress.Checked
                    );
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка в даних: " + ex.Message, "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            Controls.AddRange(new Control[] { lbl1, txtTracking, lbl2, txtRecipient, lbl3, txtWeight, lbl4, txtPrice, chkExpress, btnOk, btnCancel });
        }
    }

    // ==========================================
    // ГОЛОВНА ФОРМА ДОДАТКУ (Form1)
    // ==========================================
    public partial class Form1 : Form
    {
        private DataGridView dataGridView;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private ComboBox cmbSort;
        private Button btnSort;
        private Button btnRefresh;

        private МенеджерДоставки менеджер = new МенеджерДоставки();
        private List<ЗаписДоставки> доставки = new List<ЗаписДоставки>();

        public Form1()
        {
            InitializeComponentCustom();
            менеджер.EnsureFileExists();
            LoadData();
        }

        private void InitializeComponentCustom()
        {
            Text = "Old post office. Архів";
            Width = 760;
            Height = 450;
            StartPosition = FormStartPosition.CenterScreen;

            BackColor = Color.FromArgb(232, 221, 209);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);

            Color textDark = Color.FromArgb(78, 52, 46);
            Color coffeePrimary = Color.FromArgb(111, 78, 55);

            // Таблиця
            dataGridView = new DataGridView()
            {
                Left = 20,
                Top = 20,
                Width = 530,
                Height = 365,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.FromArgb(222, 209, 196),
                GridColor = Color.FromArgb(205, 190, 175),
                BorderStyle = BorderStyle.Fixed3D,
                RowHeadersVisible = false
            };

            // Дизайн шапки таблиці
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = coffeePrimary;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = coffeePrimary;
            dataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridView.EnableHeadersVisualStyles = false;

            // Рядки таблиці та кавове виділення
            dataGridView.RowsDefaultCellStyle.BackColor = Color.FromArgb(252, 248, 243);
            dataGridView.RowsDefaultCellStyle.ForeColor = textDark;
            dataGridView.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(141, 94, 69);
            dataGridView.RowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(255, 243, 230);

            dataGridView.CellPainting += (s, e) =>
            {
                if (e.ColumnIndex == 4 && e.RowIndex >= 0)
                {
                    e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.ContentForeground);

                    bool isSelected = (e.State & DataGridViewElementStates.Selected) == DataGridViewElementStates.Selected;
                    Color cellBg = isSelected ? Color.FromArgb(141, 94, 69) : Color.FromArgb(252, 248, 243);
                    using (var bgBrush = new SolidBrush(cellBg))
                    {
                        e.Graphics.FillRectangle(bgBrush, e.CellBounds);
                    }

                    bool isChecked = false;
                    if (e.Value != null && bool.TryParse(e.Value.ToString(), out bool val))
                    {
                        isChecked = val;
                    }

                    var boxRect = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - 16) / 2, e.CellBounds.Y + (e.CellBounds.Height - 16) / 2, 16, 16);
                    using (var boxBrush = new SolidBrush(isSelected ? Color.FromArgb(240, 225, 210) : Color.FromArgb(255, 255, 255)))
                    {
                        e.Graphics.FillRectangle(boxBrush, boxRect);
                    }
                    using (var pen = new Pen(isSelected ? Color.FromArgb(255, 243, 230) : Color.FromArgb(111, 78, 55), 2))
                    {
                        e.Graphics.DrawRectangle(pen, boxRect);
                    }

                    if (isChecked)
                    {
                        using (var checkPen = new Pen(isSelected ? Color.FromArgb(255, 243, 230) : Color.FromArgb(111, 78, 55), 2))
                        {
                            e.Graphics.DrawLine(checkPen, boxRect.X + 3, boxRect.Y + 8, boxRect.X + 7, boxRect.Y + 12);
                            e.Graphics.DrawLine(checkPen, boxRect.X + 7, boxRect.Y + 12, boxRect.X + 13, boxRect.Y + 4);
                        }
                    }

                    e.Handled = true;
                }
            };

            Button CreateCoffeeButton(string text, int top)
            {
                var btn = new Button()
                {
                    Text = text,
                    Left = 570,
                    Top = top,
                    Width = 145,
                    Height = 36,
                    BackColor = coffeePrimary,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
                };
                btn.FlatAppearance.BorderSize = 0;
                return btn;
            }

            btnAdd = CreateCoffeeButton("Додати", 20);
            btnEdit = CreateCoffeeButton("Редагувати", 68);
            btnDelete = CreateCoffeeButton("Видалити", 116);

            Label lblSort = new Label() { Text = "Сортування за:", Left = 570, Top = 175, Width = 145, ForeColor = textDark, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };

            cmbSort = new ComboBox()
            {
                Left = 570,
                Top = 200,
                Width = 145,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(252, 248, 243),
                ForeColor = textDark
            };
            cmbSort.Items.AddRange(new string[] { "За вартістю", "За вагою", "За одержувачем" });
            cmbSort.SelectedIndex = 0;

            btnSort = CreateCoffeeButton("Сортувати", 238);
            btnRefresh = CreateCoffeeButton("Оновити список", 286);
            btnRefresh.BackColor = Color.FromArgb(141, 110, 99);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSort.Click += BtnSort_Click;
            btnRefresh.Click += (s, e) => LoadData();

            Controls.AddRange(new Control[] { dataGridView, btnAdd, btnEdit, btnDelete, lblSort, cmbSort, btnSort, btnRefresh });
        }

        private void LoadData()
        {
            доставки = менеджер.Load();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dataGridView.DataSource = null;
            dataGridView.DataSource = доставки;

            if (dataGridView.Columns.Count >= 5)
            {
                dataGridView.Columns["НомерПосилки"].HeaderText = "Номер";
                dataGridView.Columns["Одержувач"].HeaderText = "Одержувач";
                dataGridView.Columns["ВагаКг"].HeaderText = "Вага (кг)";
                dataGridView.Columns["ЦінаГрн"].HeaderText = "Ціна (грн)";
                dataGridView.Columns["Експрес"].HeaderText = "Експрес";
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new ФормаЗапису())
            {
                if (form.ShowDialog() == DialogResult.OK && form.Запис != null)
                {
                    доставки.Add(form.Запис);
                    менеджер.Save(доставки);
                    RefreshGrid();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int index = dataGridView.SelectedRows[0].Index;
                var selectedRec = доставки[index];

                using (var form = new ФормаЗапису(selectedRec))
                {
                    if (form.ShowDialog() == DialogResult.OK && form.Запис != null)
                    {
                        доставки[index] = form.Запис;
                        менеджер.Save(доставки);
                        RefreshGrid();
                    }
                }
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть рядок для редагування.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count > 0)
            {
                int index = dataGridView.SelectedRows[0].Index;
                доставки.RemoveAt(index);
                менеджер.Save(доставки);
                RefreshGrid();
            }
            else
            {
                MessageBox.Show("Будь ласка, виберіть рядок для видалення.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnSort_Click(object sender, EventArgs e)
        {
            int sortIndex = cmbSort.SelectedIndex;
            if (sortIndex == 0)
                доставки.Sort((x, y) => x.ЦінаГрн.CompareTo(y.ЦінаГрн));
            else if (sortIndex == 1)
                доставки.Sort((x, y) => x.ВагаКг.CompareTo(y.ВагаКг));
            else if (sortIndex == 2)
                доставки.Sort((x, y) => string.Compare(x.Одержувач, y.Одержувач));

            RefreshGrid();
        }
    }

    // ==========================================
    // ГОЛОВНА ТОЧКА ВХОДУ (МЕТОД MAIN)
    // ==========================================
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}