using FluentValidation;
using InventoryManager.Application.UseCases.Accounts.CreateAccount;
using InventoryManager.Application.UseCases.Accounts.DeleteAccount;
using InventoryManager.Application.UseCases.Accounts.ListAccounts;
using InventoryManager.Application.UseCases.Accounts.UpdateAccount;
using InventoryManager.Application.UseCases.Movements.ListMovements;
using InventoryManager.Application.UseCases.Movements.RegisterEntry;
using InventoryManager.Application.UseCases.Movements.RegisterExit;
using InventoryManager.Application.UseCases.Parameters.ListParameters;
using InventoryManager.Application.UseCases.Parameters.UpdateParameter;
using InventoryManager.Application.UseCases.Products.CreateProduct;
using InventoryManager.Application.UseCases.Products.DeleteProduct;
using InventoryManager.Application.UseCases.Products.GetProduct;
using InventoryManager.Application.UseCases.Products.ListProducts;
using InventoryManager.Application.UseCases.Products.UpdateProduct;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryManager.Application;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddApplication()
        {
            services.AddValidatorsFromAssemblyContaining<CreateAccountValidator>();

            services.AddScoped<IListAccounts, ListAccounts>();
            services.AddScoped<ICreateAccount, CreateAccount>();
            services.AddScoped<IUpdateAccount, UpdateAccount>();
            services.AddScoped<IDeleteAccount, DeleteAccount>();

            services.AddScoped<IListProducts, ListProducts>();
            services.AddScoped<IGetProduct, GetProduct>();
            services.AddScoped<ICreateProduct, CreateProduct>();
            services.AddScoped<IUpdateProduct, UpdateProduct>();
            services.AddScoped<IDeleteProduct, DeleteProduct>();

            services.AddScoped<IRegisterEntry, RegisterEntry>();
            services.AddScoped<IRegisterExit, RegisterExit>();
            services.AddScoped<IListMovements, ListMovements>();

            services.AddScoped<IListParameters, ListParameters>();
            services.AddScoped<IUpdateParameter, UpdateParameter>();

            return services;
        }
    }
}
