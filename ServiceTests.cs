using System;
using Xunit;
using Tbp.DataAccess.Services;

namespace TbpDataAccess.Tests
{
    public class ServiceTests
    {
        [Fact]
        public void DataAccessServiceProvider_CreatesAndReturnsService()
        {
            using var provider = new DataAccessServiceProvider();
            var service = provider.GetService();
            Assert.NotNull(service);
            Assert.IsType<DataAccessService>(service);
        }

        [Fact]
        public void DataAccessServiceProvider_GetService_ByType_ReturnsService()
        {
            using var provider = new DataAccessServiceProvider();
            var service = provider.GetService(typeof(DataAccessService));
            Assert.NotNull(service);
            Assert.IsType<DataAccessService>(service);
        }

        [Fact]
        public void DataAccessService_ClearData_DoesNotThrow()
        {
            using var service = new DataAccessService();
            service.ClearData();
            Assert.Null(service.DataStore);
        }
    }
}