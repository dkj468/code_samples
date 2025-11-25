using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using NutriFacts.Models;

namespace NutriFacts.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMongoDatabase _database;
        public ProductsController(IMongoDatabase mongoDatabase)
        {
            _database = mongoDatabase;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var productsCollection = _database.GetCollection<Product>("Products");
            var products = await productsCollection.Find(_ => true).ToListAsync();

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> CreateNewProduct(Product product)
        {
            try
            {
                var thisCollection = _database.GetCollection<Product>("Products");
                await thisCollection.InsertOneAsync(product);
                return Ok();
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.ToString());
                return BadRequest(ex.Message);
            }

        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(string id)
        {
            var productsCollection = _database.GetCollection<Product>("Products");
            var products = await productsCollection.Find(x => x.Id == id).FirstAsync();
            return Ok(products);
        }

        [HttpGet("productoptions")]
        public async Task<IActionResult> GetProductOptions()
        {
            var thisCollection = _database.GetCollection<ProductOption>("productOptions");
            var productOptions = await thisCollection.Find(_ => true).ToListAsync();
            return Ok(productOptions);
        }

        [HttpPost("ingredientdata")]
        public async Task<IActionResult> GetIngredientData([FromBody] string[]? ingList)
        {           
            var thisCollection = _database.GetCollection<IngredientDescription>("ingredientdescription");
            var ingredientDescList = new List<IngredientDescription>();
            if ((ingList == null) || (ingList.Length == 0))
            {
                ingredientDescList = await thisCollection.Find(_ => true).ToListAsync();
            }
            else
            {
                var filter = Builders<IngredientDescription>.Filter.In("key", ingList);
                ingredientDescList = await thisCollection.Find(filter).ToListAsync();
            }            
            return Ok(ingredientDescList);
        }

        
    }
}
