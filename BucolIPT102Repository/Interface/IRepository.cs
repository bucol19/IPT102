using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;

namespace BucolIPT102Repository.Interface
{
	public interface IRepository<A>
	{
		Task<IEnumerable<A>> DisplayAllAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);

		Task<A> DisplayByIdAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);

		Task<bool> CreateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);
		Task<bool> UpdateAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);
		Task<bool> DeleteAsync(
			string connectionString,
			string procedureName,
			DynamicParameters parameters = null
			);

	}
}
