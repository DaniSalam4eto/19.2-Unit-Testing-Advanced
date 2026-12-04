namespace Presents.Tests
{
    using NUnit.Framework;
    using System;
    using System.Linq;

    public class PresentsTests
    {
        private Bag bag;
        private Present present;

        [SetUp]
        public void SetUp()
        {
            this.bag = new Bag();
            this.present = new Present("Car", 10.5);
        }

        [Test]
        public void PresentConstructorShouldSetProperties()
        {
            Assert.AreEqual("Car", this.present.Name);
            Assert.AreEqual(10.5, this.present.Magic);
        }

        [Test]
        public void BagConstructorShouldCreateEmptyCollection()
        {
            Assert.IsNotNull(this.bag.GetPresents());
            Assert.AreEqual(0, this.bag.GetPresents().Count);
        }

        [Test]
        public void CreateShouldThrowWhenPresentIsNull()
        {
            Assert.Throws<ArgumentNullException>(() => this.bag.Create(null));
        }

        [Test]
        public void CreateShouldThrowWhenPresentAlreadyExists()
        {
            this.bag.Create(this.present);

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.bag.Create(this.present));
            Assert.AreEqual("This present already exists!", ex.Message);
        }

        [Test]
        public void CreateShouldAddPresentAndReturnMessage()
        {
            string result = this.bag.Create(this.present);

            Assert.AreEqual("Successfully added present Car.", result);
            Assert.AreEqual(1, this.bag.GetPresents().Count);
            Assert.That(this.bag.GetPresents().Contains(this.present));
        }

        [Test]
        public void CreateShouldAllowDifferentPresentsWithSameName()
        {
            this.bag.Create(this.present);
            this.bag.Create(new Present("Car", 3));

            Assert.AreEqual(2, this.bag.GetPresents().Count);
        }

        [Test]
        public void RemoveShouldReturnTrueAndDecreaseCount()
        {
            this.bag.Create(this.present);

            bool result = this.bag.Remove(this.present);

            Assert.IsTrue(result);
            Assert.AreEqual(0, this.bag.GetPresents().Count);
        }

        [Test]
        public void RemoveShouldReturnFalseForMissingPresent()
        {
            this.bag.Create(this.present);

            bool result = this.bag.Remove(new Present("Doll", 2));

            Assert.IsFalse(result);
            Assert.AreEqual(1, this.bag.GetPresents().Count);
        }

        [Test]
        public void GetPresentWithLeastMagicShouldReturnCorrectPresent()
        {
            Present weak = new Present("Ball", 1.5);
            this.bag.Create(this.present);
            this.bag.Create(weak);
            this.bag.Create(new Present("Doll", 20));

            Assert.AreSame(weak, this.bag.GetPresentWithLeastMagic());
        }

        [Test]
        public void GetPresentWithLeastMagicShouldThrowWhenEmpty()
        {
            Assert.Throws<InvalidOperationException>(() => this.bag.GetPresentWithLeastMagic());
        }

        [Test]
        public void GetPresentShouldReturnPresentByName()
        {
            this.bag.Create(this.present);
            this.bag.Create(new Present("Doll", 20));

            Assert.AreSame(this.present, this.bag.GetPresent("Car"));
        }

        [Test]
        public void GetPresentShouldReturnFirstPresentWithName()
        {
            Present second = new Present("Car", 1);
            this.bag.Create(this.present);
            this.bag.Create(second);

            Assert.AreSame(this.present, this.bag.GetPresent("Car"));
        }

        [Test]
        public void GetPresentShouldReturnNullForMissingName()
        {
            this.bag.Create(this.present);

            Assert.IsNull(this.bag.GetPresent("Doll"));
        }

        [Test]
        public void GetPresentsShouldReturnAllPresents()
        {
            Present second = new Present("Doll", 20);
            this.bag.Create(this.present);
            this.bag.Create(second);

            var presents = this.bag.GetPresents();

            Assert.AreEqual(2, presents.Count);
            Assert.AreSame(this.present, presents.First());
            Assert.AreSame(second, presents.Last());
        }

        [Test]
        public void GetPresentsShouldReturnReadOnlyCollection()
        {
            Assert.IsInstanceOf<System.Collections.ObjectModel.ReadOnlyCollection<Present>>(this.bag.GetPresents());
        }
    }
}
