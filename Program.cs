using CarSharing.Adapter;
using CarSharing.Composite;
using CarSharing.Factories;
using CarSharing.Models;
using CarSharing.Observer;
using CarSharing.Payments;
using CarSharing.Services;
using CarSharing.Strategies;



Section("Factory");

CarFactory ecoFactory = new EconomyCarFactory();
CarFactory premFactory = new PremiumCarFactory();
CarFactory elecFactory = new ElectricCarFactory();

var toyota = ecoFactory.RegisterCar("Toyota", "Corolla",  "AA1234BB", 0.50);
var mercs = premFactory.RegisterCar("Mercedes", "S-Class",  "BB5678CC", 2.00);
var tesla = elecFactory.RegisterCar("Tesla", "Model 3",  "CC9012DD", 1.20);
var honda = ecoFactory.RegisterCar("Honda", "Civic",    "DD2222EE", 0.45);
var bmw = premFactory.RegisterCar("BMW", "7 Series", "EE3333FF", 2.50);

Console.WriteLine($"  {toyota.GetCarType()}, {mercs.GetCarType()}, {tesla.GetCarType()}, {honda.GetCarType()}, {bmw.GetCarType()}");


Section("Singlton");

var mgr1 = BookingManager.GetInstance();
var mgr2 = BookingManager.GetInstance();
Console.WriteLine($"  mgr1 is mgr2 → {ReferenceEquals(mgr1, mgr2)}");

var manager = BookingManager.GetInstance();
foreach (var c in new Car[] { toyota, mercs, tesla, honda, bmw })
{
    manager.Service.AddCar(c);
}

Console.WriteLine($"Cars registered in shared repository: {manager.Service.GetAllCars().Count}");

Section("Observer");

using var toyotaSubject = new CarSubject(toyota);  
using var hondaSubject  = new CarSubject(honda);

var myroslavNotif  = new NotificationService(1, "device-Myroslav");
var adminNotif = new NotificationService(0, "device-ADMIN");

toyotaSubject.AddObserver(myroslavNotif);
toyotaSubject.AddObserver(adminNotif);
hondaSubject.AddObserver(myroslavNotif);

Console.WriteLine("myroslavNotif watches: Toyota + Honda");
Console.WriteLine("adminNotif watches: Toyota only");
Console.WriteLine("(observer callbacks will appear inside Booking Scenario below)");

Section("Strategy");

var hourly = new HourlyPricingStrategy(50.0);   
var perKm  = new PerKmPricingStrategy(5.0);     
var mixed  = new MixedPricingStrategy(20.0, 3.0);

Console.WriteLine("Same trip (2 h / 80 km) with three strategies:");
Console.WriteLine($"HourlyPricingStrategy : {hourly.CalculateCost(2, 80):F2} UAH");
Console.WriteLine($"PerKmPricingStrategy  : {perKm.CalculateCost(2, 80):F2} UAH");
Console.WriteLine($"MixedPricingStrategy  : {mixed.CalculateCost(2, 80):F2} UAH");
Console.WriteLine("Booking.SetStrategy(s) lets you swap strategy at runtime — cost recalculates.");

Section("PAYMENT");

Payment card = new CardPayment { Amount = 200, CardNumber = "4242424242424242", ExpiryDate = "12/27" };
Payment cash = new CashPayment { Amount = 150, ReceivedAmount = 200 };
Payment online = new OnlinePayment { Amount = 300, Provider = "PayPal" };

card.Process();   cash.Process();   online.Process();
card.Refund();    cash.Refund();    online.Refund();

Section("REPOSITORY + BOOKING SCENARIO  (Observer fires automatically)");

var user = new User(1, "Myroslav Kliuchkovskyi", "myroslav@example.com", "+380991234567", "DRV-001", "secret123");
user.Register();
Console.WriteLine($"  Login OK? {user.Login("secret123")}");

Console.WriteLine("\n  --- Booking toyota (hourly pricing) ---");
var b1 = manager.Service.CreateBooking(user.Id, toyota.Id, hourly);
Console.WriteLine($"  toyota.Status = {toyota.Status}");

Console.WriteLine("\n  --- Ending toyota rental (45 km) ---");
manager.Service.EndRental(b1.Id, distanceKm: 45);
Console.WriteLine($"  toyota.Status = {toyota.Status}");

Console.WriteLine("\n  --- Booking honda (per-km pricing) ---");
var b2 = manager.Service.CreateBooking(user.Id, honda.Id, perKm);
Console.WriteLine($"  honda.Status = {honda.Status}");

Console.WriteLine("\n  --- Cancelling honda booking ---");
manager.Service.CancelBooking(b2.Id);
Console.WriteLine($"  honda.Status = {honda.Status}");

Console.WriteLine("\n  All bookings in repository:");
foreach (var bk in manager.Service.GetAllBookings())
{
    Console.WriteLine($"{bk}");
}

Console.WriteLine($"\n  Ivan's push history ({myroslavNotif.GetHistory().Count} events):");
foreach (var h in myroslavNotif.GetHistory())
{
    Console.WriteLine($"{h}");
}

Section("Composite");

var economyGroup  = new CarGroup("Economy Group");
var premiumGroup  = new CarGroup("Premium Group");
var electricGroup = new CarGroup("Electric Group");

economyGroup.Add(new CarLeaf(toyota));
economyGroup.Add(new CarLeaf(honda));
premiumGroup.Add(new CarLeaf(mercs));
premiumGroup.Add(new CarLeaf(bmw));
electricGroup.Add(new CarLeaf(tesla));

var fleet = new CarGroup("Full Fleet");
fleet.Add(economyGroup);
fleet.Add(premiumGroup);
fleet.Add(electricGroup);

fleet.Display();
Console.WriteLine($"\n  Total: {fleet.GetTotalCars()}, Available: {fleet.GetAvailableCars()}");

Section("Adapter");

IExternalPaymentApi externalGateway = new ExternalPaymentService();
IPaymentProcessor processor = new PaymentAdapter(externalGateway);

bool ok = processor.ProcessPayment(349.99, "UAH");
Console.WriteLine($"ProcessPayment ok={ok}, TxID={processor.GetTransactionId()}");

bool refunded = processor.RefundPayment(processor.GetTransactionId(), 349.99);
Console.WriteLine($"RefundPayment ok={refunded}");

static void Section(string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"\n  ── {title} ──");
    Console.ResetColor();
}
