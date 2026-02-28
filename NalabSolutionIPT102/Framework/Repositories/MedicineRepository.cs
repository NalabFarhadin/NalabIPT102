using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Domain.Models;
using Framework.Data;
using System.Collections.Generic;
using System.Data;

namespace Framework.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly AppDbContext _context;

        public MedicineRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Medicine> GetAll()
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Medicine>(
                "GetAllMedicine",
                commandType: CommandType.StoredProcedure);
        }

        public IEnumerable<Medicine> Search(string keyword)
        {
            using var connection = _context.CreateConnection();
            return connection.Query<Medicine>(
                "SearchMedicine",
                new { Keyword = keyword },
                commandType: CommandType.StoredProcedure);
        }

        public void Add(Medicine medicine)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "AddMedicine",
                medicine,
                commandType: CommandType.StoredProcedure);
        }

        public void Update(Medicine medicine)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "UpdateMedicine",
                medicine,
                commandType: CommandType.StoredProcedure);
        }

        public void Delete(string id)
        {
            using var connection = _context.CreateConnection();
            connection.Execute(
                "DeleteMedicine",
                new { MedicineId = id },
                commandType: CommandType.StoredProcedure);
        }
    }
}