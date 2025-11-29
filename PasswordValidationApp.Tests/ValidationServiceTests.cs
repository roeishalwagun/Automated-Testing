using Microsoft.VisualStudio.TestTools.UnitTesting;
using PasswordValidationApp.Services;

namespace PasswordValidationApp.Tests
{
    [TestClass]
    public class ValidationServiceTests
    {
        private ValidationService _service = new ValidationService();

        [TestInitialize]
        public void Setup()
        {
            _service = new ValidationService();
        }

        [TestMethod]
        public void StrongPassword_ReturnsTrue()
        {
            // Arrange
            string password = "StrongPass1";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void TooShortPassword_ReturnsFalse()
        {
            // Arrange
            string password = "Ab1";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void MissingNumber_ReturnsFalse()
        {
            // Arrange
            string password = "PasswordA";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void NullOrEmpty_ReturnsFalse()
        {
            // Arrange
            string password = "";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }
    }
}
