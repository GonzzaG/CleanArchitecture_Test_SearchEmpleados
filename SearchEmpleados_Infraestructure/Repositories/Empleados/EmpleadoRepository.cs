using Microsoft.EntityFrameworkCore;
using SearchEmpleados_Application.Common.DTOs;
using SearchEmpleados_Application.Empleados.DTOs;
using SearchEmpleados_Application.Empleados.Repositories;
using SearchEmpleados_Domain.Entidades;
using SearchEmpleados_Infraestructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SearchEmpleados_Infraestructure.Repositories.Empleados
{
    public class EmpleadoRepository : IEmpleadoRepository
    {
        private readonly AppDbContext _context;

        public EmpleadoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<EmpleadoFilterItemDto>> GetEmpleadosAsync(EmpleadoSearchFilterRequest filtro)
        {
            var query = _context.Empleado.AsNoTracking();

            #region Filtrar por nombre o email
            if (!string.IsNullOrWhiteSpace(filtro.Q))
                query = query.Where(e =>
                    filtro.Q.Contains(e.Nombre)
                    || filtro.Q.Contains(e.Email));
            #endregion

            #region Filtrar por empresa
            if (filtro.EmpresaId.HasValue && filtro.EmpresaId > 0)
                query = query.Where(e => e.EmpresaId == filtro.EmpresaId);
            #endregion

            var total = await query.CountAsync();

            #region Obtener datos extra y paginar

            var empleados = await query
                .OrderBy(e => e.Nombre)
                .ThenBy(e => e.EmpleadoId)
                .Skip((filtro.Page - 1) * filtro.PageSize)
                .Take(filtro.PageSize)
                //INNER JOIN Empresa
                .Include(e => e.Empresa)
                .Select(e => new EmpleadoFilterItemDto()
                {
                    Id = e.EmpleadoId,
                    Nombre = e.Nombre,
                    Email = e.Email,
                    EmpresaNombre = e.Empresa.NombreEmpresa,
                    // LEFT JOIN Movimiento
                    UltMovimientoFecha = e.Movimientos
                        .OrderByDescending(e => e.Fecha)
                        .Select(e => (DateTime?)e.Fecha)
                        .FirstOrDefault()
                })
                .ToListAsync();
            #endregion

            return new PagedResult<EmpleadoFilterItemDto>()
            {
                Page = filtro.Page,
                PageSize = filtro.PageSize,
                Total = total,
                Items = empleados
            };
        }

        public async Task<Empleado> AddEmpleadoAsync(Empleado empleado)
        {
            if (empleado == null)
                throw new ArgumentNullException(nameof(empleado));

            // Agregar al DbSet
            await _context.Empleado.AddAsync(empleado);

            // Guardar cambios en la base
            await _context.SaveChangesAsync();

            return empleado; // Devuelve el empleado con el Id generado
        }


    }
}
