# demEkzamen 
Учебный проект для демонстрационного экзамена. Приложение на Avalonia UI для управления каталогом товаров.

## Технологии

- **Avalonia UI 11.0** — кроссплатформенный UI-фреймворк
- **CommunityToolkit.Mvvm** — MVVM-библиотека с генераторами исходного кода
- **Entity Framework Core** — для работы с БД
- **PostgreSQL** — реляционная СУБД

## Функциональность

### Неавторизованный пользователь / Гость
- Просмотр каталога товаров

### Менеджер
- Поиск товаров по тексту (разбивка на ключевые слова)
- Сортировка по остаткам на складе
- Фильтрация по поставщикам
- Просмотр списка заказов

### Администратор
- Добавление новых товаров
- Редактирование существующих товаров
- Удаление товаров (с проверкой наличия в заказах)

## Особенности реализации
- BackgroundConverter — зелёный фон при скидке >15%, голубой при остатке 0
- PhotoConverter — загрузка изображений через AssetLoader, fallback на picture.png
- Поиск — разбивает строку на слова через пробел/запятую, проверяет вхождения в: поставщик, производитель, категория, описание
- Фильтрация — отдельно по поставщику

## Скриншоты
![Авторизация](https://github.com/Maruuska/demEkzamen/blob/master/scrin/authView.png)
![Главный экран](https://github.com/Maruuska/demEkzamen/blob/master/scrin/userView.png)
![Поиск товаров](https://github.com/Maruuska/demEkzamen/blob/master/scrin/search.png)
![Добавление товара](https://github.com/Maruuska/demEkzamen/blob/master/scrin/addProduct.png)
![Редактирование товара](https://github.com/Maruuska/demEkzamen/blob/master/scrin/editProduct.png)

