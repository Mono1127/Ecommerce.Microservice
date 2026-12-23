using AutoMapper;
using Catalog.Application.Queries;
using Catalog.Application.Responses;
using Catalog.Core.Repositroies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers.Queries
{
    public class GetAllTypesQueryHandler : IRequestHandler<GetAllTypesQuery, IList<TypeResponseDto>>
    {
        readonly ITypeRepository _typeRepository;
        readonly IMapper _mapper;
        public GetAllTypesQueryHandler( ITypeRepository typeRepository, IMapper mapper)
        {
            _typeRepository = typeRepository;
            _mapper = mapper;
        }
        public async Task<IList<TypeResponseDto>> Handle(GetAllTypesQuery request, CancellationToken cancellationToken)
        {
           var typeList = await _typeRepository.GetAllTypesAsync();
           var typeResponseList = _mapper.Map<IList<TypeResponseDto>>(typeList);
           return typeResponseList;
        }
    }
}
