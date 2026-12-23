using Catalog.Application.Commands;
using Catalog.Core.Repositroies;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace Catalog.Application.Handlers.Commands
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        readonly IProductRepository _ProductRepository;
        public DeleteProductCommandHandler(IProductRepository productRepository)
        {
            _ProductRepository = productRepository;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
             return await _ProductRepository.DeleteProductAsync(request.Id);
            
        }
    }
}
