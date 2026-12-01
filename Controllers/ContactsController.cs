using API_project_in_kodologya.models;
using Microsoft.AspNetCore.Mvc;

namespace API_project_in_kodologya.Controllers
{
    [Route("api/[controller]")]

    public class ContactsController : Controller
    {
      
        public static List<Contact> Contacts = new()
        {
            new Contact { Id = 1, Firstname = "שולמית",Lastname="פדר", Phone = "050-575", Email = "sarah@example.com" },
            new Contact { Id = 2, Firstname = "חני",Lastname="זוננ", Phone = "052-4785", Email = "david@example.com" },
            new Contact { Id = 3, Firstname = "חיה",Lastname="אוחיון", Phone = "052-87856", Email = "david@example.com" },
            new Contact { Id = 4, Firstname = "טובה",Lastname="יערי", Phone = "052-0244725", Email = "david@example.com" }
        };

        [HttpGet]
        public ActionResult<List<Contact>> GetContacts() => Ok(Contacts);

        [HttpGet("{id:int}")]
        public ActionResult<Contact> GetContactById(int id)
        {
        
        var contact = Contacts.FirstOrDefault(c => c.Id == id);
            return contact is null ? NotFound() : Ok(contact);
        }

        [HttpPost]
        public ActionResult<Contact> AddNewUser(Contact newUser)
        {
            if (newUser.Firstname == "" || newUser.Email == "")
            {
                return ValidationProblem("less firstname or email");
            }
            Contacts.Add(newUser);
            //await Contacts.SaveChangesAsync();
            return Ok(Contacts);
        }

        [HttpPut]
        public ActionResult <Contact> ChangeUser(Contact Update)
        {
            foreach (var contact in Contacts)
            {
                if(contact.Id == Update.Id)
                {
                    contact.Firstname = Update.Firstname;
                    contact.Lastname = Update.Lastname;
                    contact.Email = Update.Email;
                    contact.Phone = Update.Phone;
                    return Ok(contact);
                }
            }
            return ValidationProblem("id not found");
        }

        [HttpDelete]
        public ActionResult<Contact> deleteUser(int id)
        {
            foreach (var contact in Contacts)
            {
                if (contact.Id == id)
                {
                    Contacts.Remove(contact);
                    return Ok(contact);
                }
            }
            return ValidationProblem("id not found");
        }

    }
}
