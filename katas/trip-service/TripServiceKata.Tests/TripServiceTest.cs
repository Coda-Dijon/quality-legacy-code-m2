using TripServiceKata.Exception;
using TripServiceKata.Trip;
using Xunit;

namespace TripServiceKata.Tests
{
    public class TripServiceTest
    {
        [Fact]
        public void Fails_when_nobody_is_logged_in()
        {
            var tripService = new TestableTripService(null);

            Assert.Throws<UserNotLoggedInException>(() => tripService.GetTripsByUser(new User.User()));
        }

        private class TestableTripService : TripService
        {
            private readonly User.User loggedUser;

            public TestableTripService(User.User loggedUser) => this.loggedUser = loggedUser;

            protected override User.User GetLoggedUser() => loggedUser;
        }
    }
}
