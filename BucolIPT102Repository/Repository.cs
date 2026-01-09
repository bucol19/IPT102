using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using BucolIPT102Repository.Interface;

namespace BucolIPT102Repository
{
	public class Repository<A> : IRepository<A>
	{
		public async Task<IEnumerable<A>> DisplayAllAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			return await sqlConnection.QueryAsync<A>(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			
		}
		public async Task<A> DisplayByIdAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			return await sqlConnection.QueryFirstOrDefault(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			
		}
		public async Task<bool> CreateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			var result = await sqlConnection.ExecuteAsync(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			return result > 0;
		}

		public async Task<bool> UpdateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			var result = await sqlConnection.ExecuteAsync(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			return result > 0;
		}

		public async Task<bool> DeleteAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			)
		{
			using SqlConnection sqlConnection = new SqlConnection(connectionString);
			var result = await sqlConnection.ExecuteAsync(
				procedureName,
				parameters,
				commandType: System.Data.CommandType.StoredProcedure
				);
			return result > 0;
		}
	}
}