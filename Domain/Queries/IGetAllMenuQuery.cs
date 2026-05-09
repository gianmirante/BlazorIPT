using Domain.Models;
using System.Collections.Generic;

namespace Domain.Queries
{
    public interface IGetAllMenuQuery
    {
        IEnumerable<MenuModel> Execute();
    }
}
