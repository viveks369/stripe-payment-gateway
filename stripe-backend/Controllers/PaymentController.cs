using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using paymentapi.model;
using paymentapi.repos;

namespace paymentapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly StripeRepository _stripeRepository;
        private readonly IConfiguration _configuration;

        public PaymentController(StripeRepository stripeRepository, IConfiguration configuration)
        {
            _stripeRepository = stripeRepository;
            _configuration = configuration;
        }

        [HttpPost("CreateCheckoutSession")]
        public IActionResult CreateCheckoutSession([FromBody] ProductDto product)
        {
            if (product == null || product.UnitAmount <= 0)
            {
                return BadRequest("Invalid product information.");
            }

            try
            {
                var session = _stripeRepository.CreateCheckoutSession(product);

                return Ok(new { url = session.Url });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error creating checkout session: {ex.Message}");
                return StatusCode(500, "Internal Server Error while creating checkout session.");
            }
        }

        [HttpGet("GetPublicKey")]
        public IActionResult GetPublicKey()
        {
            var publicKey = _configuration["StripeSettings:PublicKey"];
            return Ok(publicKey);
        }

        [HttpGet("Success")]
        public IActionResult Success()
        {
            return Ok("Payment successful!");
        }

        [HttpGet("Cancel")]
        public IActionResult Cancel()
        {
            return Ok("Payment canceled!");
        }
    }
}
