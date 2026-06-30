using UserManagementAPI.Models;
namespace UserManagementAPI.Data;
public class UserRepository{
private readonly List<User> users=new(){new(){Id=1,Name="Alice",Email="alice@example.com",Age=25}};
public List<User> GetAll()=>users;
public User? Get(int id)=>users.FirstOrDefault(x=>x.Id==id);
public void Add(User u){u.Id=users.Count==0?1:users.Max(x=>x.Id)+1;users.Add(u);}
public bool Update(int id,User u){var e=Get(id);if(e==null)return false;e.Name=u.Name;e.Email=u.Email;e.Age=u.Age;return true;}
public bool Delete(int id){var e=Get(id);if(e==null)return false;users.Remove(e);return true;}
}