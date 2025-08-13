using CRUD_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CRUD_MVC.Controllers
{
    public class BookController : Controller
    {
        // GET: Book
        public ActionResult Index()
        {
           Book book = new Book 
            {
                ID = 1,
                BookName = "Hello world",
                AuthorName = "ABC",
                Prise = 100,
            };

            return View(new List<Book> {book});
        }
    }
}