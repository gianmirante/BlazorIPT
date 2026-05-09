using Domain.Models;
using System.Collections.Generic;

namespace Framework.Repository
{
    public interface IMenuRepository
    {
        int CreateMenu(MenuModel menu);
        IEnumerable<MenuModel> GetAllMenus();
        IEnumerable<MenuModel> SearchMenus(string searchTerm);
        void UpdateMenu(MenuModel menu);
        void DeleteMenu(int id);

    }
}
