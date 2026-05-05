using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Cloud.Models
{
    public class Business
    {
        public string id { get; set; } // מספר עוסק מורשה
        public string BusinessName { get; set; } // שם מלא של העסק
        public Product[] Products { get; set; } // מערך מוצרים למכירה בעסק
        public Branch[] Branches { get; set; } // מערך סניפים של אותו העסק

        public static List<Business> ConvertStringIntoListOfBusiness(string BusinessAsStr)
        {
            if (string.IsNullOrEmpty(BusinessAsStr)) return new List<Business>();
            return System.Text.Json.JsonSerializer.Deserialize<List<Business>>(BusinessAsStr);
        }
    }

    public class Product
    {
        public int ProductId { get; set; } // מזהה ייחודי למוצר
        public string ProductName { get; set; } // שם המוצר
        public int Price { get; set; } // מחיר המוצר
    }

    public class Branch
    {
        public int BranchId { get; set; } // מזהה ייחודי לסניף
        public string BranchAddress { get; set; } // כתובת הסניף
        public string PhoneNumber { get; set; } // מספר טלפון של הסניף
    }
}
