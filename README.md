# Менеджер задач (Матрица Эйзенхауэра) 📱

Кроссплатформенное мобильное приложение для Android, разработанное на C# (.NET MAUI). Приложение помогает расставлять приоритеты в задачах, автоматически распределяя их по 4 квадрантам матрицы Эйзенхауэра.

## 🛠 Технологический стек
* **Язык:** C#
* **Фреймворк:** .NET MAUI (XAML для UI)
* **База данных:** SQLite (библиотека `sqlite-net-pcl`)
* **Среда разработки:** Visual Studio 2026, Android Emulator (Pixel 7, API 31)

## ✨ Функционал
* Добавление задачи с названием и описанием.
* Отметка признаков «Срочно» и «Важно» через чекбоксы.
* Автоматическое определение квадранта (Важно и срочно, Не срочно, Срочно но не важно, Не обязательно).
* Удаление конкретной задачи или полная очистка списка.
* **Сохранение данных в локальную БД SQLite** (задачи не исчезают после перезапуска приложения).

## 📸 Скриншоты
<img width="235" height="564" alt="image" src="https://github.com/user-attachments/assets/46ca8a56-3937-4591-aacb-cfa3e5154925" />
<img width="238" height="543" alt="image" src="https://github.com/user-attachments/assets/94f7ef98-0a5e-40bc-a940-7bbe9b301b5e" />
<img width="237" height="539" alt="image" src="https://github.com/user-attachments/assets/1d4fed5b-9f7e-40d2-a12c-fe06a7fef529" />


## 🚀 Как запустить
1. Склонируйте репозиторий.
2. Откройте файл решения `.sln` (или `.slnx`) в Visual Studio.
3. Выберите эмулятор Android в верхней панели и нажмите `F5` (Запустить).

## ⚠️ Решенные проблемы в процессе разработки
* Настроен атрибут `android:exported="true"` в `AndroidManifest.xml` (требование Android 12+).
* Настроено наследование `MauiAppCompatActivity` и атрибуты `[Activity]` для корректной точки входа.
* Настроен `<TargetFrameworks>net8.0-android</TargetFrameworks>` в `.csproj` для правильной сборки APK.

## 📬 Контакты
- **Email:** [sverchock-kungur@mail.ru](mailto:sverchock-kungur@mail.ru)
- **ВКонтакте:** [Написать мне](https://vk.com/id192747624)
