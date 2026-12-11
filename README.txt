ООО «СтройМатериалы» — информационная система магазина

Технологии: C#, WPF, .NET Framework 4.8, SQL Server, Entity Framework 6.5.2.
Открытие: StroyMaterials.sln в Visual Studio 2022.
1. Восстановите NuGet-пакеты.
2. Выполните Database\CreateDatabase.sql в SQL Server Management Studio.
3. Проверьте строку подключения в App.config (по умолчанию .\SQLEXPRESS).
4. Запустите проект StroyMaterials.

Роли: гость и клиент — просмотр каталога; менеджер — поиск, фильтрация, сортировка и просмотр заказов; администратор — все операции с товарами и заказами.
Порог скидки: более 12%.
Фильтр: все производители.

Импортированные исходные данные находятся в папке SourceData.
Изображения товаров и picture.png находятся в Resources.
Учетные записи и пароли для входа указаны в SourceData/user_import.xlsx.
