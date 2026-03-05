using System;
using Xunit;
using WsAdvanced02;

namespace WsAdvanced02.Tests
{
    public class BookFunctionsTests
    {
        [Fact]
        public void GetTitle_ReturnsFormattedTitle_WhenBookIsNotNull()
        {
            var book = new Book("1", "C#", new[] { "nada", "omar" }, DateTime.Now, 20m);

            var result = BookFunctions.GetTitle(book);

            Assert.Equal($"Title : {book.Title}", result);
        }

        [Fact]
        public void GetTitle_ReturnsNotFound_WhenBookIsNull()
        {
            var result = BookFunctions.GetTitle((Book?)null);

            Assert.Equal("not found", result);
        }

        [Fact]
        public void GetAuthors_ReturnsJoinedAuthors_WhenBookIsNotNull()
        {
            var book = new Book("2", "Java", new[] { "alice", "bob" }, DateTime.Now, 30m);

            var result = BookFunctions.GetAuthors(book);

            Assert.Equal($"Authors : {string.Join(',', book.Authors)}", result);
        }

        [Fact]
        public void GetAuthors_ReturnsNotFound_WhenBookIsNull()
        {
            var result = BookFunctions.GetAuthors((Book?)null);

            Assert.Equal("not found", result);
        }

        [Fact]
        public void GetPrice_ReturnsFormattedPrice_WhenBookIsNotNull()
        {
            var book = new Book("3", "Linq", new[] { "carol" }, DateTime.Now, 50m);

            var result = BookFunctions.GetPrice(book);

            Assert.Equal($"Price : {book.Price}", result);
        }

        [Fact]
        public void GetPrice_ReturnsNotFound_WhenBookIsNull()
        {
            var result = BookFunctions.GetPrice((Book?)null);

            Assert.Equal("not found", result);
        }
    }
}
