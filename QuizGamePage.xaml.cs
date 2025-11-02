using Newtonsoft.Json; //подключаем библиотеку Newtonsoft.Json для работы с JSON
using QuizGameApp.Models; //подключаем пространство имён, где описана модель Country (страна)

namespace QuizGameApp;               

public partial class QuizGamePage : ContentPage 
{
    private List<Country> countries = new(); //список стран, получаемых из API
    private string correctAnswer = ""; //хранит правильный ответ (столицу)
    private int score = 0; //очки игрока


    public QuizGamePage()                      
    {
        InitializeComponent(); //инициализирует компоненты интерфейса (XAML)
        _ = LoadGameAsync(); //запускаем асинхронную загрузку данных стран
    }

    //загружаем данные стран из интернета
    private async Task LoadGameAsync()
    {
        try
        {
            using HttpClient client = new(); //создаём HTTP-клиент для запросов к API
            var url = "https://restcountries.com/v3.1/all?fields=name,capital,flags"; //URL API с данными стран
            var response = await client.GetStringAsync(url); // асинхронно получаем JSON-ответ

            countries = JsonConvert.DeserializeObject<List<Country>>(response) //JSON в список объектов Country
                .Where(c => c.capital != null && c.capital.Count > 0) //фильтруем только страны, у которых указана столица
                .ToList(); //преобразуем результат в список

            LoadNewQuestion(); //загружаем первый вопрос
        }
        catch (Exception ex) //если произошла ошибка
        {
            await DisplayAlert("Error", $"Failed to load data: {ex.Message}", "OK"); //показываем сообщение об ошибке
        }
    }

    //создаём новый вопрос викторины
    private void LoadNewQuestion()
    {
        var rnd = new Random(); //создаём генератор случайных чисел
        var correct = countries[rnd.Next(countries.Count)]; //выбираем случайную страну

        correctAnswer = correct.capital[0]; //сохраняем столицу страны как правильный ответ
        QuestionLabel.Text = $"What is the capital of {correct.name.common}?"; //показываем вопрос пользователю

        var options = new List<string> { correctAnswer }; //создаём список вариантов ответов, начиная с правильного

        //добавляем ещё 3 случайные столицы, избегая повторов
        while (options.Count < 4)
        {
            var capital = countries[rnd.Next(countries.Count)].capital[0]; //случайная столица
            if (!options.Contains(capital)) //если такой ещё нет
                options.Add(capital); //добавляем в список
        }

        options = options.OrderBy(x => rnd.Next()).ToList(); //перемешиваем варианты случайным образом

        //назначаем текст меткам и добавляем к ним жесты перетаскивания
        SetOption(Option1, options[0]);
        SetOption(Option2, options[1]);
        SetOption(Option3, options[2]);
        SetOption(Option4, options[3]);

        DropLabel.Text = "Drop answer here"; //инструкция пользователю, куда перетаскивать ответ
    }

    //метод для настройки варианта ответа
    private void SetOption(Label label, string text)
    {
        label.Text = text;
        label.TextColor = Colors.Black;
        label.BackgroundColor = Colors.Transparent;

        if (label.Parent is Border border)
        {
            border.InputTransparent = false;
            border.GestureRecognizers.Clear();

            var dragGesture = new DragGestureRecognizer
            {
                CanDrag = true
            };

            dragGesture.DragStarting += (s, e) =>
            {
                e.Data.Properties.Add("Answer", text);
                Console.WriteLine($"Drag started: {text}");
            };

            border.GestureRecognizers.Add(dragGesture);
        }
    }


    //когда элемент "находится над" зоной сброса (hover)
    private void OnDragOver(object sender, DragEventArgs e)
    {
        e.AcceptedOperation = DataPackageOperation.Copy; //разрешаем операцию копирования
        DropZone.BackgroundColor = Colors.LightGray;     //подсвечиваем область сброса
    }

    //когда элемент отпущен в зоне сброса (drop)
    private async void OnDrop(object sender, DropEventArgs e)
    {
        DropZone.BackgroundColor = Colors.Transparent; //возвращаем цвет области в норму

        //проверяем, что в данных действительно есть ответ
        if (e.Data.Properties.TryGetValue("Answer", out var value) && value is string droppedAnswer)
        {
            if (droppedAnswer == correctAnswer) //если ответ правильный
            {
                DropLabel.Text = droppedAnswer; //показываем выбранный ответ
                score++; //увеличиваем счёт
                await DisplayAlert("Correct!", $"Right answer: {correctAnswer}", "Next"); //сообщение о правильном ответе
            }
            else //если ответ неправильный
            {
                DropLabel.Text = droppedAnswer; //показываем выбранный ответ
                await DisplayAlert("Incorrect", $"Right answer: {correctAnswer}", "OK"); // сообщение об ошибке
            }

            ScoreLabel.Text = $"Score: {score}"; // обновляем счёт на экране
            LoadNewQuestion(); //загружаем следующий вопрос
        }
    }
}
