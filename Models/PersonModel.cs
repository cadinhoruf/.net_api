namespace Person.Models;

public class PersonModel
{
   public Guid Id { get; init; }
   public PersonModel(string name, int age)
   {
      Id = Guid.NewGuid();
      Name = name;
      Age = age;
   }
   public string Name { get; private set; }
   public int Age { get; set; }
}
