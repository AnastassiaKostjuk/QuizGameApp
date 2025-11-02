using CommunityToolkit.Maui.Views; 
using Microsoft.Maui.Controls.Shapes; 
using Microsoft.Maui.Layouts;

namespace QuizGameApp; 


public partial class StartPage : ContentPage
{
   
    public StartPage()
    {
        //создаём фоновое изображение для страницы
        var bgImage = new Image
        {
            Source = "adventure.png",       //путь к картинке из ресурсов
            Aspect = Aspect.AspectFill      //изображение растягивается по экрану, сохраняя пропорции
        };

        //создаём первую иконку — "Правила"
        var rulesItem = CreateIconWithLabel("rules.png", async () =>
        {
            //при нажатии переходим на страницу с правилами
            await Navigation.PushAsync(new RulesPage());
        });

        //создаём вторую иконку — "Играть"
        var playItem = CreateIconWithLabel("starticon.png", async () =>
        {
            //при нажатии переходим на страницу с игрой
            await Navigation.PushAsync(new QuizGamePage());
        });

        //роризонтальный контейнер для иконок
        var iconRow = new HorizontalStackLayout
        {
            Spacing = 40,                             //расстояние между элементами
            Padding = new Thickness(0, 40),           //отступ сверху
            HorizontalOptions = LayoutOptions.Center, //выравнивание по горизонтали по центру
            VerticalOptions = LayoutOptions.Start,    //выравнивание по вертикали — вверху
            Children = { rulesItem, playItem }        //вобавляем обе иконки
        };

        //ссновной макет страницы
        Content = new Grid
        {
            Children =
            {
                bgImage,    //фон
                iconRow     //иконки
            }
        };
    }

    //метод создаёт иконку с круглым белым фоном и обработчиком нажатия
    private View CreateIconWithLabel(string imageSource, Func<Task> onTap)
    {
        //создаём белый круг с помощью BoxView
        var circleBackground = new BoxView
        {
            Color = Colors.White,                  //цвет круга — белый
            CornerRadius = 40,                     //радиус закругления = половине ширины → получается круг
            WidthRequest = 80,                     //ширина круга
            HeightRequest = 80,                    //высота круга
            HorizontalOptions = LayoutOptions.Center, //центрируем по горизонтали
            VerticalOptions = LayoutOptions.Center    //центрируем по вертикали
        };

        //создаём изображение (иконку), которое будет поверх круга
        var image = new Image
        {
            Source = imageSource,                    //путь к изображению
            WidthRequest = 60,                       //ширина иконки
            HeightRequest = 60,                      //высота иконки
            HorizontalOptions = LayoutOptions.Center, //центрируем иконку
            VerticalOptions = LayoutOptions.Center
        };

        //создаём контейнер, который объединяет круг и иконку
        var iconContainer = new Grid
        {
            WidthRequest = 80,                       //размеры контейнера = размеры круга
            HeightRequest = 80,
            BackgroundColor = Colors.Transparent,    //фон прозрачный (чтобы не был виден чёрный квадрат)
            Children = { circleBackground, image }   //добавляем круг и иконку в один слой
        };

        //обрезаем содержимое контейнера по форме круга (иначе фон может быть виден квадратом)
        iconContainer.Clip = new EllipseGeometry
        {
            Center = new Point(40, 40), //центр эллипса (в середине контейнера)
            RadiusX = 40,               //радиус по горизонтали
            RadiusY = 40                //радиус по вертикали
        };

        //создаём вертикальный layout, который будет содержать иконку
        var layout = new VerticalStackLayout
        {
            Spacing = 8,                               //расстояние между элементами по вертикали
            HorizontalOptions = LayoutOptions.Center,  //выравнивание по центру
            Children = { iconContainer }               //пока добавляем только иконку
        };

        
        var tapGesture = new TapGestureRecognizer();

        
        tapGesture.Tapped += async (sender, e) =>
        {
            //небольшая анимация при нажатии (уменьшение → возврат)
            await iconContainer.ScaleTo(0.9, 100);  //сжимаем на 10%
            await iconContainer.ScaleTo(1.0, 100);  //возвращаем обратно
            await onTap();                          //выполняем переданную функцию (переход на страницу)
        };

      
        layout.GestureRecognizers.Add(tapGesture);

        
        return layout;
    }
}
