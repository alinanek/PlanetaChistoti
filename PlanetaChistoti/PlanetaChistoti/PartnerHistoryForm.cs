using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PlanetaChistoti
{
    public partial class PartnerHistoryForm : Form
    {
        private int partnerId;

        public PartnerHistoryForm(int partnerId)
        {
            InitializeComponent();
            this.partnerId = partnerId;
        }

        private void PartnerHistoryForm_Load(object sender, EventArgs e)
        {
            string connStr = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\PlanetaDatabase.mdf;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
                    SELECT 
                        z.ID_Заказа,
                        u.Наименование AS [Услуга],
                        dz.Количество,
                        dz.Цена_за_единицу,
                        (dz.Количество * dz.Цена_за_единицу) AS [Стоимость],
                        z.Дата_создания AS [Дата_оказания]
                    FROM Заказы z
                    INNER JOIN Детали_заказа dz ON z.ID_Заказа = dz.ID_Заказа
                    INNER JOIN Услуги u ON dz.ID_Услуги = u.ID_Услуги
                    WHERE z.ID_Партнера = @PartnerID
                    ORDER BY z.Дата_создания DESC;";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@partnerId", partnerId);
                    var adapter = new SqlDataAdapter(cmd);
                    var table = new DataTable();
                    adapter.Fill(table);
                    dgvHistory.DataSource = table;
                }
            }
        }
    }
}
