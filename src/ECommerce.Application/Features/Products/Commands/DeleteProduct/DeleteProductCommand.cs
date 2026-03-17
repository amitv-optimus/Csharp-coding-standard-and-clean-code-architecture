using MediatR;

namespace ECommerce.Application.Features.Products.Commands.DeleteProduct;

/// <summary>
/// Command to permanently deactivate (soft-delete) a product from the catalogue.
/// </summary>
/// <param name="Id">The identifier of the product to deactivate.</param>
public sealed record DeleteProductCommand(Guid Id) : IRequest;
