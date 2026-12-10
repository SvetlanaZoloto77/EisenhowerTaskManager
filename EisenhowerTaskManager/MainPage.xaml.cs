using System.Collections.ObjectModel;

namespace EisenhowerTaskManager;

public partial class MainPage : ContentPage
{
    private TaskDatabase _database;
    public ObservableCollection<TaskItem> Tasks { get; set; } = new();

    // Флаги цветов текущей темы (переключаются кнопкой вверху справа)
    private static readonly Color LightBackground = Color.FromArgb("#FFFFFF");
    private static readonly Color LightText = Color.FromArgb("#212121");
    private static readonly Color LightCard = Color.FromArgb("#F3F3F6");
    private static readonly Color LightSecondary = Color.FromArgb("#919191");

    private static readonly Color DarkBackground = Color.FromArgb("#1F1F1F");
    private static readonly Color DarkText = Color.FromArgb("#F2F2F2");
    private static readonly Color DarkCard = Color.FromArgb("#2D2D30");
    private static readonly Color DarkSecondary = Color.FromArgb("#B8B8B8");

    private bool _isDarkTheme;
   
    public MainPage()
    {
        InitializeComponent();
        _database = new TaskDatabase();
        TasksCollectionView.ItemsSource = Tasks;

        // Восстанавливаем сохранённую тему
        _isDarkTheme = Preferences.Get("theme_dark", false);
        ApplyTheme();
    }

    private void OnToggleThemeClicked(object sender, EventArgs e)
    {
        _isDarkTheme = !_isDarkTheme;
        Preferences.Set("theme_dark", _isDarkTheme);
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        var resources = Resources;
        if (_isDarkTheme)
        {
            resources["PageBackground"] = DarkBackground;
            resources["PageText"] = DarkText;         // светлый текст — виден на тёмном фоне
            resources["CardBackground"] = DarkCard;
            resources["SecondaryText"] = DarkSecondary;
            ThemeToggleButton.Text = "☀ Светлая";
        }
        else
        {
            resources["PageBackground"] = LightBackground;
            resources["PageText"] = LightText;
            resources["CardBackground"] = LightCard;
            resources["SecondaryText"] = LightSecondary;
            ThemeToggleButton.Text = "🌙 Тёмная";
        }

    // Цвет фона самой страницы
    BackgroundColor = (Color)resources["PageBackground"];
    }
    
    // Этот метод срабатывает каждый раз, когда страница открывается
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // 1. Загружаем задачи из базы данных
        var loadedTasks = await _database.GetTasksAsync();

        // 2. Очищаем текущий список на экране
        Tasks.Clear();

        // 3. Добавляем загруженные задачи обратно на экран
        foreach (var task in loadedTasks)
        {
            Tasks.Add(task);
        }
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        var name = EntryName.Text?.Trim();
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlert("Ошибка", "Введите название задачи", "OK");
            return;
        }

        var newTask = new TaskItem
        {
            Name = name,
            Description = EntryDesc.Text?.Trim() ?? "",
            IsUrgent = CheckUrgent.IsChecked,
            IsImportant = CheckImportant.IsChecked,
            IsCompleted = false
        };

        // СОХРАНЯЕМ В БАЗУ ДАННЫХ
        await _database.SaveTaskAsync(newTask);

        // Добавляем на экран
        Tasks.Add(newTask);

        // Очищаем поля ввода
        EntryName.Text = string.Empty;
        EntryDesc.Text = string.Empty;
        CheckUrgent.IsChecked = false;
        CheckImportant.IsChecked = false;
    }

    // Обработчик кнопки "Удалить"
    private async void OnDeleteTaskClicked(object sender, EventArgs e)
    {
        // Проверяем, что нажата именно кнопка и у нее есть привязанная задача
        if (sender is Button button && button.BindingContext is TaskItem task)
        {
            // УДАЛЯЕМ ИЗ БАЗЫ ДАННЫХ
            await _database.DeleteTaskAsync(task);

            // Убираем с экрана
            Tasks.Remove(task);
        }
    }

    // Обработчик кнопки "Очистить все"
    private async void OnClearAllClicked(object sender, EventArgs e)
    {
        // УДАЛЯЕМ ВСЁ ИЗ БАЗЫ ДАННЫХ
        await _database.DeleteAllTasksAsync();

        // Очищаем экран
        Tasks.Clear();
    }
}
