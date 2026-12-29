using System.Collections.Generic;

namespace TripServiceKata.Tests
{
    public class UserBuilder
    {
        private readonly List<User.User> friends = new List<User.User>();
        private readonly List<Trip.Trip> trips = new List<Trip.Trip>();

        public static UserBuilder AUser() => new UserBuilder();

        public UserBuilder FriendsWith(params User.User[] users)
        {
            friends.AddRange(users);
            return this;
        }

        public UserBuilder WithTrips(params Trip.Trip[] newTrips)
        {
            trips.AddRange(newTrips);
            return this;
        }

        public User.User Build()
        {
            var user = new User.User();
            friends.ForEach(user.AddFriend);
            trips.ForEach(user.AddTrip);
            return user;
        }
    }
}
