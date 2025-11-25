using System;

namespace Domain {

    public class ActivityAteendee {

        public string AppUserId { get; set; } // NOTE string type : IdentityUser Id is of type string
        public AppUser AppUser {get; set;}
        public Guid ActivityId { get; set; }
        public Activity Activity { get; set; }
        public bool IsHost { get; set; }
    }
}