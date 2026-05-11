using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FeitoDosFez.Context;
using FeitoDosFez.Models;
using FeitoDosFez.Repositories;

namespace FeitoDosFez.Repositories
{
    public class FezRepository 
    {
        private readonly QuemFezFezContext _context;

        public  FezRepository (QuemFezFezContext context)
        {
            _context = context;
        }   

        public List<Fez> ObterFeitos()
        {
            return _context.Fez.ToList();
        }
        
        
    }
}