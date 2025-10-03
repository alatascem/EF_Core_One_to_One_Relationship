
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


Console.WriteLine("Hello, World!");

#region Default Convention
//Her iki entity'de Navigation Property ile birbirlerini tekil olarak referans ederek fiziksel bir iliskinin olacagi ifade edilir.
//One to One iliski turunde, dependent entity'in hangisi oldugunu default olarak belireyebilmek pek kolay degildir. Bu durumda fiziksel olarak bir foreign key'e karsilik property/kolon tanimlayarak cozum getirebiliyoruz.
//Boylece foreign key'e karsilik property tanimlayarak luzumsuz bir kolon olusturmus oluyoruz.

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public EmployeeAddress EmployeeAddress { get; set; } //Navigation Property
//}
//class EmployeeAddress
//{
//    public int Id { get; set; }
//    public int EmployeeId { get; set; }
//    public string Address { get; set; }
//    public Employee Employee { get; set; } //Navigation Property
//}

//class ETradeDbContext : DbContext
//{
//    public DbSet<Employee> Employees { get; set; }
//    public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//    {
//        optionsBuilder.UseSqlServer("Server=DESKTOP-V99G48T;Database=ETradeDb;Trusted_Connection=True;TrustServerCertificate=True;");
//    }
//}
#endregion
#region Data Annotations
//Navigation Property'ler tanimlanmalidir.
//Foreign kolonunun ismi Default Convention disinda bir kolon olacaksa eger ForeignKey attribute ile bunu bildirebiliriz.
//Foreign Key kolonu olusturulmak zorunda degildir.
//1'e 1 iliskide ekstradan foreign key kolonuna ihtiyac olmayacagidan dolayi dependent entity'deki id kolonunun hem foreign key hem de primary key olarak kullanmayi tercih ediyoruz ve bu duruma ozen gosterimelidir.

//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public EmployeeAddress EmployeeAddress { get; set; } //Navigation Property
//}
//class EmployeeAddress
//{
//    [Key,ForeignKey(nameof(Employee))]
//    public int Id { get; set; }
//    public string Address { get; set; }
//    public Employee Employee { get; set; } //Navigation Property
//}

//class ETradeDbContext : DbContext
//{
//    public DbSet<Employee> Employees { get; set; }
//    public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//    {
//        optionsBuilder.UseSqlServer("Server=DESKTOP-V99G48T;Database=ETradeDb;Trusted_Connection=True;TrustServerCertificate=True;");
//    }
//}

#endregion
#region Fluent API
//Navigation property'ler tanimlanmalidir. 
//Fluent API yonteminde entity'ler arasindaki iliski context sinifi icerisinde OnModelCreating fonksiyonunun override edilerek metotlar araciligiyla tasarlanmasi gerekmektedir. Yani tum sorumluluk bu fonksiyon icerisindeki calismalardadir.
//class Employee
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public EmployeeAddress EmployeeAddress { get; set; } //Navigation Property
//}
//class EmployeeAddress
//{

//    public int Id { get; set; }
//    public string Address { get; set; }
//    public Employee Employee { get; set; } //Navigation Property
//}

//class ETradeDbContext : DbContext
//{
//    public DbSet<Employee> Employees { get; set; }
//    public DbSet<EmployeeAddress> EmployeeAddresses { get; set; }
//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//    {
//        optionsBuilder.UseSqlServer("Server=DESKTOP-V99G48T;Database=ETradeDb;Trusted_Connection=True;TrustServerCertificate=True;");
//    }

//    //Model'larin(veritabaninda) generate edilecek yapilari bu fonksiyon icerisinde konfigure edilir.
//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<EmployeeAddress>()
//            .HasKey(e => e.Id);
//        modelBuilder.Entity<Employee>()
//            .HasOne(e => e.EmployeeAddress)
//            .WithOne(e => e.Employee)
//            .HasForeignKey<EmployeeAddress>(e => e.Id);
//    }
//}
#endregion