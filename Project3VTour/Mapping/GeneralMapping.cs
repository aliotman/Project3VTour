using AutoMapper;
using Project3VTour.Dtos.CategoryDtos;
using Project3VTour.Dtos.ReviewDtos;
using Project3VTour.Dtos.TourDtos;
using Project3VTour.Dtos.TourImageDtos;
using Project3VTour.Dtos.TourPlanDtos;
using Project3VTour.Dtos.ReservationDtos;
using Project3VTour.Entities;

namespace Project3VTour.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
          
            CreateMap<Category, CreateCategoryDto>().ReverseMap();
            CreateMap<Category, ResultCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDto>().ReverseMap();
            CreateMap<Category, GetCategoryByIdDto>().ReverseMap();

            CreateMap<Tour, CreateTourDto>().ReverseMap();
            CreateMap<Tour, ResultTourDto>().ReverseMap();
            CreateMap<Tour, UpdateTourDto>().ReverseMap();
            CreateMap<Tour, GetTourByIdDto>().ReverseMap();
            CreateMap<Tour, PagedTourDto>().ReverseMap();

            CreateMap<Review, CreateReviewDto>().ReverseMap();
            CreateMap<Review, ResultReviewDto>().ReverseMap();
            CreateMap<Review, UpdateReviewDto>().ReverseMap();
            CreateMap<Review, GetReviewByIdDto>().ReverseMap();
            CreateMap<Review, ResultReviewByTourIdDto>().ReverseMap();

            CreateMap<TourPlan, GetTourPlanDto>().ReverseMap();
            CreateMap<TourPlan, CreateTourPlanDto>().ReverseMap();
            CreateMap<TourPlan, UpdateTourPlanDto>().ReverseMap();

            CreateMap<TourImage, CreateTourImageDto>().ReverseMap();
            CreateMap<TourImage, ResultTourImageDto>().ReverseMap();

            CreateMap<Reservation, CreateReservationDto>().ReverseMap();
            CreateMap<Reservation, ResultReservationDto>().ReverseMap();
        }
    }
}