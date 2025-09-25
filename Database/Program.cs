using Database;
using Database.Models;
using Microsoft.EntityFrameworkCore;

using (BlagochinnyyContext db = new BlagochinnyyContext())
{
    Country Russia = new Country {Name = "Россия"};
    Country USA = new Country { Name = "США" };
   
    db.Country.Add(Russia);
    db.Country.Add(USA);
    db.SaveChanges();

    Company c1 = new Company();
    c1.IdCountry = db.Country.FirstOrDefault(p=>p.Name == "Россия")!.IdCountry;
    c1.Name = "Рога и Копыта";
    db.Companies.Add(c1);

    Company c2 = new Company();
    c2.IdCountry = db.Country.FirstOrDefault(p => p.Name == "США")!.IdCountry;
    c2.IdCountry = USA.IdCountry;
    c2.Name = "Копыта и Рога";
    db.Companies.Add(c2);

    db.SaveChanges();

}

//using (BlagochinnyyContext db = new BlagochinnyyContext())
//{
//    List<Company> CompanyList = db.Companies.ToList();
//    foreach (Company company in CompanyList)
//    {
//        Console.WriteLine(company.IdCompany+" "+company.Name); ;
//    }
//}

//using (BlagochinnyyContext db = new BlagochinnyyContext())
//{
//    List<string> CompanyList = db.Companies.Select(p=>p.Name).ToList();
//    foreach (string company in CompanyList)
//    {
//        Console.WriteLine(company.IdCompany + " " + company.Name); ;
//    }
//}


using (BlagochinnyyContext db = new BlagochinnyyContext())
{
    //User user1 = new User();
    //user1.Name = "VasyaTest";
    //user1.IdCompany = 1;

    //User user2 = new User();
    //user2.Name = "DimaTest";
    //user2.IdCompany = 2;

    //db.Users.Add(user1);
    //db.Users.Add(user2);
    //db.SaveChanges();

    ///1 способ
    List<User> UserList = db.Users.Where(p => p.IdCompany == 1).ToList();
    foreach (User company in UserList)
    {
        Console.WriteLine(company.Name); ;
    }

    /////2 способ
    var users = (from user in db.Users where user.IdCompany == 1 select user).ToList();
    foreach (User company in UserList)
    {
        Console.WriteLine(company.Name); ;
    }

    ///1 способ "Like"
    var like1 = db.Users.Where(p=>EF.Functions.Like(p.Name,"_i%"));
    foreach (User l in like1)
    {
        Console.WriteLine(l.Name); ;
    }

    ///2 способ like
    var like2 = from u in db.Users where EF.Functions.Like(u.Name , "_i%") select u;
    foreach (User l2 in like2)
    {
        Console.WriteLine(l2.Name); ;
    }

    //Find//FindAsync - для выборки одного объекта
    User? user3 = db.Users.Find(1);
    Console.WriteLine(user3.Name);

    //first//firstOrDefault//FirstAsync//firstorDefaultAsync - Альтернатива Find
    User? user2 = db.Users.FirstOrDefault(p => p.IdUser == 3)?? new User();
    Console.WriteLine(user2!.Name);

}

//Сортировка
using (BlagochinnyyContext db = new BlagochinnyyContext())
{
    //1 
    var user1 = db.Users.OrderBy(p => p.IdCompany);
    foreach (User u in user1)
    {
        Console.WriteLine(u.Name); ;
    }
    //2
    var user2 = from u in db.Users orderby u.IdCompany select u;
    foreach (User u in user2)
    {
        Console.WriteLine(u.Name);
    }
    //3 по убыванию
    var user3 = db.Users.OrderByDescending(p => p.IdCompany);
    foreach (User u in user3)
    {
        Console.WriteLine(u.Name); ;
    }

    //сортировкуа по нескольким критериям
    var user4 = db.Users.OrderBy(p => p.IdCompany).ThenBy(p=>p.IdUser);
    foreach (User u in user4)
    {
        Console.WriteLine(u.Name);
    }

    //соединение таблиц 1
    var users5 = db.Users.Join(db.Companies, u => u.IdCompany, c => c.IdCompany, (u, c) => new { Name = u.Name, Company = c.Name });
    foreach (var u in users5)
    {
        Console.WriteLine(u.Name + " " + u.Company);
    }
    //соединение таблиц 2
    var users6 =  from u in db.Users join c in db.Companies on u.IdCompany equals c.IdCompany select new {Id = u.IdUser , Name = u.Name , Company = c.Name};
    foreach (var u in users6)
    {
        Console.WriteLine(u.Id+" "+u.Name + " " + u.Company);
    }

    //соединение трех таблиц
    var users7 = from u in db.Users
                 join company in db.Companies on u.IdCompany equals company.IdCompany
                 join country in db.Country on company.IdCountry equals country.IdCountry
                 select new
                 {
                     Name = u.Name,
                     Company = company.Name,
                     Country = country.Name,
                     Age = u.Age
                 };
    foreach (var u in users7)
    {
        Console.WriteLine(u.Country + " " + u.Name + " " + u.Company + " " + u.Age);
    }

    //Группировка
    //1 способ
    var groups1 = from u in db.Users
                  group u by u.IdCompany into g
                  select new
                  {
                      g.Key,
                      Count = g.Count()
                  };
    foreach (var u in groups1)
    {
        Console.WriteLine(u.Key + " " + u.Count);
    }
    //2 способ
    var groups2 = db.Users.GroupBy(u => u.IdCompany).
        Select(g => new
        {
            g.Key,
            Count = g.Count()
        });
    foreach (var u in groups1)
    {
        Console.WriteLine(u.Key + " " + u.Count);
    }
    //Агрегатные операции
    //Наличие элементов Any()
    Console.WriteLine(db.Country.Any(u => u.IdCountry == 1));
    //Все элементы удовлетворяют критерию
    Console.WriteLine(db.Country.All(u => u.IdCountry == 1));

    //Количество элементов в выборке
    Console.WriteLine(db.Users.Count());
    //Количество пользователей старше 40
    Console.WriteLine(db.Users.Count(p => p.Age > 40));
    //Минимальное, максимальное и среднее значение
    Console.WriteLine(db.Users.Min(p => p.Age));
    Console.WriteLine(db.Users.Max(p => p.Age));
    Console.WriteLine(db.Users.Average(p => p.Age));
    //Сумма
    Console.WriteLine(db.Users.Sum(p => p.Age));

    var unions = db.Users.Where(u => u.Age < 40).Union(db.Users.Where(u => u.Name!.Contains("Вася")));
    foreach (var u in unions)
    {
        Console.WriteLine(u.Name);
    }

    //Пересечение

    var Intersect = db.Users.Where(u => u.Age < 40).Intersect(db.Users.Where(u => u.Name!.Contains("Вася")));
    foreach (var u in Intersect)
    {
        Console.WriteLine(u.Name);
    }

    //Разность
    var selt1 = db.Users.Where(u => u.Age > 30);
    var selt2 = db.Users.Where(u => u.Name!.Contains("вася"));
    var raz = selt1.Except(selt2);
    foreach (var u in raz)
    {
        Console.WriteLine(u.Name);
    }

}
