using System.Collections.Generic;
using TripServiceKata.Exception;
using TripServiceKata.Trip;
using Xunit;
using static TripServiceKata.Tests.UserBuilder;

namespace TripServiceKata.Tests
{
    public class TripServiceTest
    {
        private static readonly User.User NotLoggedIn = null;
        private static readonly User.User LoggedUser = new User.User();
        private static readonly User.User AStranger = new User.User();
        private static readonly Trip.Trip ToPortugal = new Trip.Trip();
        private static readonly Trip.Trip ToSpringfield = new Trip.Trip();

        [Fact]
        public void Fails_when_nobody_is_logged_in()
        {
            var tripService = new TestableTripService(NotLoggedIn);

            Assert.Throws<UserNotLoggedInException>(() => tripService.GetTripsByUser(AUser().Build()));
        }

        [Fact]
        public void Returns_no_trip_when_users_are_not_friends()
        {
            var user = AUser().FriendsWith(AStranger).WithTrips(ToPortugal).Build();

            Assert.Empty(new TestableTripService(LoggedUser).GetTripsByUser(user));
        }

        [Fact]
        public void Returns_the_trips_of_a_friend()
        {
            var user = AUser().FriendsWith(AStranger, LoggedUser).WithTrips(ToPortugal, ToSpringfield).Build();

            Assert.Equal(new[] { ToPortugal, ToSpringfield }, new TestableTripService(LoggedUser).GetTripsByUser(user));
        }

        private class TestableTripService : TripService
        {
            private readonly User.User loggedUser;

            public TestableTripService(User.User loggedUser) => this.loggedUser = loggedUser;

            protected override User.User GetLoggedUser() => loggedUser;

            protected override List<Trip.Trip> FindTripsByUser(User.User user) => user.Trips();
        }
    }
}
