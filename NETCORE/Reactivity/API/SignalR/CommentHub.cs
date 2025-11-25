using Application.Comments;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace API.SignalR {

    [Authorize]
    public class CommentHub: Hub {
        private readonly IMediator _mediator;
        public CommentHub(IMediator mediator)
        {
            _mediator = mediator;            
        }

        // method to send the comments 
        // SignalR cleints will call this method
        // command is the DTO - format in which client will send the data
        // command = {activityId, body}
        public async Task SendComment(CreateComment.Command command) {
            // create a new comment 
            var comment = await _mediator.Send(command); // not its Result object
            // send this comment to client
            // onReceiveComment is a method which client will implement to receive the comment
            await Clients.Group(command.ActivityId.ToString())
                .SendAsync("onReceiveComment", comment.Value);
        }

        // send all the comments for an activityId on initial connection attempt
        public override async Task OnConnectedAsync(){
            // get the activityId from connection requst
            // NOTE - activityId will be passed as query string parameter
            var context = Context.GetHttpContext();
            var activityId = context.Request.Query["activityId"];
            if(!string.IsNullOrEmpty(activityId)) {
                // create a new group with the name as activityId
                await Groups.AddToGroupAsync(Context.ConnectionId, activityId);
                // get all the comments for this activity
                var comments = await _mediator.Send(new ListComments.Query {ActivityId = Guid.Parse(activityId) });
                
                // send the comments to this group
                await Clients.Caller.SendAsync("onLoadActivities", comments.Value);
            }
        }
    }
}