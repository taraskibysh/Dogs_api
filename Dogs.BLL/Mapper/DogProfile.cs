using AutoMapper;
using Dogs.BLL.Dtos;
using Dogs.DAL.Models;

namespace Dogs.BLL.Mapper;

public class DogProfile: Profile
{

    public DogProfile()
    {
        CreateMap<Dog, DogDto>();
        CreateMap<DogDto, Dog>();
        CreateMap<CreateDogDto, Dog>();
    }
}