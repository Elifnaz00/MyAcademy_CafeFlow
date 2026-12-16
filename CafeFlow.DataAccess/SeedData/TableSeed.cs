using CafeFlow.DataAccess.Context;
using CafeFlow.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.SeedData
{
    public static class TableSeed
    {
        public static async Task SeedAsync(
            CafeFlowContext context)
        {
            var existingTableNumbers = await context.Tables
                .Select(x => x.TableNumber)
                .ToListAsync();

            var existingNumbers =
                existingTableNumbers.ToHashSet();

            var tables = new List<Table>();

            for (int i = 1; i <= 15; i++)
            {
                if (existingNumbers.Contains(i))
                {
                    continue;
                }

                int capacity;

                if (i <= 5)
                {
                    capacity = 2;
                }
                else if (i <= 12)
                {
                    capacity = 4;
                }
                else
                {
                    capacity = 6;
                }

                tables.Add(new Table
                {
                    TableNumber = i,
                    QrCode = Guid.NewGuid().ToString("N"),
                    Capacity = capacity,
                    IsActive = i != 15
                });
            }

            context.Tables.AddRange(tables);

            await context.SaveChangesAsync();
        }
    }
}