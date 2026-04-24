using Microsoft.EntityFrameworkCore;
using RestautAppFinal.DTOs;
using RestautAppFinal.Models;
using RestautAppFinal.Services.ServiceInterface;
using System.Data;

namespace RestautAppFinal.Services.ServiceImpl
{
    public class TableService : ITableService
    {
        private readonly RestautDb2Context _context;

        public TableService(RestautDb2Context context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TableDto>> GetAllTablesAsync()
            => (await _context.Tables.ToListAsync()).Select(DtoMapper.ToDto).ToList();

        public async Task<TableDto?> GetTableAsync(int tableNum)
        {
            var table = await _context.Tables.FindAsync(tableNum);
            return table == null ? null : DtoMapper.ToDto(table);
        }

        public async Task<TableDto> CreateTableAsync(TableDto dto)
        {
            if (await _context.Tables.AnyAsync(t => t.TableNum == dto.TableNum))
                throw new InvalidOperationException("Cette table existe déjà.");

            var table = new Table
            {
                TableNum = dto.TableNum,
                Isavailable = true,
                UserId = null 
            };

            _context.Tables.Add(table);
            await _context.SaveChangesAsync();
            return DtoMapper.ToDto(table);
        }

        public async Task<TableDto?> UpdateTableAvailabilityAsync(int tableNum, bool isAvailable)
        {
            var table = await _context.Tables.FindAsync(tableNum);
            if (table == null) return null;

            if (table.UserId == null) isAvailable = true;

            table.Isavailable = isAvailable;
            if (isAvailable)
                table.UserId = null;


            await _context.SaveChangesAsync();
            return DtoMapper.ToDto(table);
        }

        public async Task<bool> DeleteTableAsync(int tableNum)
        {
            var table = await _context.Tables.FindAsync(tableNum);
            if (table == null) return false;

            _context.Tables.Remove(table);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsTableAvailableAsync(int tableNum)
        {
            var table = await _context.Tables.FindAsync(tableNum);
            return table != null && table.Isavailable;
        }

        public async Task<TableDto?> ReserveTableAsync(int tableNum, int userId)
        {
            var table = await _context.Tables.FindAsync(tableNum);
            if (table == null || !table.Isavailable)
                return null;

            table.Isavailable = false;
            table.UserId = userId;

            await _context.SaveChangesAsync();
            return DtoMapper.ToDto(table);
        }

        public async Task<TableDto?> ReleaseTableAsync(int tableNum, int userId)
        {
            var table = await _context.Tables.FindAsync(tableNum);

            if (table == null || table.UserId != userId)
                return null;

            table.Isavailable = true;
            table.UserId = null; 

            await _context.SaveChangesAsync();
            return DtoMapper.ToDto(table);
        }


        public async Task<TableDto?> ReserveFirstAvailableTableAsync(int userId)
        {
            await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

            var table = await _context.Tables
                .Where(t => t.Isavailable)
                .OrderBy(t => t.TableNum)
                .FirstOrDefaultAsync();

            if (table == null)
            {
                await tx.RollbackAsync();
                return null;
            }

            table.Isavailable = false;
            table.UserId = userId;

            await _context.SaveChangesAsync();
            await tx.CommitAsync();

            return DtoMapper.ToDto(table);
        }

        public async Task<List<TableDto>> GetTablesForUserAsync(int userId)
        {
            var tables = await _context.Tables
        .AsNoTracking()
        .Where(t => t.UserId == userId)
        .OrderBy(t => t.TableNum)
        .ToListAsync();

            return tables.Select(DtoMapper.ToDto).ToList();
        }

        public async Task<List<TableDto>> GetAvailableTablesAsync()
        {
            var tables = await _context.Tables
                .AsNoTracking()
                .Where(t => t.Isavailable)
                .OrderBy(t => t.TableNum)
                .ToListAsync();

            return tables.Select(DtoMapper.ToDto).ToList();
        }


    }
}
