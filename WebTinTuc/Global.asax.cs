using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.SessionState;
using System.IO; 

namespace DoAnBlog
{
    public class Global : System.Web.HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code chạy khi ứng dụng khởi động
            Application.Lock();

            // Kiểm tra file đếm, nếu chưa có thì tạo mới số 0
            if (!File.Exists(Server.MapPath("~/Dem.txt")))
            {
                File.WriteAllText(Server.MapPath("~/Dem.txt"), "0");
            }

            // Đọc số lượt truy cập từ file lên biến Application
            try
            {
                Application["SoLuotTruyCap"] = int.Parse(File.ReadAllText(Server.MapPath("~/Dem.txt")));
            }
            catch
            {
                Application["SoLuotTruyCap"] = 0;
            }

            Application.UnLock();
        }

        void Session_Start(object sender, EventArgs e)
        {
            // Code chạy khi có người dùng mới vào website
            Application.Lock();

            // 1. Tăng tổng lượt truy cập
            Application["SoLuotTruyCap"] = (int)Application["SoLuotTruyCap"] + 1;
            // Lưu lại vào file để không bị mất khi tắt server
            File.WriteAllText(Server.MapPath("~/Dem.txt"), Application["SoLuotTruyCap"].ToString());

            // 2. Tăng số người đang Online
            if (Application["SLOnline"] == null)
            {
                Application["SLOnline"] = 1;
            }
            else
            {
                Application["SLOnline"] = (int)Application["SLOnline"] + 1;
            }

            Application.UnLock();
        }

        void Session_End(object sender, EventArgs e)
        {
            // Code chạy khi người dùng thoát hoặc hết phiên làm việc
            Application.Lock();
            if (Application["SLOnline"] != null)
            {
                Application["SLOnline"] = (int)Application["SLOnline"] - 1;
            }
            Application.UnLock();
        }
    }
}