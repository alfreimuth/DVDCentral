namespace ALF.DVDCentral.UI.Controllers
{
    public class OrderItemController : GenericController<OrderItem>
    {
        public OrderItemController(ApiClient httpClient,
                                   ILogger<GenericController<OrderItem>> logger)
                                   : base(httpClient, logger)
        { }
    }
}
