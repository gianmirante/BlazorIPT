using Domain.Models;
using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Framework.Repository
{
    public class MenuRepository : IMenuRepository
    {
        private readonly string _connectionString;

        public MenuRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int CreateMenu(MenuModel menu)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("CreateMenu", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Code", menu.Code);
                cmd.Parameters.AddWithValue("@Name", menu.Name);
                cmd.Parameters.AddWithValue("@Price", menu.Price);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public IEnumerable<MenuModel> GetAllMenus()
        {
            var menus = new List<MenuModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("GetAllMenu", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {


                        menus.Add(new MenuModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Code = reader["Code"].ToString(),
                            Name = reader["Name"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),

                        });
                    }
                }
            }

            return menus;
        }

        public IEnumerable<MenuModel> GetAllMenu()
        {
            return GetAllMenus();
        }

        public IEnumerable<MenuModel> SearchMenus(string searchTerm)
        {
            var menus = new List<MenuModel>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SearchMenu", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);

                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        menus.Add(new MenuModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Code = reader["Code"].ToString(),
                            Name = reader["Name"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"]),

                        });
                    }
                }
            }

            return menus;
        }

        public void UpdateMenu(MenuModel menu)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("UpdateMenu", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", menu.Id);
                cmd.Parameters.AddWithValue("@Code", menu.Code);
                cmd.Parameters.AddWithValue("@Name", menu.Name);
                cmd.Parameters.AddWithValue("@Price", menu.Price);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteMenu(int id)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("DeleteMenu", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
