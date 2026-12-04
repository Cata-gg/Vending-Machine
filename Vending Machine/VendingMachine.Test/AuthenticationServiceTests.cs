using iQuest.VendingMachine;
using iQuest.VendingMachine.Authentication;
using iQuest.VendingMachine.PresentationLayer;
using iQuest.VendingMachine.UseCases;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
namespace VendingMachine.Test
{
    [TestClass]
    public class AuthenticationServiceTests
    {
        private AuthenticationService authenticationService;

        [TestInitialize]
        public void Setup()
        {
            authenticationService = new AuthenticationService();
        }

        [TestMethod]
        public void HavingAuthenticationService_WhenCreated_ThenUserIsNotAuthenticated()
        {
            Assert.IsFalse(authenticationService.IsUserAuthenticated);
        }

        [TestMethod]
        public void HavingValidPassword_WhenLoggingIn_ThenUserIsAuthenticated()
        {
            authenticationService.Login("supercalifragilisticexpialidocious");

            Assert.IsTrue(authenticationService.IsUserAuthenticated);
        }

        [TestMethod]
        public void HavingInvalidPassword_WhenLoggingIn_ThenThrowsInvalidPasswordException()
        {
            Assert.ThrowsException<InvalidPasswordException>(() =>
            {
                authenticationService.Login("wrongpassword");
            });

            Assert.IsFalse(authenticationService.IsUserAuthenticated);
        }

        [TestMethod]
        public void HavingAuthenticatedUser_WhenLoggingOut_ThenUserIsNotAuthenticated()
        {
            authenticationService.Login("supercalifragilisticexpialidocious");

            authenticationService.Logout();

            Assert.IsFalse(authenticationService.IsUserAuthenticated);
        }
    }
}
