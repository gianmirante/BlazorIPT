using Domain.Commands;
using Framework.Repository;
using MenuWpf.Framework.Data;

namespace Framework.Commands
{
    public class DeleteMenuCommand : IDeleteMenuCommand
    {
        private readonly IMenuRepository _repository;

        public DeleteMenuCommand(IMenuRepository repository)
        {
            _repository = repository;
        }

        public void Execute(int id)
        {
            _repository.DeleteMenu(id);
        }
    }
}
