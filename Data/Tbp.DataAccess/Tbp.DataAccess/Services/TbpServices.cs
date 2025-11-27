namespace Tbp.DataAccess.Services;

    /// <summary>
    /// Provides the access to the application services.
    /// </summary>
    /// <seealso cref="ServiceCollection" />
    public static class TbpServices 
    {
        private static readonly DataAccessServiceProvider _daProvider = new DataAccessServiceProvider();

        /// <summary>
        /// Gets the reference to the data access service.
        /// </summary>
        /// <value>
        /// A reference to the <see cref="DataAccessService"/> instance, used to manage and maintain
        /// the data entities for the application and related database file.
        /// </value>
        public static DataAccessService? DataAccessService => _daProvider.GetService();
    }
