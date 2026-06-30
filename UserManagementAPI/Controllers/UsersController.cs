using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;using UserManagementAPI.Models;
namespace UserManagementAPI.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UsersController:ControllerBase{
private readonly UserRepository repo;
public UsersController(UserRepository r){repo=r;}
[HttpGet] public IActionResult Get()=>Ok(repo.GetAll());
[HttpGet("{id}")] public IActionResult Get(int id)=>repo.Get(id)is User u?Ok(u):NotFound();
[HttpPost] public IActionResult Post(User u){if(!ModelState.IsValid)return BadRequest(ModelState);repo.Add(u);return CreatedAtAction(nameof(Get),new{id=u.Id},u);}
[HttpPut("{id}")] public IActionResult Put(int id,User u){if(!ModelState.IsValid)return BadRequest(ModelState);return repo.Update(id,u)?NoContent():NotFound();}
[HttpDelete("{id}")] public IActionResult Delete(int id)=>repo.Delete(id)?NoContent():NotFound();
}