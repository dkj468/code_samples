using Domain;
using AutoMapper;
using System.Linq;
using Application.Activities;
using Application.Profiles;
using Application.Comments;
using System.Security.Cryptography.X509Certificates;

namespace Application.Core {

    public class MappingProfile : Profile {

        public MappingProfile()
        {
            string currentUserName = null;
            CreateMap<Activity,Activity>();

            CreateMap<Activity, ActivityDto>()
                .ForMember(x => x.HostName, opt => opt.MapFrom(y => y.Attendee.FirstOrDefault(x => x.IsHost).AppUser.UserName));

            CreateMap<ActivityAteendee, AttendeeDto>()
                .ForMember(x => x.UserName, opt => opt.MapFrom(y => y.AppUser.UserName))
                .ForMember(x => x.DisplayName, opt => opt.MapFrom(y => y.AppUser.DisplayName))
                .ForMember(x => x.Bio, opt => opt.MapFrom(y => y.AppUser.Bio))
                .ForMember(x => x.Image, opt => opt.MapFrom(y => y.AppUser.Photos.FirstOrDefault(x => x.IsMain).Url))
                .ForMember(x => x.FollowersCount, opt => opt.MapFrom(y => y.AppUser.Followers.Count))
                .ForMember(x => x.FollowingCount, opt => opt.MapFrom(y => y.AppUser.Following.Count))
                .ForMember(x => x.IsFollowing, opt => opt.MapFrom(y => y.AppUser.Followers.Any(f => f.Observer.UserName == currentUserName)));                
            
            CreateMap<AppUser, UserProfile>()
                .ForMember(x => x.Image, opt => opt.MapFrom (y => y.Photos.FirstOrDefault(x => x.IsMain).Url))
                .ForMember(x => x.FollowersCount, opt => opt.MapFrom(y => y.Followers.Count))
                .ForMember(x => x.FollowingCount, opt => opt.MapFrom(y => y.Following.Count))
                .ForMember(x => x.IsFollowing, opt => opt.MapFrom(y => y.Followers.Any(f => f.Observer.UserName == currentUserName)));

            // Comment to CommentDTO
            CreateMap<Comment, CommentDto>()
                .ForMember(x => x.ActivityId, opt => opt.MapFrom(y => y.Activity.Id))
                .ForMember(x => x.Username, opt => opt.MapFrom(y => y.Author.UserName))
                .ForMember(x => x.DisplayName, opt => opt.MapFrom(y => y.Author.DisplayName))
                .ForMember(x => x.Image, opt => opt.MapFrom(y => y.Author.Photos.FirstOrDefault(x => x.IsMain).Url));
        }
    }
}