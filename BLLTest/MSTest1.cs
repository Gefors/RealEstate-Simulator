using Microsoft.VisualStudio.TestTools.UnitTesting;
using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;

namespace BLLTest
{
    public class TestCommercialEstate : Estate  
    {
        public TestCommercialEstate(CommercialType estateType, LegalForm legalForm, string id, Address address, decimal price)
            : base(estateType, legalForm, id, address, price) { }

        public override string GetDetails()
        {
            return $"Estate ID: {Id}, Price: {Price}, CommercialType: {CommercialType} ";
        }
    }

    [TestClass]
    public class EstateTests
    {
        // Sample data
        private Address TestAddress = new("123 Main St", "Malmö", 12345, Countries.Switzerland);
        private Estate TestCommercialEstate;
        

        private const string TestId = "E123";
        private const decimal TestPrice = 250000m;

        [TestInitialize]
        public void Setup()
        {
            TestCommercialEstate = new TestCommercialEstate(CommercialType.Hotel, LegalForm.Ownership, TestId, TestAddress, TestPrice);
        }


        [TestMethod]
        public void ToString_SuccessfullyReturnCommercialType_WhenCommercialEstate_Test()
        {             
            // Arrange
            var commercialEstate = TestCommercialEstate;

            // Act
            var result = commercialEstate.ToString();

            // Assert
            StringAssert.Contains(result, "Hotel");
            StringAssert.Contains(result, "Ownership");
            StringAssert.Contains(result, "ID: E123");
            StringAssert.Contains(result, "Street: 123 Main St");
            StringAssert.Contains(result, "Price: 250000");
        }

        [TestMethod]
        public void GetDetails_SuccessfullyReturnDetails_For_CommercialEstate_Test()
        {
            // Arrange
            var commercialEstate = TestCommercialEstate;

            // Act
            var details = commercialEstate.GetDetails();

            // Assert
            Assert.AreEqual("Estate ID: E123, Price: 250000, CommercialType: Hotel ", details);
        }
    }


    [TestClass]
    public class ListManagerTests
    {
        private ListManager<string> listManager;

        [TestInitialize]
        public void Setup()
        {
            listManager = new ListManager<string>();
        }

        // Test for the Add method
        [TestMethod]
        public void Add_SuccessfullyIncreaseCount_Test()
        {
            // Arrange
            var initialCount = listManager.Count;

            // Act
            var result = listManager.Add("Test Item");

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(initialCount + 1, listManager.Count);
        }

        [TestMethod]
        public void GetAt_ReturnCorrectItem_Test()
        {
            // Arrange
            listManager.Add("First Item");
            listManager.Add("Second Item");

            // Act
            var item = listManager.GetAt(1);

            // Assert
            Assert.AreEqual("Second Item", item);
        }
    }
}