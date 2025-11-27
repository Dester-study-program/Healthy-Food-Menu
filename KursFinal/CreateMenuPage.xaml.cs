namespace KursFinal;
using System.Linq; // нужно для FirstOrDefault()


public partial class CreateMenuPage : ContentPage
{
    public CreateMenuPage()
    {
        InitializeComponent(); // Обязательно вызовите этот метод
    }

  

  


    private async void OnSaveClicked(object sender, EventArgs e)
        {
            string newMenuName = MenuNameEntry.Text;

            // Здесь добавьте логику сохранения нового меню
            // Например, добавление в коллекцию или вызов API

            // После сохранения возвращаемся на главный экран
            await Navigation.PopAsync();
        }

    

    private async void OnCancelClicked(object sender, EventArgs e)
        {
            // Отменяем создание и возвращаемся назад
            await Navigation.PopAsync();
        }

    private void MenuPicker_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Индекс выбранного пункта
        int selectedIndex = MenuPicker.SelectedIndex;

        // Проверка, что выбрано что-то
        if (selectedIndex == -1)
            return;

        // Пути к картинкам для каждого меню
        string[] images = new string[6];

        switch (selectedIndex)
        {
            case 0: // Вегетарианское меню
                images = new string[]
                {
                "falafen_taxunu.jpg",
                "karu_nut.jpg",
                "krem_sup_brokl.jpg",
                "lazanua_ovosh.jpg",
                "ratatyu.jpg",
                "salat_avocado.jpg"
                };
                break;

            case 1: // Спортивное меню
                images = new string[]
                {
                "grecha_undeuka.jpg",
                "kyrun_gridka_kinao.jpg",
                "omlet_beloc_ocosh.jpg",
                "protein_smizi_banan.png",
                "salat_tynca.jpg",
                "zapechen_lasos.jpg"
                };
                break;

            case 2: // Детское меню
                images = new string[]
                {
                "banankapkeuk.jpg",
                "kyrun_nagets.jpg",
                "macaronsur.jpg",
                "mimi_puzza.jpg",
                "ovosh_kotlet.jpg",
                "pure_k.jpg"
                };
                break;

            case 3: // Диетическое меню
                images = new string[]
                {
                "kyrum_file_paru.jpg",
                "ovosh_kasha_iagodu.jpg",
                "salat_so_shpinatom_orehami_i_granatom.jpg",
                "smuzu_ogyr_apple.jpg",
                "tresla_limon.jpg",
                "tushon_ovosh_tofu.jpg"
                };
                break;

            case 4: // Классическое меню
                images = new string[]
                {
                "Blun_varen.jpg",
                "borsh_ovosh.jpg",
                "kotl_kartofel_pyre.jpg",
                "olivie.jpg",
                "pelemenu_smetan.jpg",
                "sharcoe_svinin_ovosh.jpg"
                };
                break;

            case 5: // Экзотическое меню
                images = new string[]
                {
                "karu_kokos_moloko.jpg",
                "kesadilia_kyr.jpg",
                "tayskiu_sup_tom_iam.jpg",
                "salat_mango_marakua.jpg",
                "sushi_losos.jpg",
                "pad_taj_s_krevetkami.jpg"
                };
                break;
                // Аналогично для остальных меню
        }

        // Назначаем новые изображения
        MyImage1.Source = images[0];
        MyImage2.Source = images[1];
        MyImage3.Source = images[2];
        MyImage4.Source = images[3];
        MyImage5.Source = images[4];
        MyImage6.Source = images[5];
    }

}