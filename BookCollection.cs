using Adaptive.Intelligence.Shared;
using Tbp.DataAccess;
using Tbp.DataAccess.Entities;
using Tbp.DataAccess.Services;

namespace Tbp.Model
{
    /// <summary>
    /// Contains and manages a list of <b>Book</b> objects.
    /// </summary>
    /// <seealso cref="AdaptiveCollectionBase{T}" />
    /// <seealso cref="Book"/>
    public sealed class BookCollection : ModelCollectionBase<Book, BookEntity, BookDataAccess>
    {
        #region Constructor / Dispose Methods
        /// <summary>
        /// Initializes a new instance of the <see cref="BookCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public BookCollection() : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BookCollection"/> class.
        /// </summary>
        /// <remarks>
        /// This is the default constructor.
        /// </remarks>
        public BookCollection(IEnumerable<Book> sourceData) : base()
        {
            AddRange(sourceData);
        }
        #endregion

        #region Protected Method Overrides
        /// <summary>
        /// Creates and returns the reference to the data access instance to use.
        /// </summary>
        /// <returns>
        /// An instance of <see cref="BookDataAccess"/> used for data access operations.
        /// </returns>
        protected override BookDataAccess CreateDataAccessReference()
        {
            return TbpServices.DataAccessService!.BookService;
        }
        #endregion

        #region Public Methods / Functions
        /// <summary>
        /// Loads the content of the collection for the specified translation ID.
        /// </summary>
        /// <param name="translationId">
        /// An integer specifying the translation to be used.
        /// </param>
        public void Load(int translationId)
        {
            Clear();
            List<BookEntity> bookList = DataAccess.LoadBooks();
            foreach(BookEntity bookRecord in bookList)
            {
                Book book = new Book(bookRecord);
                book.LoadChapters(translationId);
                Add(book);
            }
        }

        /// <summary>
        /// Loads the list of books for the specified testament.
        /// </summary>
        /// <param name="testamentId">
        /// An integer specifying the testament to load the list for.
        /// </param>
        public void LoadForTestament(int testamentId)
        {
            Clear();
            List<BookEntity> bookList = DataAccess.LoadBooksForTestament(testamentId);
            foreach (BookEntity bookRecord in bookList)
            {
                Book book = new Book(bookRecord);
                book.LoadChapters(0);
                Add(book);
            }
        }

        /// <summary>
        /// Sorts the contents of the current collection by thier ordinal index and 
        /// returns a new collection instance with the same objects in the correct order.
        /// </summary>
        /// <returns>
        /// A <see cref="BookCollection"/> containing the same objects in the current collection instance.
        /// </returns>
        public BookCollection InOrder()
        {
            return new BookCollection(this.OrderBy(x => x.OrdinalIndex));
        }
        #endregion
    }
}
