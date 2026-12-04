using NUnit.Framework;
using System;

namespace SmartphoneShop.Tests
{
    [TestFixture]
    public class SmartphoneShopTests
    {
        private Shop shop;
        private Smartphone phone;

        [SetUp]
        public void SetUp()
        {
            this.shop = new Shop(2);
            this.phone = new Smartphone("Samsung", 100);
        }

        [Test]
        public void SmartphoneConstructorShouldSetProperties()
        {
            Assert.AreEqual("Samsung", this.phone.ModelName);
            Assert.AreEqual(100, this.phone.MaximumBatteryCharge);
            Assert.AreEqual(100, this.phone.CurrentBateryCharge);
        }

        [Test]
        public void ConstructorShouldSetCapacityAndEmptyCount()
        {
            Assert.AreEqual(2, this.shop.Capacity);
            Assert.AreEqual(0, this.shop.Count);
        }

        [Test]
        public void ConstructorShouldAcceptZeroCapacity()
        {
            Assert.AreEqual(0, new Shop(0).Capacity);
        }

        [Test]
        public void ConstructorShouldThrowForNegativeCapacity()
        {
            ArgumentException ex = Assert.Throws<ArgumentException>(() => new Shop(-1));
            Assert.AreEqual("Invalid capacity.", ex.Message);
        }

        [Test]
        public void AddShouldIncreaseCount()
        {
            this.shop.Add(this.phone);

            Assert.AreEqual(1, this.shop.Count);
        }

        [Test]
        public void AddShouldThrowForExistingModel()
        {
            this.shop.Add(this.phone);

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.shop.Add(new Smartphone("Samsung", 50)));
            Assert.AreEqual("The phone model Samsung already exist.", ex.Message);
            Assert.AreEqual(1, this.shop.Count);
        }

        [Test]
        public void AddShouldThrowWhenShopIsFull()
        {
            this.shop.Add(this.phone);
            this.shop.Add(new Smartphone("Nokia", 50));

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.shop.Add(new Smartphone("Apple", 80)));
            Assert.AreEqual("The shop is full.", ex.Message);
            Assert.AreEqual(2, this.shop.Count);
        }

        [Test]
        public void RemoveShouldDecreaseCount()
        {
            this.shop.Add(this.phone);
            this.shop.Add(new Smartphone("Nokia", 50));

            this.shop.Remove("Samsung");

            Assert.AreEqual(1, this.shop.Count);
            Assert.Throws<InvalidOperationException>(() => this.shop.Remove("Samsung"));
        }

        [Test]
        public void RemoveShouldThrowForMissingModel()
        {
            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.shop.Remove("Nokia"));
            Assert.AreEqual("The phone model Nokia doesn't exist.", ex.Message);
        }

        [Test]
        public void TestPhoneShouldReduceBattery()
        {
            this.shop.Add(this.phone);

            this.shop.TestPhone("Samsung", 30);

            Assert.AreEqual(70, this.phone.CurrentBateryCharge);
        }

        [Test]
        public void TestPhoneShouldAllowUsingWholeBattery()
        {
            this.shop.Add(this.phone);

            this.shop.TestPhone("Samsung", 100);

            Assert.AreEqual(0, this.phone.CurrentBateryCharge);
        }

        [Test]
        public void TestPhoneShouldThrowForMissingModel()
        {
            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.shop.TestPhone("Nokia", 10));
            Assert.AreEqual("The phone model Nokia doesn't exist.", ex.Message);
        }

        [Test]
        public void TestPhoneShouldThrowWhenBatteryIsLow()
        {
            this.shop.Add(this.phone);

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.shop.TestPhone("Samsung", 101));
            Assert.AreEqual("The phone model Samsung is low on batery.", ex.Message);
            Assert.AreEqual(100, this.phone.CurrentBateryCharge);
        }

        [Test]
        public void ChargePhoneShouldRestoreMaximumBattery()
        {
            this.shop.Add(this.phone);
            this.shop.TestPhone("Samsung", 60);

            this.shop.ChargePhone("Samsung");

            Assert.AreEqual(100, this.phone.CurrentBateryCharge);
        }

        [Test]
        public void ChargePhoneShouldThrowForMissingModel()
        {
            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.shop.ChargePhone("Nokia"));
            Assert.AreEqual("The phone model Nokia doesn't exist.", ex.Message);
        }
    }
}
