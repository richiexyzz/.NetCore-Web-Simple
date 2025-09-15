using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using WebNetCore.Models;

namespace WebNetCore.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ContextProduct _context;
        private readonly IHostingEnvironment _environment;

        public ProductsController(ContextProduct context, IHostingEnvironment environtment)
        {
            _context = context;
            _environment = environtment;
        }

        [HttpGet("get")]
        public IActionResult GetAllProducts()
        {
            var products = _context.Products.ToList();
            return Ok(products);
        }

        [HttpGet("get/{id}")]
        public IActionResult GetProductByID(int id)
        {
            var products = _context.Products.Find(id);
            if (products == null)
            {
                return NotFound();
            }
            return Ok(products);
        }

        [HttpPost("create", Name ="Create")]
        public async Task<IActionResult> Create([FromForm] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            else
            {
                try
                {
                    var files = HttpContext.Request.Form.Files;
                    foreach (var photo in files)
                    {
                        if (photo != null && photo.Length > 0)
                        {
                            var file = photo;
                            var upload = Path.Combine(_environment.WebRootPath, "images");
                            var fixUpload = ConvertToRelativePath(upload).Replace("~\\wwwroot", "");

                            if (file.Length > 0)
                            {
                                var fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                                using (var fileStream = new FileStream(Path.Combine(upload, fileName), FileMode.Create))
                                {
                                    await file.CopyToAsync(fileStream);
                                    product.Photo = Path.Combine(fixUpload, fileName);
                                }
                            }
                        }
                    }
                    _context.Products.Add(product);
                    await _context.SaveChangesAsync();

                    return CreatedAtRoute("Create", new { id = product.ID }, product);
                }
                catch (Exception ex)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
                }
            }
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromForm] Product product)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var data = _context.Products.Find(id);
                if (data == null)
                {
                    return NotFound();
                }

                var files = HttpContext.Request.Form.Files;
                foreach (var photo in files)
                {
                    if (photo != null && photo.Length > 0)
                    {
                        var file = photo;
                        var upload = Path.Combine(_environment.WebRootPath, "images");
                        var fixUpload = ConvertToRelativePath(upload).Replace("~\\wwwroot","");

                        if (file.Length > 0)
                        {
                            var fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff") + "_" + ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                            using (var fileStream = new FileStream(Path.Combine(upload, fileName), FileMode.Create))
                            {
                                await file.CopyToAsync(fileStream);
                                product.Photo = Path.Combine(fixUpload, fileName);
                            }
                        }
                    }
                }

                if(product.Photo == "undefined")
                {
                    product.Photo = data.Photo;
                }

                data.Name = product.Name;
                data.Category = product.Category;
                data.Price = product.Price;
                data.Photo = product.Photo;

                _context.SaveChanges();
                return Ok(data);
            }
            catch (Exception)
            {
                return NotFound();
            }   
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var products = _context.Products.Find(id);
            if (products == null)
            {
                return NotFound();
            }

            _context.Products.Remove(products);
            _context.SaveChanges();

            return Ok(products);
        }

        public string ConvertToRelativePath(string absolutePath)
        {
            string relativePath = "~" + absolutePath.Replace(_environment.ContentRootPath, "");
            return relativePath;
        }
    }
}
