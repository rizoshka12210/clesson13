// var user1 = new RegularUser("Alex");
// var user2 = new Influencer("Maria");
// user1.ViewActivity();
// user2.ViewActivity();

// class User
// {
//     public string Name {get;set;}

//     public User(string name)
//     {
//         Name = name;
//     }

//     public virtual void ViewActivity()
//     {
//         Console.WriteLine("User is viewing activity.");
//     }
// }

// class RegularUser : User
// {
//     public RegularUser(string name) : base(name)
//     {
//     }

//     public override void ViewActivity()
//     {
//         Console.WriteLine(Name + " can view only his own activity.");
//     }
// }

// class Influencer : User
// {
//     public Influencer(string name) : base(name)
//     {
//     }

//     public override void ViewActivity()
//     {
//         Console.WriteLine(Name + " can view followers activity.");
//     }
// }


//2
// var photo1 = new Photo();
// var photo2 = new ProcessedPhoto();
// photo1.Display();
// photo2.Display();
// class Photo
// {
//     public virtual void Display()
//     {
//         System.Console.WriteLine("This is your photo");
//     }
// }

// class ProcessedPhoto: Photo
// {
//     public override void Display()
//     {
//         System.Console.WriteLine("This is your photo with filters");
//     }
// }


//3
// var user = new UserAccount("alex123");
// var business = new BusinessAccount("shop_page");
// user.Login();
// user.ShowAccountType();
// business.Login();
// business.ShowAccountType();
//
// abstract class Account
// {
//     public string Username;

//     public Account(string username)
//     {
//         Username = username;
//     }

//     public void Login()
//     {
//         Console.WriteLine(Username + " logged in.");
//     }

//     public abstract void ShowAccountType();
// }

// class UserAccount : Account
// {
//     public UserAccount(string username) : base(username)
//     {
//     }

//     public override void ShowAccountType()
//     {
//         Console.WriteLine(Username + " is a regular user account.");
//     }
// }

// class BusinessAccount : Account
// {
//     public BusinessAccount(string username) : base(username)
//     {
//     }

//     public override void ShowAccountType()
//     {
//         Console.WriteLine(Username + " is a business account.");
//     }
// }

//4
// var photo = new Photo();
// var video = new Video();
// photo.Publish();
// video.Publish();
// abstract class Publication
// {
//     public abstract void Publish();
// }

// class Photo : Publication
// {
//     public override void Publish()
//     {
//         System.Console.WriteLine("This is photo of your publish");
//     }
// }

// class Video : Publication
// {
//     public override void Publish()
//     {
//         System.Console.WriteLine("This is video of your publish");
//     }
// }


//homework
//1
// Person[] people = new Person[3];
// Console.Write("Enter name of student 1: ");
// string? name1 = Console.ReadLine();
// people[0] = new Student(name1);

// Console.Write("Enter name of student 2: ");
// string? name2 = Console.ReadLine();
// people[1] = new Student(name2);

// Console.Write("Enter name of teacher: ");
// string? name3 = Console.ReadLine();
// people[2] = new Teacher(name3);

// ((Teacher)people[2]).Explain();
// ((Student)people[0]).Study();
// ((Student)people[1]).Study();
// class Person
// {
//     public string Name { get; set; }
//     public Person(string name)
//     {
//         Name = name;
//     }
//     public override string ToString()
//     {
//         return "Name:" + Name;
//     }
// }

// class Student : Person
// {
//     public Student(string name) : base(name)
//     {
//     }

//     public void Study()
//     {
//         Console.WriteLine("The student is studying");
//     }
// }

// class Teacher : Person
// {
//     public Teacher(string name) : base(name)
//     {
//     }

//     public void Explain()
//     {
//         Console.WriteLine("The teacher is explaining");
//     }
// }


//2
// PhotoBook book1 = new PhotoBook();
// Console.WriteLine("Default photo book pages: " + book1.GetNumberPages());

// PhotoBook book2 = new PhotoBook(24);
// Console.WriteLine("Custom photo book pages: " + book2.GetNumberPages());

// BigPhotoBook bigBook = new BigPhotoBook();
// Console.WriteLine("Big photo book pages: " + bigBook.GetNumberPages());


// class PhotoBook
// {
//     private int numPages;
//     public PhotoBook()
//     {
//         numPages = 16;
//     }
//     public PhotoBook(int pages)
//     {
//         numPages = pages;
//     }
//     public int GetNumberPages()
//     {
//         return numPages;
//     }
// }
// class BigPhotoBook : PhotoBook
// {
//     public BigPhotoBook() : base(64)
//     {
//     }
// }


//3
// var dog = new Dog("Sobaka");
// dog.GetName();
// dog.Eat();
// abstract class Animal
// {
//     public string Name{get;set;}
//     public Animal(string name)
//     {
//         Name = name;
//     }
//     public void Setname(string name)
//     {
//         Name = name;
//         System.Console.WriteLine("Name:" + name);
//     }
//     public void GetName()
//     {
//         System.Console.WriteLine("Your name of dog is: "+ Name);
//     }
//     public abstract void Eat();
// }

// class Dog : Animal
// {
//     public Dog(string name) : base(name)
//     {
//     }
//     public override void Eat()
//     {
//         System.Console.WriteLine("The dog is eating");
//     }
// }