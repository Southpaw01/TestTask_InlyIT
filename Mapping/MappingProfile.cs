using AutoMapper;
using TestTask_InlyIT_WPF.Data;
using TestTask_InlyIT_WPF.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<MovieEntity, Movie>()
            .ForMember(dest => dest.Genres, opt => opt.MapFrom(src => src.Genres))
            .ForMember(dest => dest.Countries, opt => opt.MapFrom(src => src.Countries));

        CreateMap<Movie, MovieEntity>()
            .ForMember(dest => dest.Genres, opt =>
            {
                opt.PreCondition(src => src.Genres != null);
                opt.UseDestinationValue();
            })
            .ForMember(dest => dest.Countries, opt =>
            {
                opt.PreCondition(src => src.Countries != null);
                opt.UseDestinationValue();
            });

        CreateMap<GenreEntity, Genre>().ReverseMap();
        CreateMap<CountryEntity, Country>().ReverseMap();
    }
}
