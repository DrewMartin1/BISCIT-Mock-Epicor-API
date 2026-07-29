using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace MockEpicorApi.Controllers
{
    [ApiController]
    [Route("mock-api/[controller]")]
    public class OrderController : ControllerBase
    {
        // Reuse request DTO
        public class OrderRequest
        {
            public string oid { get; set; }
            public int OrderNum { get; set; }
        }

        // http://localhost:5188/mock-api/order/{UserID}
        [HttpGet("{UserID}")]
        public IActionResult GetAllOrders(String UserID)
        {
            // User Identifier
            var oid = UserID;

            if (string.IsNullOrEmpty(oid))
            {
                return Unauthorized("OID not found in token.");
            }
            else if (oid.Equals("666024cf-5a95-4f91-bf8e-c8d6b9f45473"))
            {
                // Load JSO file 
                var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-response.json");
                var json = System.IO.File.ReadAllText(path);

                // Console.WriteLine($"Raw JSON Length: {json.Length}");
                // Console.WriteLine($"Raw JSON: {json}");

                //return Ok(json);

                var data = JsonSerializer.Deserialize<object>(json);
                return Ok(data);
            }
            else if (oid.Equals("b3f22eb2-70fe-432e-aa4c-d5191ca89d4c"))
            {
                // Load JSON file 
                var json = System.IO.File.ReadAllText("user2-response.json");
                //var data = JsonSerializer.Deserialize<object>(json);

                return Ok(json);
            }
            else
            {
                return Ok("No Matching User ID");
            }
        }
        
        [HttpPost("getbyid")]
        public IActionResult GetById([FromBody] OrderRequest request)
        {
            var oid = request.oid;
            var orderNum = request.OrderNum;

            if (string.IsNullOrEmpty(oid))
                return Unauthorized("OID not found in token.");

            if (oid.Equals("666024cf-5a95-4f91-bf8e-c8d6b9f45473"))
            {
                string path = orderNum switch
                {
                    49345896 => Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-111-getbyid.json"),
                    56183285 => Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-112-getbyid.json"),
                    51324789 => Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-113-getbyid.json"),
                    53679182 => Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-114-getbyid.json"),
                    1 => Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-115-getbyid.json"),
                    2 => Path.Combine(Directory.GetCurrentDirectory(), "Data", "user1-116-getbyid.json"),
                    _ => null
                };

                if (path == null) return NotFound("No matching order number");

                var json = System.IO.File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<object>(json);
                return Ok(data);
            }

            if (oid.Equals("b3f22eb2-70fe-432e-aa4c-d5191ca89d4c"))
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "user2-response.json");
                var json = System.IO.File.ReadAllText(path);
                var data = JsonSerializer.Deserialize<object>(json);
                return Ok(data);
            }

            return NotFound("No matching user ID");
        }
    }
}