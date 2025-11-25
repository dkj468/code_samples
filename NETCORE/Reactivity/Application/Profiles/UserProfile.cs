using System.Collections.Generic;
using Application.Followers;
using Domain;

namespace Application.Profiles {

    public class UserProfile {
        public string DisplayName { get; set; }
        public string Image { get; set; }
        public string Bio { get; set; }
        public string UserName { get; set; }
        // if profile is for other than logged in user then
        // if currently logged in user following the other user
        public bool IsFollowing { get; set; }  // Is logged in user following this profile
        public int FollowersCount { get; set; } // profiles followed by this user
        public int FollowingCount { get; set; }  // profiles following this user
        public ICollection<Photo> photos {get; set;}
    }
}