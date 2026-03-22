using FirstProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FirstProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CRUDController : ControllerBase
    {
        private readonly ContactDbContext _context;
        public CRUDController(ContactDbContext contactDb)
        {
            _context = contactDb;
        }
        [HttpGet]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Contact>>> Index()
        {
            var contact = await _context.Contacts.ToListAsync();
            if (contact != null)
            {
                return Ok(contact);
            }
            return NotFound();
        }
        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Contact>> Store(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                BadRequest(ModelState);
            }
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Data Created SuccessFully",
                data = contact
            });
        }
        [HttpGet("{id}")]
        [Authorize]
        public async Task<ActionResult<Contact>> Getcontactbyid(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact != null)
            {
                return contact;
            }
            return NotFound();
        }
        [HttpPut]
        [Authorize]
        public async Task<ActionResult<Contact>> updatecontact(Contact contact, int id)
        {
            if (!ModelState.IsValid)
            {
                BadRequest(ModelState);
            }
            var contacts = await _context.Contacts.FindAsync(id);
            if (contacts != null)
            {
                contacts.Name = contact.Name;
                contacts.Email = contact.Email;
                contacts.PhoneNumber = contact.PhoneNumber;
                await _context.SaveChangesAsync();
                return Ok(new
                {
                    message = "Data Updated Successfully",
                    data = contacts
                });
            }
            return NotFound();
        }
        [HttpDelete]
        [Authorize]
        public async Task<ActionResult<Contact>> percontactdelete(int id)
        {
            var contacts = await _context.Contacts.FindAsync(id);
            if (contacts != null)
            {
                _context.Contacts.Remove(contacts);
                await _context.SaveChangesAsync();
                return Ok("Data Deleted Successfully");
            }
            return NotFound();
        }
    }
}
