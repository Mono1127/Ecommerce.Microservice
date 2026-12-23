using Catalog.Application.Commands;
using Catalog.Application.Responses;
using Catalog.Core.Repositroies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers.Commands
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        readonly IProductRepository _ProductRepository;
        public UpdateProductCommandHandler(IProductRepository productRepository)
        {
            _ProductRepository = productRepository;
        }


        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
          var productEntity = await _ProductRepository.UpdateProductAsync(new Core.Entities.Product
          {
              Id = request.Id,
              Name = request.Name,
              Description = request.Description,
              Summary = request.Summary,
              ImageFile = request.ImageFile,
              Price = request.Price,
              Brand = request.Brand,
              Type = request.Type
          });
          return productEntity;
        }
    }
}
