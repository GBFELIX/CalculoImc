using IMC.Data;
using IMC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IMC.Controllers
{
    public class MedidasController : Controller
    {
        private readonly IMCContext _context;

        public MedidasController(IMCContext context)
        {
            _context = context;
        }
        // GET: Medidas
        public async Task<IActionResult> Index(string searchString)
        {
            var medidas = from m in _context.Medidas
                          select m;

            if (!String.IsNullOrEmpty(searchString))
            {
                medidas = medidas.Where(s => s.Nome.Contains(searchString));
            }

            return View(await medidas.OrderByDescending(x => x.DataRegistro).ToListAsync());
        }
        // GET: Medidas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medidas = await _context.Medidas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (medidas == null)
            {
                return NotFound();
            }

            return View(medidas);
        }

        // GET: Medidas/Create
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Peso,Altura,Sexo,Torax,Cintura,Quadril,Abdomen,CoxaDireita,CoxaEsquerda,PanturrilhaDireita,PanturrilhaEsquerda,BracoDireito,BracoEsquerdo")] Medidas medidas)
        {
            if (ModelState.IsValid)
            {
                medidas.DataRegistro = DateTime.Now;
                _context.Add(medidas);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(medidas);
        }

        // GET: Medidas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medidas = await _context.Medidas.FindAsync(id);
            if (medidas == null)
            {
                return NotFound();
            }
            return View(medidas);
        }

        // POST: Medidas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,DataRegistro,Peso,Altura,Torax,Cintura,Abdomen,Sexo,Quadril,CoxaDireita,CoxaEsquerda,PanturrilhaDireita,PanturrilhaEsquerda,BracoDireito")] Medidas medidas)
        {
            if (id != medidas.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medidas);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedidasExists(medidas.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(medidas);
        }

        // GET: Medidas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medidas = await _context.Medidas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (medidas == null)
            {
                return NotFound();
            }

            return View(medidas);
        }

        // POST: Medidas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medidas = await _context.Medidas.FindAsync(id);
            if (medidas != null)
            {
                _context.Medidas.Remove(medidas);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedidasExists(int id)
        {
            return _context.Medidas.Any(e => e.Id == id);
        }
    }
}
