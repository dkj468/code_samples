namespace Domain {

    public class UserFollowing {
        public string ObserverId { get; set; }  // User in current context
        public AppUser Observer { get; set; }
        public string TargetId { get; set; }    // Observer follows the target
        public AppUser Target { get; set; }
    }
}