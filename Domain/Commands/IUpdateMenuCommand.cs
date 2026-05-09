using Domain.Models;

namespace Domain.Commands
{
    public interface IUpdateMenuCommand
    {
        void Execute(MenuModel menu);
    }
}
