using E_CommerceWebApp.Services;
using E_CommerceWebApp.ViewModel;
using NUnit.Framework;

namespace E_CommerceWebApp.Tests
{
    [TestFixture]
    public class PaginationHelperTests
    {
        [Test]
        public void CalculatePaging_WhenTotalRecordsIsZero_ReturnsPageOneOfOne()
        {
            var (pageNumber, lastPage) = PaginationHelper.CalculatePaging(requestedPageNumber: 0, totalRecords: 0, pageSize: 20);

            Assert.That(pageNumber, Is.EqualTo(1));
            Assert.That(lastPage, Is.EqualTo(1));
        }

        [Test]
        public void CalculatePaging_WhenRequestedPageBelowOne_ClampsToOne()
        {
            var (pageNumber, lastPage) = PaginationHelper.CalculatePaging(requestedPageNumber: -5, totalRecords: 45, pageSize: 20);

            Assert.That(pageNumber, Is.EqualTo(1));
            Assert.That(lastPage, Is.EqualTo(3));
        }

        [Test]
        public void CalculatePaging_WhenRequestedPageExceedsLastPage_ClampsToLastPage()
        {
            var (pageNumber, lastPage) = PaginationHelper.CalculatePaging(requestedPageNumber: 10, totalRecords: 45, pageSize: 20);

            Assert.That(pageNumber, Is.EqualTo(3));
            Assert.That(lastPage, Is.EqualTo(3));
        }

        [Test]
        public void CalculatePaging_WhenPageSizeIsZeroOrNegative_DefaultsToTwenty()
        {
            var (pageNumber, lastPage) = PaginationHelper.CalculatePaging(requestedPageNumber: 1, totalRecords: 60, pageSize: 0);

            Assert.That(lastPage, Is.EqualTo(3));
            Assert.That(pageNumber, Is.EqualTo(1));
        }

        [Test]
        public void PagedViewModel_InitializesPropertiesCorrectlyWithoutBug()
        {
            var data = new List<string> { "a", "b" };
            var model = new PagedViewModel<List<string>>(data, pageNumber: 5, pageSize: 10, totalRecords: 25, searchQuery: "snack");

            Assert.That(model.PageSize, Is.EqualTo(10));
            Assert.That(model.TotalRecords, Is.EqualTo(25));
            Assert.That(model.LastPage, Is.EqualTo(3));
            Assert.That(model.TotalPages, Is.EqualTo(3)); // previously had bug setting TotalPages = TotalRecords (25)
            Assert.That(model.PageNumber, Is.EqualTo(3)); // clamped to last page
            Assert.That(model.SearchQuery, Is.EqualTo("snack"));
        }
    }
}
