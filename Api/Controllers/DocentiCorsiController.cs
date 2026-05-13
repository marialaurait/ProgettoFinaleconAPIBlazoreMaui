using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Api.Data;
using DatiCondivisi.Models;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocentiCorsiController : ControllerBase
    {
        private readonly ScuolaDbContext _context;

        public DocentiCorsiController(ScuolaDbContext context)
        {
            _context = context;
        }

        // GET: api/DocentiCorsi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DocentiCorsi>>> GetDocentiCorsi()
        {
            return await _context.DocentiCorsi.ToListAsync();
        }

        // GET: api/DocentiCorsi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DocentiCorsi>> GetDocentiCorsi(int id)
        {
            var docentiCorsi = await _context.DocentiCorsi.FindAsync(id);

            if (docentiCorsi == null)
            {
                return NotFound();
            }

            return docentiCorsi;
        }

        // PUT: api/DocentiCorsi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDocentiCorsi(int id, DocentiCorsi docentiCorsi)
        {
            if (id != docentiCorsi.DocenteCorsoId)
            {
                return BadRequest();
            }

            _context.Entry(docentiCorsi).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DocentiCorsiExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/DocentiCorsi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<DocentiCorsi>> PostDocentiCorsi(DocentiCorsi docentiCorsi)
        {
            _context.DocentiCorsi.Add(docentiCorsi);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDocentiCorsi", new { id = docentiCorsi.DocenteCorsoId }, docentiCorsi);
        }

        // DELETE: api/DocentiCorsi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDocentiCorsi(int id)
        {
            var docentiCorsi = await _context.DocentiCorsi.FindAsync(id);
            if (docentiCorsi == null)
            {
                return NotFound();
            }

            _context.DocentiCorsi.Remove(docentiCorsi);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DocentiCorsiExists(int id)
        {
            return _context.DocentiCorsi.Any(e => e.DocenteCorsoId == id);
        }
    }
}
