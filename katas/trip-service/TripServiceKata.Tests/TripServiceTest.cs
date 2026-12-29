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

        private readonly TripService tripService = new TripService(new InMemoryTripDAO());

        [Fact]
        public void Fails_when_nobody_is_logged_in() =>
            Assert.Throws<UserNotLoggedInException>(() => tripService.GetTripsByUser(AUser().Build(), NotLoggedIn));

        [Fact]
        public void Returns_no_trip_when_users_are_not_friends()
        {
            var user = AUser().FriendsWith(AStranger).WithTrips(ToPortugal).Build();

            Assert.Empty(tripService.GetTripsByUser(user, LoggedUser));
        }

        [Fact]
        public void Returns_the_trips_of_a_friend()
        {
            var user = AUser().FriendsWith(AStranger, LoggedUser).WithTrips(ToPortugal, ToSpringfield).Build();

            Assert.Equal(new[] { ToPortugal, ToSpringfield }, tripService.GetTripsByUser(user, LoggedUser));
        }

        private class InMemoryTripDAO : TripDAO
        {
            public override List<Trip.Trip> TripsBy(User.User user) => user.Trips();
        }
    }
}
