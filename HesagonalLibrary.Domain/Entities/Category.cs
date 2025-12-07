namespace HesagonalLibrary.Domain.Entities
{
    public class Category: BaseEntity
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }

        public ICollection<Book> Books { get; set; }

    }
}
