
using Adodataadapter.Models;
using Microsoft.AspNetCore.Mvc;
            using Microsoft.Data.SqlClient;
            using System.Data;
namespace Adodataadapter.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public ItemController(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        [HttpGet]
        public IActionResult GetItems()
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            List<object> items = new List<object>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, Price FROM products";

                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {

                    adapter.SelectCommand = new SqlCommand(query, connection);
                    DataSet dataSet = new DataSet();
                    adapter.Fill(dataSet, "dataTable");


                    DataTable table = dataSet.Tables["dataTable"];
               
                    foreach (DataRow row in table.Rows)
                    {
                        items.Add(new
                        {
                            Id = Convert.ToInt32(row["Id"]),
                            Name = row["Name"].ToString(),
                            Price = Convert.ToDecimal(row["Price"])
                        });
                    }
                }



                return Ok(items);
            }

        }
        [HttpPut("{id}")]
        public IActionResult updateItem(int id,string name,decimal price)
        {
            string connection = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection con = new SqlConnection(connection))
            {
                string q= "SELECT Id, Name, Price FROM products";
                using (SqlDataAdapter ok = new SqlDataAdapter(q,con))
                {
                    SqlCommandBuilder builder = new SqlCommandBuilder(ok);
                    DataSet dset = new DataSet();
                    ok.Fill(dset, "products");
                    DataTable tables = dset.Tables["products"];
                    DataRow row = tables.AsEnumerable().FirstOrDefault(r => r.Field<int>("id") == id);
                    if (row == null)
                        return NotFound("Product not found");
                    row["name"] = name;
                    row["price"] = price;
                    ok.Update(dset, "products");

                }
            }
            return Ok("Products added successfullly");
        }
        [HttpPost]
        public IActionResult Additem(int id, string name, decimal price)
        {
            string con = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection contin=new SqlConnection(con))
            {
                string query = "SELECT Id, Name, Price FROM products";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query,con))
            {
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "products");
                    DataTable dt = ds.Tables["products"];
                    DataRow newRow = dt.NewRow();
                    newRow["Id"] =id;
                    newRow["Name"] = name;
                    newRow["Price"] = price;

                    dt.Rows.Add(newRow);
                    adapter.Update(ds, "products");
                }
            }
            return Ok("New product inserted successfully");
        }

        private DataTable getDataTable()
        {

            DataTable table = new DataTable();
            string connectionString = _configuration.GetConnectionString("DefaultConnection");
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, Price FROM products";
                using (SqlDataAdapter adapter = new SqlDataAdapter())
                {
                    adapter.SelectCommand = new SqlCommand(query, connection);
                    DataSet dataSet = new DataSet();
                    adapter.Fill(dataSet, "dataTable");
                    DataTable nt = new DataTable();
                    adapter.Fill(nt);
            return nt;
                }
            }
        }
        [HttpGet("filter")]
        public IActionResult FilterItems(string name)
        {
            DataTable table = getDataTable();

            DataView vw = new DataView(table);
            vw.RowFilter = $"Name LIKE '%{name.Replace("'", "''")}%'"; // safety
            vw.Sort = "Name ASC";

            List<ItemModel> items = new List<ItemModel>();

            foreach (DataRow row in vw.ToTable().Rows)
            {
                items.Add(new ItemModel
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Name = row["Name"].ToString(),
                    Price = Convert.ToDecimal(row["Price"])
                });
            }

            return Ok(items);
        }

    }
}

