using AutoMapper;
using MVCDemo03.Entities;
using MVCDemo03.ViewModels.Members;
using MVCDemo03.ViewModels.Memberships;
using MVCDemo03.ViewModels.Sessions;
using MVCDemo03.ViewModels.Trainers;

namespace MVCDemo03.Profiles
{
    public class MappingProfile :Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapMembership();
            MapSession();

        }

        private void MapSession()
        {
            CreateMap<Session, SessionViewModel>()
                    .ForMember(d => d.TrainerName, o => o.MapFrom(s => s.Trainer.Name))
                    .ForMember(d => d.Status, o => o.MapFrom(s => s.StartDate > DateTime.Now ? "Upcoming"
                                                               : s.EndDate > DateTime.Now ? "Ongoing" : "Completed"));

            CreateMap<Trainer, TrainerSelectViewModel>();

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>();

            CreateMap<UpdateSessionViewModel, Session>()
                    .AfterMap((s, d) => d.UpdatedAt = DateTime.Now);
        }

        private void MapMembership()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(dict => dict.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dict => dict.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan ,PlanSelectListViewModel>();
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>();

            CreateMap<Trainer, TrainerDetailsViewModel>()
                    .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                    .ForMember(d => d.HireDate, o => o.MapFrom(s => s.HireDate.ToShortDateString()));

            CreateMap<CreateTrainerViewModel, Trainer>()
                    .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                    {
                        BuildingNumber = s.BuildingNumber,
                        City = s.City,
                        Street = s.Street,
                    }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                    .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                    .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City))
                    .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                    .ForMember(d => d.Name, o => o.Ignore())
                    .AfterMap((s, d) =>
                    {
                        d.Address.BuildingNumber = s.BuildingNumber;
                        d.Address.City = s.City;
                        d.Address.Street = s.Street;
                        d.UpdatedAt = DateTime.Now;
                    });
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
                        dest.Address.BuildingNumber = src.BuildingNumber;
                        dest.Address.City = src.City;
                        dest.Address.Street = src.Street;

                        dest.UpdatedAt = DateTime.Now;
                    });

        }
    }
}
