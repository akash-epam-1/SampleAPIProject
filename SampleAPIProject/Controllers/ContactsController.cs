using Microsoft.AspNetCore.Mvc;
using SampleAPIProject.Data;
using SampleAPIProject.Models;
using SampleAPIProject.Models.Domain;

namespace SampleAPIProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly SampleDBContext dbContext;
        public ContactsController(SampleDBContext dBContext)
        {
            this.dbContext = dBContext;
        }
        [HttpGet]
        public IActionResult GetAllContacts()
        {
            var contacts = dbContext.Contacts.ToList();
            return Ok(contacts);
        }

        [HttpPost]
        public IActionResult AddContact(AddContactRequestDTO request)
        {
            var domainModelContact = new Contact
            {
                Id = new Guid(),
                Name = request.Name,
                EmailAddress = request.EmailAddress,
                Phone = request.Phone,
                Favorite = request.Favorite
            };

            dbContext.Contacts.Add(domainModelContact);
            dbContext.SaveChanges();

            return Ok(domainModelContact);
        }

        [HttpDelete]
        [Route("{id:guid}")]
        public IActionResult DeleteContact(Guid id)
        {
            var contact = dbContext.Contacts.Find(id);

            if (contact is not null)
            {
                dbContext.Contacts.Remove(contact);
                dbContext.SaveChanges();
                return Ok();
            }
            else
                return NotFound("Contact with email not found");
        }
    }
}
