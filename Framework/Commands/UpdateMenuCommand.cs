using Domain.Commands;
using Domain.Models;
using Framework.Repository;
using MenuWpf.Framework.Data;

namespace Framework.Commands
{
    public class UpdateMenuCommand : IUpdateMenuCommand
    {
        private readonly IMenuRepository _repository;

        public UpdateMenuCommand(IMenuRepository repository)
        {
            _repository = repository;
        }

        public void Execute(MenuModel menu)
        {
            _repository.UpdateMenu(menu);
        }
    }
}
