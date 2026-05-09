using Domain.Commands;
using Domain.Models;
using Framework.Repository;
using MenuWpf.Framework.Data;

namespace Framework.Commands
{
    public class CreateMenuCommand : ICreateMenuCommand
    {
        private readonly IMenuRepository _repository;

        public CreateMenuCommand(IMenuRepository repository)
        {
            _repository = repository;
        }

        public int Execute(MenuModel menu)
        {
            return _repository.CreateMenu(menu);
        }
    }
}
