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
    public class GetProductsByBrandQueryHandler : IRequestHandler<GetProductsByBrandQuery, IList<ProductResponseDto>>
    {
        readonly IProductRepository _ProductRepository;
        readonly IMapper _Mapper;
        public GetProductsByBrandQueryHandler(IProductRepository productRepository, IMapper mapper)
        {
            _ProductRepository = productRepository;
            _Mapper = mapper;
        }
        public async Task<IList<ProductResponseDto>> Handle(GetProductsByBrandQuery request, CancellationToken cancellationToken)
        {
            var products = await _ProductRepository.GetProductsByBrandAsync(request.BrandName);
            var productDtos = _Mapper.Map<IList<ProductResponseDto>>(products);
            return productDtos;
        }
    }
}
