using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CRUD_MVC.Models
{
	public class Books
	{
        public int ID { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public int Prise { get; set; }

    }
}