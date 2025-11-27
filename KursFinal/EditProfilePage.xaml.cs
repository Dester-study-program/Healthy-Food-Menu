namespace KursFinal;

public partial class EditProfilePage : ContentPage
{
    public EditProfilePage()
    {
        InitializeComponent();

        // Подставляем уже сохранённые данные в поля при открытии страницы
        usernameEntry.Text = UserData.Username;
        ageEntry.Text = UserData.Age > 0 ? UserData.Age.ToString() : "";
        heightEntry.Text = UserData.Height > 0 ? UserData.Height.ToString() : "";
        weightEntry.Text = UserData.Weight > 0 ? UserData.Weight.ToString() : "";
    }

    private async void OnSaveChangesClicked(object sender, EventArgs e)
    {
        string username = usernameEntry.Text;
        int age = !string.IsNullOrEmpty(ageEntry.Text) ? int.Parse(ageEntry.Text) : 0;
        double height = !string.IsNullOrEmpty(heightEntry.Text) ? double.Parse(heightEntry.Text) : 0;
        double weight = !string.IsNullOrEmpty(weightEntry.Text) ? double.Parse(weightEntry.Text) : 0;

        if (string.IsNullOrEmpty(username))
        {
            await DisplayAlert("Ошибка", "Заполните поле имени пользователя.", "ОК");
            return;
        }

        // Сохраняем данные в статический класс
        UserData.Username = username;
        UserData.Age = age;
        UserData.Height = height;
        UserData.Weight = weight;

        await DisplayAlert("Готово", "Изменения сохранены.", "OK");

        // Возврат на предыдущую страницу
        await Navigation.PopAsync();
    }
}
