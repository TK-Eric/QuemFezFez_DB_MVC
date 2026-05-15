using FeitoDosFez.Context;
using FeitoDosFez.Models;

namespace FeitoDosFez.Repositories
{
    public class FezRepository
    {
        private readonly QuemFezFezContext _context;

        public FezRepository(QuemFezFezContext context)
        {
            _context = context;
        }

        public List<Fez> ObterFeitos()
        {
            return _context.Fez.ToList();
        }

        public void Adicionar(Fez f)
        {
            _context.Fez.Add(f);
            _context.SaveChanges();
        }

        public void Remover(int id)
        {
            var fez = _context.Fez.Find(id);
            if (fez != null)
            {
                _context.Fez.Remove(fez);
                _context.SaveChanges();
            }
        }
    }
}
