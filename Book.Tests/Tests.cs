namespace Book.Tests
{
    using System;

    using NUnit.Framework;

    public class Tests
    {
        private Book book;

        [SetUp]
        public void SetUp()
        {
            this.book = new Book("Pod igoto", "Ivan Vazov");
        }

        [Test]
        public void ConstructorShouldSetProperties()
        {
            Assert.AreEqual("Pod igoto", this.book.BookName);
            Assert.AreEqual("Ivan Vazov", this.book.Author);
            Assert.AreEqual(0, this.book.FootnoteCount);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ConstructorShouldThrowForInvalidBookName(string name)
        {
            ArgumentException ex = Assert.Throws<ArgumentException>(() => new Book(name, "Ivan Vazov"));
            Assert.AreEqual("Invalid BookName!", ex.Message);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ConstructorShouldThrowForInvalidAuthor(string author)
        {
            ArgumentException ex = Assert.Throws<ArgumentException>(() => new Book("Pod igoto", author));
            Assert.AreEqual("Invalid Author!", ex.Message);
        }

        [Test]
        public void AddFootnoteShouldIncreaseCount()
        {
            this.book.AddFootnote(1, "First");
            this.book.AddFootnote(2, "Second");

            Assert.AreEqual(2, this.book.FootnoteCount);
        }

        [Test]
        public void AddFootnoteShouldThrowForExistingNumber()
        {
            this.book.AddFootnote(1, "First");

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.book.AddFootnote(1, "Other"));
            Assert.AreEqual("Footnote already exists!", ex.Message);
            Assert.AreEqual(1, this.book.FootnoteCount);
        }

        [Test]
        public void FindFootnoteShouldReturnFormattedText()
        {
            this.book.AddFootnote(5, "Text");

            Assert.AreEqual("Footnote #5: Text", this.book.FindFootnote(5));
        }

        [Test]
        public void FindFootnoteShouldThrowForMissingNumber()
        {
            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.book.FindFootnote(3));
            Assert.AreEqual("Footnote doesn't exists!", ex.Message);
        }

        [Test]
        public void AlterFootnoteShouldChangeText()
        {
            this.book.AddFootnote(1, "Old");

            this.book.AlterFootnote(1, "New");

            Assert.AreEqual("Footnote #1: New", this.book.FindFootnote(1));
            Assert.AreEqual(1, this.book.FootnoteCount);
        }

        [Test]
        public void AlterFootnoteShouldThrowForMissingNumber()
        {
            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.book.AlterFootnote(1, "New"));
            Assert.AreEqual("Footnote does not exists!", ex.Message);
        }
    }
}
