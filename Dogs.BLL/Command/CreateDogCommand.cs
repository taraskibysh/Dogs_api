using Dogs.BLL.Dtos;
using Dogs.DAL.Models;
using MediatR;

namespace Dogs.BLL.Command;

public record CreateDogCommand(CreateDogDto Dto) : IRequest<DogDto>;