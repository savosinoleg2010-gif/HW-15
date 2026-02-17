using hw_15.Classes;

Console.WriteLine("--- Запуск компьютера через Фасад ---");
var computer = new ComputerFacade();
computer.Start();
Console.WriteLine("--- Компьютер успешно запущен ---");
