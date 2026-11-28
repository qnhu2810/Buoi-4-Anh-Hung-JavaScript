using System.Text;
using _31241026992_HaQuynhNhu.Extension;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _31241026992_HaQuynhNhu.Data;
using _31241026992_HaQuynhNhu.Models;

namespace _31241026992_HaQuynhNhu.Controllers
{
    public class MoviesController : Controller
    {
        public ActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon();
            var item = hoaDon.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == maMovies);

            if (item != null)
            {
                hoaDon.ChiTietHoaDons.Remove(item);
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price);
            HttpContext.Session.Set("HoaDon", hoaDon);
            return View("AddToCart", hoaDon);
        }

        public ActionResult AddToCart(int id) { var movie = _context.Movies.FirstOrDefault(x => x.ID == id); if (movie == null) return RedirectToAction(nameof(Index)); var order = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon(); var item = order.ChiTietHoaDons.FirstOrDefault(x => x.MaMovie == id); if (item == null) { order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = id, MovieObj = movie, SoLuong = 1 }); } else { item.SoLuong++; } order.TongTien = order.ChiTietHoaDons.Sum(x => x.SoLuong * x.MovieObj.Price); HttpContext.Session.Set("HoaDon", order); return View(order); }

        private readonly ApplicationDbContext _context;
private readonly IWebHostEnvironment _env;
private readonly IConfiguration _config;

public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, IConfiguration config)
{
    _context = context;
    _env = env;
    _config = config;
}
        // Lưu tệp ảnh vào wwwroot/images và trả về đường dẫn để lưu trong CSDL.
        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0) return null;

            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" }.Contains(ext))
                return null;

            var folder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid().ToString("N") + ext;
            using var stream = System.IO.File.Create(Path.Combine(folder, fileName));
            await file.CopyToAsync(stream);
            return "/images/" + fileName;
        }

        [HttpGet]
        public IActionResult Checkout() => View(new ShippingDetail());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout([Bind("Name,Address,Email,Mobile")] ShippingDetail detail)
        {
            var cart = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (cart == null || cart.ChiTietHoaDons.Count == 0)
                ModelState.AddModelError("", "Sorry, your cart is empty!");

            if (!ModelState.IsValid)
                return View(detail);

            var order = new HoaDon { NgayLap = DateTime.Now, TongTien = cart.TongTien };
            foreach (var item in cart.ChiTietHoaDons)
                order.ChiTietHoaDons.Add(new ChiTietHoaDon { MaMovie = item.MaMovie, SoLuong = item.SoLuong });

            _context.HoaDons.Add(order);
            _context.ShippingDetails.Add(detail);
            await _context.SaveChangesAsync();
            HttpContext.Session.Remove("HoaDon");
            await HttpContext.Session.CommitAsync();

            var gmail = _config["Email:Address"];
            var appPassword = _config["Email:AppPassword"];
            if (System.Net.Mail.MailAddress.TryCreate(gmail, out var sender) &&
                !string.IsNullOrWhiteSpace(appPassword))
            {
                Func<string, string> encode = System.Net.WebUtility.HtmlEncode;
                var body = new StringBuilder("<p>A new order has been submitted</p><hr /><p>Items:</p><ul>");
                foreach (var item in cart.ChiTietHoaDons)
                {
                    var subtotal = item.MovieObj.Price * item.SoLuong;
                    body.AppendLine($"<li>{item.SoLuong} x {encode(item.MovieObj.Title)} (subtotal: {subtotal:N0})</li>");
                }

                body.AppendLine("</ul>")
                    .AppendLine($"<p>Total order value: {cart.TongTien:N0}</p><hr />")
                    .AppendLine($"<p>Ship to:<br/>{encode(detail.Name)}<br/>{encode(detail.Address)}<br/>{encode(detail.Mobile)}</p>");

                try
                {
                    await EmailServiceNew.SendMailGoogleSmtp(sender.Address, detail.Email,
                        "New order submitted!", body.ToString(), sender.Address, appPassword);
                }
                catch (FormatException)
                {
                    // The order is already saved if SMTP rejects the address format.
                }
            }

            return RedirectToAction(nameof(CheckoutCompleted));
        }

        [HttpGet]
        public IActionResult CheckoutCompleted() => View();

        // GET: Movies
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Movies.Include(m => m.GenreObj);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                movie.PicturePath = await SaveImageAsync(movie.PictureUpload) ?? "/images/no-image.jpg";
                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var newPath = await SaveImageAsync(movie.PictureUpload);
                    if (newPath != null)
                        movie.PicturePath = newPath;
                    else if (string.IsNullOrEmpty(movie.PicturePath))
                        movie.PicturePath = "/images/no-image.jpg";

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
