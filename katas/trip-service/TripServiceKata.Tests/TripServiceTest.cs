using System.Collections.Generic;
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

        [Fact]
        public void Returns_no_trip_when_users_are_not_friends()
        {
            var user = new User.User();
            user.AddFriend(new User.User());
            user.AddTrip(new Trip.Trip());

            Assert.Empty(new TestableTripService(new User.User()).GetTripsByUser(user));
        }

        [Fact]
        public void Returns_the_trips_of_a_friend()
        {
            var loggedUser = new User.User();
            var toPortugal = new Trip.Trip();
            var user = new User.User();
            user.AddFriend(new User.User());
            user.AddFriend(loggedUser);
            user.AddTrip(toPortugal);

            Assert.Equal(new[] { toPortugal }, new TestableTripService(loggedUser).GetTripsByUser(user));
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
