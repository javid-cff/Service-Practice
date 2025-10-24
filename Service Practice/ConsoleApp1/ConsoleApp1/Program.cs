UserService userService = new UserService();

userService.GetAll();

User newUser = new User(6, "Aysel", "aysel@gmail.com");
userService.CreateUser(newUser);

userService.GetAll();

User found = userService.GetById(3);
if (found != null)
    Console.WriteLine($"GetById tapdi: Id = {found.Id}, Name = {found.Name}, Email = {found.Email}");
else
    Console.WriteLine($"GetById: Istifadeci tapilmadi.");

Console.WriteLine();
userService.Delete(2);

userService.GetAll();

public class User 
{
    public int Id;
    public string Name;
    public string Email;

    public User(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }


}

public class UserService 
{
    private User[] users;
    public UserService() 
    {
        users = new User[]
        {
            new User(1, "Cavid", "cavid@gmail.com"),
            new User(2, "Qabil", "qabil@gmail.com"),
            new User(3, "Ramil", "ramil@gmail.com"),
            new User(4, "Samil", "samil@gmail.com"),
            new User(5, "Kamil", "kamil@gmail.com")
        };
    
    }

    public void CreateUser(User user) 
    {
        for (int i = 0; i < users.Length; i++)
        { 
            if (users[i].Id == user.Id) 
            {
                Console.WriteLine($"Bu id ile user artiq movcuddur: {user.Id}");
                return;
            }
        }

        Array.Resize(ref users, users.Length + 1);
        users[users.Length - 1] = user;
    
    }

    public User GetById(int id) 
    {
        bool found = false;
        for (int i = 0; i < users.Length; i++) 
        {
            if (users[i].Id == id) 
                return users[i];
        }

        return null;
    }

    public void GetAll() 
    {
        Console.WriteLine("Butun istifadeciler: ");

        for (int i = 0; i < users.Length; i++) 
        {
            Console.WriteLine($"Id = {users[i].Id}, Name = {users[i].Name}, Email = {users[i].Email}");
        }
        Console.WriteLine();
    }

    public void Delete(int id) 
    {

        int index = -1;

        for (int i = 0; i < users.Length; i++) 
        {
            if ( users[i].Id == id) 
            {
                index = i;
                break;
            }
        }

        if (index == -1) 
        {
            Console.WriteLine($"Id {id} tapilmadi, silinmedi.");
        }

        User[] newUsers = new User[users.Length - 1];
        int j = 0;

        for (int i = 0; i < users.Length; i++) 
        {
            if (i == index) 
            {
                continue;
            }
            newUsers[j] = users[i]; 
            j++;
        }

        users = newUsers;
        Console.WriteLine($"Id {id} olan istifadeci silindi.");
    }



}