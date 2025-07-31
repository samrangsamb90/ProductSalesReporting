using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductSalesReportingTool.Dtos;

namespace ProductSalesReportingTool.DataAccess
{
    internal class SalesData
    {
        private readonly string _connectionString = "Server=.\\SQLEXPRESS;Database=ProductSale;User Id=sa;Password=bath2345;";

        public List<SaleDto> GetSalesByDateRange(DateTime startDate, DateTime endDate)
        {
            var sales = new List<SaleDto>();
            string query = @"
                SELECT
                    PRODUCTCODE,
                    PRODUCTNAME,
                    QUANTITY,
                    UNITPRICE,
                    (QUANTITY * UNITPRICE) AS TOTAL,
                    SALEDATE
                FROM PRODUCTSALES
                WHERE SALEDATE BETWEEN @STARTDATE AND @ENDDATE";

            try
            {
                using (var connection = new SqlConnection(_connectionString)) 
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@STARTDATE", startDate);
                        command.Parameters.AddWithValue("@ENDDATE", endDate); 

                        connection.Open();

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read()) 
                            {
                                var sale = new SaleDto
                                {
                                    ProductCode = reader["PRODUCTCODE"].ToString(), 
                                    ProductName = reader["PRODUCTNAME"].ToString(), 
                                    Quantity = Convert.ToInt32(reader["QUANTITY"]),
                                    UnitPrice = Convert.ToDecimal(reader["UNITPRICE"]), 
                                    Total = Convert.ToDecimal(reader["TOTAL"]),
                                    SaleDate = Convert.ToDateTime(reader["SALEDATE"])
                                };
                                sales.Add(sale);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                LogSqlError(ex.ToString());
                throw;
            }

            return sales;
        }

        private void LogSqlError(string erroeMessage)
        {
            try
            {
                string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
                if (!Directory.Exists(logDirectory))
                {
                    Directory.CreateDirectory(logDirectory);
                }
                string logFilePath = Path.Combine(logDirectory, "erors.txt");
                string logMessage = $"{DateTime.Now} : {erroeMessage} {Environment.NewLine}----------{Environment.NewLine}";
                File.AppendAllText(logFilePath, logMessage);
            }
            catch (SqlException )
            {
            }
        }
    }
}
