using RealEstateBLL.EstateFiles.BaseEstate;

namespace NUnitTest
{
    [TestFixture]
    public class NUnitTest1
    {
        private ListManager<string> _listManager;

        [SetUp]
        public void Setup()
        {
            _listManager = new ListManager<string>();
        }


        [Test]
        public void ChangeAt_WhenItemIsSuccessfullyChanged_Test()
        {
            // Arrange
            _listManager.Add("InitialItem");

            // Act
            bool result = _listManager.ChangeAt("NewItem", 0);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual("NewItem", _listManager.GetAt(0));
        }

        [Test]
        public void DeleteAt_WhenItemIsSuccessfullyDeleted_Test()
        {
            // Arrange
            _listManager.Add("ItemToDelete");

            // Act
            bool result = _listManager.DeleteAt(0);

            // Assert
            Assert.IsTrue(result);
            Assert.AreEqual(0, _listManager.Count);
        }
    }
}