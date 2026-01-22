using System.Data;
using System.Data.SqlClient;

namespace OnlineNurseBooking.Models
{
    public class NurseBookingDB
    {
        SqlConnection con = new SqlConnection(@"server=DESKTOP-9Q3S85E\SQLEXPRESS;database=NURSEBOOKING;integrated security=true");
        public string insertUserDB(USERCLS clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Userreg_sp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@uid", clsobj.Userid);
                cmd.Parameters.AddWithValue("@uname", clsobj.Username);
                cmd.Parameters.AddWithValue("@uadd", clsobj.Useradd);
                cmd.Parameters.AddWithValue("@uphone", clsobj.Userphone);
                cmd.Parameters.AddWithValue("@uemail", clsobj.Useremail);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("INSERTED SUCCESSFULLY");


            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return ("INSERTED SUCCESSFULLY");
        }
        public string insertadminDB(Admincls clsobj)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("Admininsert_sp", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Admin_id", clsobj.Adminid);
                cmd.Parameters.AddWithValue("@Admin_name", clsobj.Adminname);
                cmd.Parameters.AddWithValue("@Admin_phone", clsobj.Adminphone);
                cmd.Parameters.AddWithValue("@Admin_email", clsobj.Adminemail);


                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                return ("INSERTED SUCCESSFULLY");


            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return ("INSERTED SUCCESSFULLY");
        }
    }
}
