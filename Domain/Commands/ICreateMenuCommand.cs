using Domain.Models;

namespace Domain.Commands
{
    public interface ICreateMenuCommand
    {
        int Execute(MenuModel menu);
    }
}
