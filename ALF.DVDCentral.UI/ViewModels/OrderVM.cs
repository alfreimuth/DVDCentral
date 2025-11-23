using ALF.DVDCentral.BL;

namespace ALF.DVDCentral.UI.ViewModels
{
    public class OrderVM
    {
        public BL.Models.Order Order { get; set; }
        public List<BL.Models.OrderItem> OrderItems { get; set; }
        public List<BL.Models.Movie> Movies { get; set; }
        public IEnumerable<int> OrderItemsIds { get; set; }

        public OrderVM()
        {
            OrderItems = OrderItemManager.Load();
            Movies = MovieManager.Load();
        }

        public OrderVM(int id)
        {
            Order = OrderManager.LoadById(id);
            OrderItems = OrderItemManager.Load();
            Movies = MovieManager.Load();
            OrderItemsIds = Order.OrderItems.Select(x => x.Id);
        }
    }
}
