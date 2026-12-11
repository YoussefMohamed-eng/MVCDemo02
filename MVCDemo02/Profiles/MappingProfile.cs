using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.ViewModels.Members;

namespace MVCDemo03.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            MapMember();  
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
                     .ForMember(dest => dest.Gender,
                     options => options.MapFrom(src => src.Gender.ToString()));


            CreateMap<Member, MemberDetailsViewModel>()
                    .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                    .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
                    .ForMember(dest => dest.MembershipStartDate,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                    .ForMember(dest => dest.MembershipEndDate,
                    opt => opt.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                    .ForMember(dest => dest.MembershipStatus, opt => opt.Ignore());

            CreateMap<CreateMemberViewModel, Member>()
                    .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street,
                    }));

            CreateMap<Member, UpdateMemberViewModel>()
                    .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));



            CreateMap<UpdateMemberViewModel, Member>()
                    .ForMember(dest => dest.Name, opt => opt.Ignore())
                    .AfterMap((src, dest) =>
                    {
                        dest.Address.BuildingNumber=src.BuildingNumber;
                        dest.Address.City=src.City;
                        dest.Address.Street=src.Street;

                        dest.UpdatedAt=DateTime.Now;
                    });

        }
    }
}
