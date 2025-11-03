using AutoMapper;
using Dogs.BLL.Dtos;
using Dogs.DAL.Models;
using Dogs.DAL.Repositories;
using MediatR;

namespace Dogs.BLL.Query;

public class GetOrderedDogsQueryHandler : IRequestHandler<GetOrderedDogsQuery, List<DogDto>>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;

    public GetOrderedDogsQueryHandler(IUnitOfWork unit, IMapper mapper)
    {
        _unitOfWork = unit;
        _mapper = mapper;
    }
    
    public async Task<List<DogDto>> Handle(GetOrderedDogsQuery request, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.Dogs.GetDogsAsync(request.Param);

        return _mapper.Map<List<DogDto>>(result);

    }
}