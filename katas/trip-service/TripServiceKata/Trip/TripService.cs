using System.Collections.Generic;
using TripServiceKata.Exception;
using TripServiceKata.User;

namespace TripServiceKata.Trip
{
    public class TripService
    {
        public List<Trip> GetTripsByUser(User.User user)
        {
            var loggedUser = GetLoggedUser();
            if (loggedUser == null) throw new UserNotLoggedInException();

            return user.IsFriendWith(loggedUser)
                ? FindTripsByUser(user)
                : new List<Trip>();
        }

        protected virtual User.User GetLoggedUser() => UserSession.GetInstance().GetLoggedUser();

        protected virtual List<Trip> FindTripsByUser(User.User user) => TripDAO.FindTripsByUser(user);
    }
}
