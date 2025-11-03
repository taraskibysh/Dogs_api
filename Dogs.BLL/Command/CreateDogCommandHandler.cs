using AutoMapper;
using Dogs.BLL.Dtos;
using Dogs.DAL.Models;
using Dogs.DAL.Repositories;
using MediatR;

namespace Dogs.BLL.Command;

public class CreateDogCommandHandler : IRequestHandler<CreateDogCommand, DogDto>
{
    private IUnitOfWork _unitOfWork;
    private IMapper _mapper;

    public CreateDogCommandHandler(IUnitOfWork unit, IMapper mapper)
    {
        _unitOfWork = unit;
        _mapper = mapper;
    }
    public async Task<DogDto> Handle(CreateDogCommand request, CancellationToken cancellationToken)
    {
        var entity = _mapper.Map<Dog>(request.Dto);
        if (await _unitOfWork.Dogs.GetByNameAsync(request.Dto.Name) != null)
        {
            throw new InvalidDataException("This name already exist");
        }
        
        var result = await _unitOfWork.Dogs.CreateDogAsync(entity);
            
        await _unitOfWork.SaveAsync();

        return _mapper.Map<DogDto>(result);

        
    }
}