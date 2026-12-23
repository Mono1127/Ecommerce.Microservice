using AutoMapper;
using Catalog.Application.Commands;
using Catalog.Application.Responses;
using Catalog.Core.Repositroies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers.Commands
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductResponseDto>
    {
        readonly IProductRepository _ProductRepository;
        readonly IMapper _Mapper;
        public CreateProductCommandHandler( IProductRepository productRepository, IMapper mapper)
        {
            _ProductRepository = productRepository;
            _Mapper = mapper;
        }
        public async Task<ProductResponseDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var ProductEntity = _Mapper.Map<Core.Entities.Product>(request);
            var createdProduct = await _ProductRepository.CreateProductAsync(ProductEntity);
            var ProductResponse = _Mapper.Map<ProductResponseDto>(createdProduct);
            return ProductResponse; 
        }
    }
}
