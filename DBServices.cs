using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoffeeManager
{
    internal class DBServices
    {
        // Connection String đúng với database bạn vừa tạo
        private readonly string connStr = @"Data Source=(local);Initial Catalog=QL_QUANCAFEAE;Integrated Security=True";

        private SqlConnection myConnection;

        public DBServices()
        {
            myConnection = new SqlConnection(connStr);
        }

        /// <summary>
        /// Lấy dữ liệu (SELECT)
        /// </summary>
        public DataTable GetData(string sql, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
                return dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi truy vấn dữ liệu:\n" + ex.Message,
                              "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Thực thi INSERT, UPDATE, DELETE
        /// </summary>
        public int RunQuery(string sql, SqlParameter[] parameters = null)
        {
            try
            {
                myConnection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thực thi lệnh:\n" + ex.Message,
                              "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            finally
            {
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
            }
        }

        /// <summary>
        /// KIỂM TRA ĐĂNG NHẬP (đã tách riêng)
        /// </summary>
        public DataTable CheckLogin(string tenDangNhap, string matKhau)
        {
            string sql = @"
                SELECT t.TenDangNhap, t.MatKhau, 
                       nv.MaNV, nv.HoTen, nv.ChucVu, nv.SDT
                FROM TaiKhoan t
                LEFT JOIN NhanVien nv ON t.TenDangNhap = nv.TenDangNhap
                WHERE t.TenDangNhap = @TenDangNhap 
                  AND t.MatKhau = @MatKhau";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TenDangNhap", SqlDbType.VarChar) { Value = tenDangNhap },
                new SqlParameter("@MatKhau", SqlDbType.VarChar) { Value = matKhau }
            };

            return GetData(sql, parameters);
        }

        /// <summary>
        /// Lấy một giá trị duy nhất (ví dụ: COUNT, SUM, MAX...)
        /// </summary>
        public object GetScalar(string sql, SqlParameter[] parameters = null)
        {
            try
            {
                myConnection.Open();
                using (SqlCommand cmd = new SqlCommand(sql, myConnection))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    return cmd.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi GetScalar:\n" + ex.Message);
                return null;
            }
            finally
            {
                if (myConnection.State == ConnectionState.Open)
                    myConnection.Close();
            }
        }
    }
}