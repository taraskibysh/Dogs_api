using Dogs.BLL.Dtos;
using Dogs.DAL.Models;
using Dogs.DAL.Parameters;
using MediatR;

namespace Dogs.BLL.Query;

public record GetOrderedDogsQuery(QueryParameters Param) : IRequest<List<DogDto>>;
