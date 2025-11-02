namespace QuizGameApp;

public partial class RulesPage : ContentPage
{
	public RulesPage()
	{
		Label lbl;


		var bgImage = new Image
		{
			Source = "adventure3.png",       //путь к картинке из ресурсов
			Aspect = Aspect.AspectFill    //изображение растягивается по экрану, сохраняя пропорции
		};

		lbl = new Label
		{
			Text = 
			"Game Rules\n\n" +
            "1. The main rule is for you to choose the right answer to the question `What is the capital of ...?`\n\n" + 
			"2. To answer, drag the correct option and drop it into the designated area.\n\n" +
            "3. If the answer is correct, you will proceed to the next question.\n\n" +
			"4. Now`s your chance to test your knowledge of world capitals and have fun!\n\n",
			TextColor = Colors.DarkOliveGreen,
			FontAttributes = FontAttributes.Bold,
			FontSize = 20,
			HorizontalTextAlignment = TextAlignment.Center,
			Margin = new Thickness(20, 60, 20, 20)

        };

		Content = new Grid
		{
			Children =
			{
				bgImage,
				lbl
			}
        };

    }
}