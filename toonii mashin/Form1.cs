#nullable disable
using System.Globalization;

namespace toonii_mashin
{
    public partial class Form1 : Form
    {
        private TextBox display;
        private Label lblExpr;
        private double acc = 0;
        private string op = "";
        private bool fresh = true;

        public Form1()
        {
            InitializeComponent();
            BuildUI();
        }

        private void Form1_Load(object sender, EventArgs e) { }

        private void BuildUI()
        {
            Text = "Тооны машин";
            ClientSize = new Size(380, 480);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            lblExpr = new Label
            {
                Left = 10,
                Top = 8,
                Width = 360,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 10)
            };
            display = new TextBox
            {
                Left = 10,
                Top = 32,
                Width = 360,
                Height = 50,
                ReadOnly = true,
                TextAlign = HorizontalAlignment.Right,
                Font = new Font("Segoe UI", 22),
                Text = "0"
            };

            var grid = new TableLayoutPanel
            {
                Left = 10,
                Top = 95,
                Width = 360,
                Height = 375,
                ColumnCount = 5,
                RowCount = 5
            };
            for (int i = 0; i < 5; i++)
            {
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
                grid.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
            }

            string[] labels =
            {
                "C", "⌫", "√x", "x²", "xʸ",
                "7", "8", "9", "÷", "sin",
                "4", "5", "6", "×", "cos",
                "1", "2", "3", "-", "tg",
                "0", ".", "=", "+", "ctg"
            };

            foreach (var t in labels)
            {
                var b = new Button
                {
                    Text = t,
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 13),
                    Margin = new Padding(3)
                };
                if (char.IsDigit(t[0]) || t == ".") b.BackColor = Color.White;
                else if (t == "=") b.BackColor = Color.LightGreen;
                else if (t == "C") b.BackColor = Color.LightCoral;
                else b.BackColor = Color.LightSteelBlue;
                b.Click += Btn_Click;
                grid.Controls.Add(b);
            }

            Controls.Add(lblExpr);
            Controls.Add(display);
            Controls.Add(grid);
        }

        private double Value() =>
            double.TryParse(display.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;

        private void Show(double v)
        {
            if (double.IsNaN(v) || double.IsInfinity(v))
            {
                display.Text = "Алдаа";
                return;
            }
            display.Text = Math.Round(v, 10).ToString(CultureInfo.InvariantCulture);
        }

        private bool IsError() => display.Text == "Алдаа";

        private void Calc()
        {
            double b = Value();
            double r = acc;
            switch (op)
            {
                case "+": r = acc + b; break;
                case "-": r = acc - b; break;
                case "×": r = acc * b; break;
                case "÷": r = b == 0 ? double.NaN : acc / b; break;
                case "xʸ": r = Math.Pow(acc, b); break;
                default: r = b; break;
            }
            Show(r);
            if (!IsError()) acc = r;
        }

        private void Btn_Click(object sender, EventArgs e)
        {
            string t = ((Button)sender).Text;

            if (IsError() && t != "C") return;

            if (char.IsDigit(t[0]))
            {
                if (fresh || display.Text == "0") display.Text = t;
                else display.Text += t;
                fresh = false;
                return;
            }

            switch (t)
            {
                case ".":
                    if (fresh) { display.Text = "0."; fresh = false; }
                    else if (!display.Text.Contains(".")) display.Text += ".";
                    break;

                case "C":
                    display.Text = "0"; lblExpr.Text = "";
                    acc = 0; op = ""; fresh = true;
                    break;

                case "⌫":
                    if (!fresh)
                    {
                        display.Text = display.Text.Length > 1
                            ? display.Text.Substring(0, display.Text.Length - 1) : "0";
                        if (display.Text == "-") display.Text = "0";
                    }
                    break;

                case "+":
                case "-":
                case "×":
                case "÷":
                case "xʸ":
                    if (op != "" && !fresh) Calc();
                    else acc = Value();
                    if (IsError()) { op = ""; fresh = true; break; }
                    op = t;
                    lblExpr.Text = display.Text + " " + t;
                    fresh = true;
                    break;

                case "=":
                    if (op != "")
                    {
                        lblExpr.Text = acc.ToString(CultureInfo.InvariantCulture) + " " + op + " " + display.Text + " =";
                        Calc();
                        op = ""; fresh = true;
                    }
                    break;

                case "x²":
                    lblExpr.Text = "sqr(" + display.Text + ")";
                    Show(Value() * Value()); fresh = true;
                    break;

                case "√x":
                    lblExpr.Text = "√(" + display.Text + ")";
                    Show(Value() < 0 ? double.NaN : Math.Sqrt(Value())); fresh = true;
                    break;

                case "sin":
                    lblExpr.Text = "sin(" + display.Text + "°)";
                    Show(Math.Sin(Value() * Math.PI / 180)); fresh = true;
                    break;

                case "cos":
                    lblExpr.Text = "cos(" + display.Text + "°)";
                    Show(Math.Cos(Value() * Math.PI / 180)); fresh = true;
                    break;

                case "tg":
                    {
                        lblExpr.Text = "tg(" + display.Text + "°)";
                        double rad = Value() * Math.PI / 180;
                        Show(Math.Abs(Math.Cos(rad)) < 1e-12 ? double.NaN : Math.Tan(rad));
                        fresh = true;
                        break;
                    }

                case "ctg":
                    {
                        lblExpr.Text = "ctg(" + display.Text + "°)";
                        double rad = Value() * Math.PI / 180;
                        Show(Math.Abs(Math.Sin(rad)) < 1e-12 ? double.NaN : Math.Cos(rad) / Math.Sin(rad));
                        fresh = true;
                        break;
                    }
            }
        }
    }
}