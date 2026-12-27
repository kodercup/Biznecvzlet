using System;
using System.Data.SqlClient;

namespace Biznecvzlet
{
    public class CalculationService
    {
        private string connectionString = @"Data Source=LAPTOP-2VQTOTJJ\SQLEXPRESS;Initial Catalog=Company;Integrated Security=True;";

      
        public int CalculateRawMaterial(int productTypeId, int materialTypeId, int productQty, double param1, double param2)
        {
         
            if (productQty <= 0 || param1 <= 0 || param2 <= 0)
            {
                return -1;
            }

            double productCoeff = 0;
            double lossPercent = 0;

            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

               
                    string queryProd = "SELECT Coefficient FROM ProductTypes WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(queryProd, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", productTypeId);
                        object result = cmd.ExecuteScalar();
                        if (result == null) return -1; 
                        productCoeff = Convert.ToDouble(result);
                    }

                    string queryMat = "SELECT LossPercent FROM MaterialTypes WHERE Id = @Id";
                    using (SqlCommand cmd = new SqlCommand(queryMat, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", materialTypeId);
                        object result = cmd.ExecuteScalar();
                        if (result == null) return -1; 
                        lossPercent = Convert.ToDouble(result);
                    }
                }
                catch
                {
                    return -1;
                }
            }

       
            double rawPerUnit = param1 * param2 * productCoeff;
            double totalRaw = rawPerUnit * productQty;
            double totalWithLoss = totalRaw * (1 + (lossPercent / 100.0));

            return (int)Math.Ceiling(totalWithLoss);
        }
    }
}