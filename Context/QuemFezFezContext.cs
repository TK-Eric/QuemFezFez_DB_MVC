using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FeitoDosFez.Models;
using Microsoft.EntityFrameworkCore;



namespace FeitoDosFez.Context
{

    public class QuemFezFezContext : DbContext
    {
        public QuemFezFezContext ( DbContextOptions <QuemFezFezContext> options) : base(options){}

        public DbSet <Fez> Fez {get; set;}

    }
}