using Microsoft.AspNetCore.Mvc;
using ProjectLibrary.IRepository;

namespace ReadersBookBank.Controllers
{
    public class BookController : Controller
    {
        public readonly IRepository _repo;
        public BookController(IRepository repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> ViewAllBooks()
        {
            var res= await _repo.ViewAllBooks();
            return View(res);  
        }
        [HttpGet]
        public async Task<IActionResult> AddBook()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBook(ReadersBookBank.Models.Book book)
        {
            var res = new ProjectLibrary.Models.BookDetail{
                BookName = book.BookName,
                    Genre = book.Genre,
                    AvailabilityStatus = book.AvailabilityStatus
            };
            await _repo.AddBook(res);
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> RemoveBook(int Id)
        {
            var res = await _repo.ViewBookById(Id);
            return View(res);
        }
        [HttpPost, ActionName("RemoveBook")]
        public async Task<IActionResult> RemoveBookConfirm(int Id)
        {
            await _repo.RemoveBook(Id);
            return RedirectToAction("ViewAllBooks");
        }
    }
}
