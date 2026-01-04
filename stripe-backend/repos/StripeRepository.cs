using Stripe.Checkout;
using Stripe;
using paymentapi.model;

namespace paymentapi.repos
{
    public class StripeRepository
    {
        private readonly StripeSettings _stripeSettings;

        public StripeRepository(IConfiguration configuration)
        {
            _stripeSettings = configuration.GetSection("StripeSettings").Get<StripeSettings>();

            // Set the API Key for Stripe
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
        }

        // Create Checkout Session
        public Session CreateCheckoutSession(ProductDto product)
        {
            var currency = "usd";
            var successUrl = "https://localhost:7073/api/Payment/Success";
            var cancelUrl = "https://localhost:7073/api/Payment/Cancel";

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = currency,
                            UnitAmount = product.UnitAmount,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = product.Name,
                                Description = product.Description,
                                Images = new List<string> { product.Image }
                            }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl
            };

            var service = new SessionService();
            return service.Create(options);
        }
        //**************************************//
    }
}
