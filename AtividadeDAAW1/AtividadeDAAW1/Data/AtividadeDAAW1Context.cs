using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AtividadeDAAW1.Models;

namespace AtividadeDAAW1.Data
{
    public class AtividadeDAAW1Context : DbContext
    {
        public AtividadeDAAW1Context (DbContextOptions<AtividadeDAAW1Context> options)
            : base(options)
        {
        }

        public DbSet<AtividadeDAAW1.Models.Pessoa> Pessoa { get; set; } = default!;
    }
}
