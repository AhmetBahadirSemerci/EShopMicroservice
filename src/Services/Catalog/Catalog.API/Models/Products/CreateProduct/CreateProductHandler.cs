using BuildingBlocks.CQRS;
using MediatR;

namespace Catalog.API.Models.Products.CreateProduct;
public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price)
:ICommand<CreateProductResult>;

public record CreateProductResult(Guid Id);
internal class CreateProductCommandHandler :ICommandHandler<CreateProductCommand, CreateProductResult>
{
    public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        //create product entitiy from comend object 
        //save to database
        //return CreatProductResult result 

        var product = new Product()
        {
            Name=command.Name,
            Category=command.Category,
            Description=command.Description,
            ImageFile=command.ImageFile,
            Price=command.Price
        };
        
        //save to database 
        //return result 

        return new CreateProductResult(Guid.NewGuid());

    }
}

