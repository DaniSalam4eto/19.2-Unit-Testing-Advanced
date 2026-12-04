using NUnit.Framework;
using System;

namespace RepairShop.Tests
{
    public class RepairsShopTests
    {
        private Garage garage;

        [SetUp]
        public void SetUp()
        {
            this.garage = new Garage("Garage", 3);
        }

        [Test]
        public void CarConstructorShouldSetProperties()
        {
            Car car = new Car("Audi", 2);

            Assert.AreEqual("Audi", car.CarModel);
            Assert.AreEqual(2, car.NumberOfIssues);
            Assert.IsFalse(car.IsFixed);
        }

        [Test]
        public void CarWithoutIssuesShouldBeFixed()
        {
            Assert.IsTrue(new Car("Audi", 0).IsFixed);
        }

        [Test]
        public void ConstructorShouldSetProperties()
        {
            Assert.AreEqual("Garage", this.garage.Name);
            Assert.AreEqual(3, this.garage.MechanicsAvailable);
            Assert.AreEqual(0, this.garage.CarsInGarage);
        }

        [TestCase(null)]
        [TestCase("")]
        public void ConstructorShouldThrowForInvalidName(string name)
        {
            ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() => new Garage(name, 3));
            StringAssert.Contains("Invalid garage name.", ex.Message);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void ConstructorShouldThrowForInvalidMechanics(int mechanics)
        {
            ArgumentException ex = Assert.Throws<ArgumentException>(() => new Garage("Garage", mechanics));
            Assert.AreEqual("At least one mechanic must work in the garage.", ex.Message);
        }

        [Test]
        public void ConstructorShouldAcceptOneMechanic()
        {
            Garage small = new Garage("Small", 1);

            Assert.AreEqual(1, small.MechanicsAvailable);
        }

        [Test]
        public void AddCarShouldIncreaseCount()
        {
            this.garage.AddCar(new Car("Audi", 2));
            this.garage.AddCar(new Car("BMW", 1));

            Assert.AreEqual(2, this.garage.CarsInGarage);
        }

        [Test]
        public void AddCarShouldThrowWhenNoMechanicAvailable()
        {
            this.garage.AddCar(new Car("Audi", 2));
            this.garage.AddCar(new Car("BMW", 1));
            this.garage.AddCar(new Car("VW", 1));

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.garage.AddCar(new Car("Opel", 1)));
            Assert.AreEqual("No mechanic available.", ex.Message);
            Assert.AreEqual(3, this.garage.CarsInGarage);
        }

        [Test]
        public void FixCarShouldSetIssuesToZero()
        {
            Car car = new Car("Audi", 5);
            this.garage.AddCar(car);

            Car fixedCar = this.garage.FixCar("Audi");

            Assert.AreSame(car, fixedCar);
            Assert.AreEqual(0, fixedCar.NumberOfIssues);
            Assert.IsTrue(fixedCar.IsFixed);
        }

        [Test]
        public void FixCarShouldNotChangeOtherCars()
        {
            Car other = new Car("BMW", 4);
            this.garage.AddCar(new Car("Audi", 5));
            this.garage.AddCar(other);

            this.garage.FixCar("Audi");

            Assert.AreEqual(4, other.NumberOfIssues);
        }

        [Test]
        public void FixCarShouldThrowForMissingCar()
        {
            this.garage.AddCar(new Car("Audi", 5));

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.garage.FixCar("BMW"));
            Assert.AreEqual("The car BMW doesn't exist.", ex.Message);
        }

        [Test]
        public void RemoveFixedCarShouldRemoveAllFixedCars()
        {
            this.garage.AddCar(new Car("Audi", 0));
            this.garage.AddCar(new Car("BMW", 2));
            this.garage.AddCar(new Car("VW", 1));
            this.garage.FixCar("VW");

            int removed = this.garage.RemoveFixedCar();

            Assert.AreEqual(2, removed);
            Assert.AreEqual(1, this.garage.CarsInGarage);
        }

        [Test]
        public void RemoveFixedCarShouldThrowWhenNoFixedCars()
        {
            this.garage.AddCar(new Car("Audi", 2));

            InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() => this.garage.RemoveFixedCar());
            Assert.AreEqual("No fixed cars available.", ex.Message);
            Assert.AreEqual(1, this.garage.CarsInGarage);
        }

        [Test]
        public void RemoveFixedCarShouldThrowWhenGarageIsEmpty()
        {
            Assert.Throws<InvalidOperationException>(() => this.garage.RemoveFixedCar());
        }

        [Test]
        public void ReportShouldReturnNotFixedCars()
        {
            this.garage.AddCar(new Car("Audi", 2));
            this.garage.AddCar(new Car("BMW", 0));
            this.garage.AddCar(new Car("VW", 1));

            Assert.AreEqual("There are 2 which are not fixed: Audi, VW.", this.garage.Report());
        }

        [Test]
        public void ReportShouldWorkWhenAllCarsAreFixed()
        {
            this.garage.AddCar(new Car("Audi", 0));

            Assert.AreEqual("There are 0 which are not fixed: .", this.garage.Report());
        }
    }
}
