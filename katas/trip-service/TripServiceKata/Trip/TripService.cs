using System.Collections.Generic;
using TripServiceKata.Exception;

namespace TripServiceKata.Trip
{
    public class TripService
    {
        private readonly TripDAO tripDAO;

        public TripService(TripDAO tripDAO) => this.tripDAO = tripDAO;

        public List<Trip> GetTripsByUser(User.User user, User.User loggedUser)
        {
            if (loggedUser == null) throw new UserNotLoggedInException();

            return user.IsFriendWith(loggedUser)
                ? tripDAO.TripsBy(user)
                : new List<Trip>();
        }
    }
}
