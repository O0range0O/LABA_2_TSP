using System;
using System.Windows.Forms;

namespace lab2_tsp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            SetupToolTips();
        }

        private void SetupToolTips()
        {
            ToolTip tt = new ToolTip();
            tt.AutoPopDelay = 5000;
            tt.InitialDelay = 500;
            tt.ShowAlways = true;

         
            tt.SetToolTip(txtT, "Общее число периодов модели");
            tt.SetToolTip(txtK, "Момент исполнения фьючерса и опциона");
            tt.SetToolTip(txtT_forward, "Момент исполнения форварда");
            tt.SetToolTip(txtPercent, "Начальная процентная ставка r0");
            tt.SetToolTip(txtE, "Цена исполнения опциона (в процентах)");

           
            if (labelForwardTitle != null) tt.SetToolTip(labelForwardTitle, "Обязательный к исполнению договор купли-продажи актива в будущем по цене, зафиксированной сегодня. Формула: ZCB(10) / (ZCB(t)/100)");
            if (labelFutureTitle != null) tt.SetToolTip(labelFutureTitle, "биржевой договор, обязывающий купить или продать базовый актив (товар, валюту, акции) в будущем по цене, зафиксированной сегодня");
            if (labelOptionTitle != null) tt.SetToolTip(labelOptionTitle, "Дериватив, дающий его держателю право продать его по фиксированной цене E");
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                
                int n = int.Parse(txtT.Text);
                int k = int.Parse(txtK.Text);
                int t = int.Parse(txtT_forward.Text);
                double r0 = double.Parse(txtPercent.Text) / 100.0;
                double strike = double.Parse(txtE.Text) / 100.0; 

                double sigma = 0.1;
                double faceValue = 100.0;

                
                double dt = 1.0;
                double u = Math.Exp(sigma * Math.Sqrt(dt));
                double d = 1.0 / u;
                double p = (Math.Exp(r0 * dt) - d) / (u - d);
                double q = 1.0 - p;

                
                double[,] rateTree = new double[n + 1, n + 1];
                for (int i = 0; i <= n; i++)
                {
                    for (int j = 0; j <= i; j++)
                    {
                        rateTree[i, j] = r0 * Math.Pow(u, i - j) * Math.Pow(d, j);
                    }
                }
                
                Func<int, double[,]> buildZcbTree = (maturity) => {
                    double[,] tree = new double[maturity + 1, maturity + 1];
                    for (int j = 0; j <= maturity; j++) tree[maturity, j] = faceValue;
                    for (int i = maturity - 1; i >= 0; i--)
                        for (int j = 0; j <= i; j++)
                            tree[i, j] = (p * tree[i + 1, j] + q * tree[i + 1, j + 1]) / (1 + rateTree[i, j]);
                    return tree;
                };

                double[,] zcb10 = buildZcbTree(n);
                double[,] zcbT = buildZcbTree(t);

                
                double forward = zcb10[0, 0] / (zcbT[0, 0] / 100.0);

             
                double[,] futureTree = new double[k + 1, k + 1];
                for (int j = 0; j <= k; j++) futureTree[k, j] = zcb10[k, j];
                for (int i = k - 1; i >= 0; i--)
                    for (int j = 0; j <= i; j++)
                        futureTree[i, j] = (p * futureTree[i + 1, j] + q * futureTree[i + 1, j + 1]);

                double future = futureTree[0, 0];

               
                double[,] optionTree = new double[k + 1, k + 1];
                double strikeVal = strike * 100; 
                for (int j = 0; j <= k; j++)
                    optionTree[k, j] = Math.Max(futureTree[k, j] - strikeVal, 0);

                for (int i = k - 1; i >= 0; i--)
                {
                    for (int j = 0; j <= i; j++)
                    {
                        
                        double hold = (p * optionTree[i + 1, j] + q * optionTree[i + 1, j + 1]) / (1 + rateTree[i, j]);
                        double exercise = Math.Max(futureTree[i, j] - strikeVal, 0);
                        optionTree[i, j] = Math.Max(hold, exercise);
                    }
                }

                lblForward.Text = forward.ToString("F4") + "%";
                lblFuture.Text = future.ToString("F4") + "%";
                lblOptionCall.Text = optionTree[0, 0].ToString("F4") + "%";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls) if (c is TextBox) ((TextBox)c).Clear();
            lblForward.Text = lblFuture.Text = lblOptionCall.Text = "0,0000%";
        }
    }
}

