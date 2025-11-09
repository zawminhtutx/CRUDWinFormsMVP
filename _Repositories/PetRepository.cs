using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CRUDWinFormsMVP.Models;
using Microsoft.Data.SqlClient;

namespace CRUDWinFormsMVP._Repositories
{
    public class PetRepository : BasicRepository, IPetRepository
    {

        //Constructor
        public PetRepository(string connectionString) 
        {
            this.connectionString = connectionString;
        }
        //Methods
        public void Add(PetModel petModel)
        {
            using (var connectin = new SqlConnection(connectionString)) 
            using(var command = new SqlCommand())
            
            { 
                connectin.Open();
                command.Connection = connectin;
                command.CommandText = "insert into Pet values (@name, @type, @colour)";
                command.Parameters.Add("@name", SqlDbType.NVarChar).Value = petModel.Name;
                command.Parameters.Add("@type", SqlDbType.NVarChar).Value = petModel.Type;
                command.Parameters.Add("@colour", SqlDbType.NVarChar).Value = petModel.Colour;
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connectin = new SqlConnection(connectionString))
            using (var command = new SqlCommand())

            {
                connectin.Open();
                command.Connection = connectin;
                command.CommandText = "delete from Pet where Pet_Id=@id";
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                
                command.ExecuteNonQuery();
            }
        }

        public void Edit(PetModel petModel)
        {
            using (var connectin = new SqlConnection(connectionString))
            using (var command = new SqlCommand())

            {
                connectin.Open();
                command.Connection = connectin;
                command.CommandText = @"update Pet set Pet_Name= @name, Pet_Type= @type, Pet_Colour= @colour where Pet_Id= @id";
                command.Parameters.Add("@name", SqlDbType.NVarChar).Value = petModel.Name;
                command.Parameters.Add("@type", SqlDbType.NVarChar).Value = petModel.Type;
                command.Parameters.Add("@colour", SqlDbType.NVarChar).Value = petModel.Colour;
                command.Parameters.Add("@id", SqlDbType.Int).Value = petModel.Id;
                command.ExecuteNonQuery();
            }
        }

        public IEnumerable<PetModel> GetAll()
        {
            var petList = new List<PetModel>();
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = "SELECT * FROM Pet Order by Pet_Id desc";
                using(var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var petModel = new PetModel();
                        {
                            petModel.Id = (int)reader[0];
                            petModel.Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1) ?? string.Empty;
                            petModel.Type = reader.IsDBNull(2) ? string.Empty : reader.GetString(2) ?? string.Empty;
                            petModel.Colour = reader.IsDBNull(3) ? string.Empty : reader.GetString(3) ?? string.Empty;
                            petList.Add(petModel);
                        };
                    } 
                
                }
            }
            return petList;
        }

        public IEnumerable<PetModel> GetByValue(string value)
        {
            var petList = new List<PetModel>();
            int petId = int.TryParse(value, out _) ? Convert.ToInt32(value) : 0;
            string petName = value;
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand())
            {
                connection.Open();
                command.Connection = connection;
                command.CommandText = @"SELECT * FROM Pet where Pet_Id=@id or Pet_Name like @name+'%' Order by Pet_Id desc";
                command.Parameters.Add("@id", SqlDbType.Int).Value = petId;
                command.Parameters.Add("@name", SqlDbType.NVarChar).Value = petName;
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var petModel = new PetModel();
                        {
                            petModel.Id = (int)reader[0];
                            petModel.Name = reader.IsDBNull(1) ? string.Empty : reader.GetString(1) ?? string.Empty;
                            petModel.Type = reader.IsDBNull(2) ? string.Empty : reader.GetString(2) ?? string.Empty;
                            petModel.Colour = reader.IsDBNull(3) ? string.Empty : reader.GetString(3) ?? string.Empty;
                            petList.Add(petModel);
                        }
                        ;
                    }

                }
            }
            return petList;
        }
    }
}
