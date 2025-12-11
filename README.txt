Преди да свалиш приложението се подсигури, че имаш Visual Studio 2022
(без значение Community, Professional или Enterprice).
Трябва да си си инсталирал и нужните пакети за Asp.net приложения от 
Visual Studio Installer.
Необходимо е да имаш и SQL Server.
Първо си клонирай директорията на твоя компютър с git clone.
Отвори sln файла с Visual Studio.
За да възстановиш базата, влез в Tools > NuGet Package Manager > Package Manager Console.
Там напиши: Update-Database
За да пуснеш приложението след това натисни F5 или натисни Start Debugging,
който бутон обикновено е със зелен триъгълник в менюто горе.
След това се отваря браузърът с приложението.