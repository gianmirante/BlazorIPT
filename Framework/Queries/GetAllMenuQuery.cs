using Domain.Models;
using Domain.Queries;
using Framework.Repository;
using MenuWpf.Framework.Data;
using System.Collections.Generic;

namespace Framework.Queries
{
    public class GetAllMenuQuery : IGetAllMenuQuery
    {
        private readonly IMenuRepository _repository;

        public GetAllMenuQuery(IMenuRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<MenuModel> Execute()
        {
            return _repository.GetAllMenus();
        }
    }
}
