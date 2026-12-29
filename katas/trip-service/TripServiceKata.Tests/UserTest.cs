using Xunit;
using static TripServiceKata.Tests.UserBuilder;

namespace TripServiceKata.Tests
{
    public class UserTest
    {
        private static readonly User.User Bob = new User.User();
        private static readonly User.User Paul = new User.User();

        [Fact]
        public void Knows_when_users_are_not_friends() =>
            Assert.False(AUser().FriendsWith(Bob).Build().IsFriendWith(Paul));

        [Fact]
        public void Knows_when_users_are_friends() =>
            Assert.True(AUser().FriendsWith(Bob, Paul).Build().IsFriendWith(Paul));
    }
}
