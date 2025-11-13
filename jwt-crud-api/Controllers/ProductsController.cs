using jwt_crud_api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace jwt_crud_api.Controllers
{
    [ApiController, Route("api/[controller]")]
    [Authorize]
    public class ProductsController: ControllerBase
    {
        private ApplicationDbContext _context;
        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_context.Products.Include(a=>a.Details).ToList());
        }

        [HttpPost]
        public IActionResult Post(Products product)
        {
            foreach(var det in product.Details)
            {
                det.ProductId = product.Id;
            }
            _context.Products.Add(product);
            _context.SaveChanges();
            return Ok(product);
        }

        [HttpPut]
        public IActionResult Put(int id, Products product)
        {
            var existingProduct = _context.Products.Include(a => a.Details).SingleOrDefault(q => q.Id == id);

            if (existingProduct != null)
            {
                existingProduct.Name=product.Name;
                existingProduct.Price = product.Price;
                existingProduct.IsAvailable=product.IsAvailable;
                existingProduct.AvailableFrom = product.AvailableFrom;

                if (product.Details.Count > 0)
                {
                    //var existingDetails = _context.Details.Where(a => a.ProductId == id).ToList();

                    var updatedDetails = product.Details.Where(_=>_.ProductId==id).Select(_=>_.Id).ToList();

                    var detailsToRemove = existingProduct.Details.Where(_=> !updatedDetails.Contains(_.Id)).ToList();

                    _context.Details.RemoveRange(detailsToRemove);

                    foreach(var det in product.Details)
                    {
                        var checkIfExists = _context.Details.SingleOrDefault(_=>_.Id==det.Id);
                        if (checkIfExists != null)
                        {
                            checkIfExists.DetailsName=det.DetailsName;
                            checkIfExists.ProductId = id;
                        }
                        else
                        {
                            det.ProductId =id;
                            existingProduct.Details.Add(det);
                        }
                    }
                    _context.Entry(existingProduct).State= EntityState.Modified;
                    _context.SaveChanges();
                    return Ok(existingProduct);

                }
                else
                {
                    existingProduct.Details.Clear();
                    _context.Entry(existingProduct).State = EntityState.Modified;
                    _context.SaveChanges();
                    return Ok(existingProduct);
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var data = _context.Products.SingleOrDefault(_=>_.Id == id);
            if(data == null)
            {
                return NotFound();
            }

            var details = _context.Details.Where(_=>_.ProductId==id).ToList();
            _context.Products.Remove(data);
            _context.Details.RemoveRange(details);
            _context.SaveChanges();
            return Ok("Deleted!");
        }

        private void Example(int id, string name) { }


    }
}
