using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Wpf_moi_stradania
{
    public partial class MainWindow : Window
    {
        private List<UserData> allUsers = new List<UserData>();
        private List<SimpleDb.AstroContent> allContent = new List<SimpleDb.AstroContent>();
        private UserData currentUser = null;

        public MainWindow()
        {
            InitializeComponent();
            LoadDataOnStartup();
        }

        private void LoadDataOnStartup()
        {
            allUsers = SimpleDb.LoadAll();
            allContent = SimpleDb.LoadContent();
            FillAstroLists();
        }

        private void FillAstroLists()
        {
            if (allContent == null) return;

            ZodiacList.Items.Clear();
            PlanetList.Items.Clear();
            HouseList.Items.Clear();

            var houses = allContent.Where(c => c.Name.Contains("Dom"));
            var planets = allContent.Where(c => c.Name.IsPlanetSymbol());
            var zodiacs = allContent.Where(c => !c.Name.Contains("Dom") && !c.Name.IsPlanetSymbol());

            foreach (var h in houses) HouseList.Items.Add(h.Name);
            foreach (var p in planets) PlanetList.Items.Add(p.Name);
            foreach (var z in zodiacs) ZodiacList.Items.Add(z.Name);
        }

        private void Content_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var listBox = sender as ListBox;
            if (listBox?.SelectedItem == null) return;

            string selectedName = listBox.SelectedItem.ToString();
            var info = allContent.FirstOrDefault(c => c.Name == selectedName);

            if (info != null)
            {
                if (sender == ZodiacList) { ContentTitle.Text = info.Name; ContentDescription.Text = info.Description; }
                else if (sender == PlanetList) { PlanetTitle.Text = info.Name; PlanetDesc.Text = info.Description; }
                else if (sender == HouseList) { HouseTitle.Text = info.Name; HouseDesc.Text = info.Description; }
            }
        }

        private void UniversalSave_Click(object sender, RoutedEventArgs e)
        {
            if (currentUser == null) { MessageBox.Show("Zaloguj się!"); return; }

            string itemToSave = "";
            int tabIndex = MainTabControl.SelectedIndex;

            switch (tabIndex)
            {
                case 0: itemToSave = ContentTitle.Text; break;
                case 1: itemToSave = PlanetTitle.Text; break;
                case 2: itemToSave = HouseTitle.Text; break;
            }

            if (string.IsNullOrEmpty(itemToSave))
            {
                MessageBox.Show("Wybierz coś z listy!");
                return;
            }

            if (!currentUser.SavedItems.Contains(itemToSave))
            {
                currentUser.SavedItems.Add(itemToSave);
                SimpleDb.SaveAll(allUsers);
                UpdateProfileUI();
                MessageBox.Show($"Zapisano: {itemToSave}");
            }
            else MessageBox.Show("Już zapisano!");
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SavedArticlesList.SelectedItem == null || currentUser == null) return;

            currentUser.SavedItems.Remove(SavedArticlesList.SelectedItem.ToString());
            SimpleDb.SaveAll(allUsers);
            UpdateProfileUI();
        }

        private void UpdateProfileUI()
        {
            if (currentUser == null) return;
            ProfileNick.Text = currentUser.Nick;
            ProfileEmail.Text = currentUser.Email;
            ProfilePass.Text = new string('*', currentUser.Password.Length);

            SavedArticlesList.ItemsSource = null;
            SavedArticlesList.ItemsSource = currentUser.SavedItems;
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var user = allUsers.FirstOrDefault(u => (u.Nick == LoginNick.Text || u.Email == LoginNick.Text) && u.Password == LoginPass.Password);
            if (user != null)
            {
                currentUser = user;
                ShowMainMenu();
                UpdateProfileUI();
            }
            else MessageBox.Show("Błąd logowania!");
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(RegNick.Text) || string.IsNullOrWhiteSpace(RegPass.Password) || string.IsNullOrWhiteSpace(RegEmail.Text))
            {
                MessageBox.Show("Wypełnij wszystkie pola!");
                return;
            }

            if (!RegEmail.Text.Contains("@") || !RegEmail.Text.Contains("."))
            {
                MessageBox.Show("Wprowadź poprawny e-mail!");
                return;
            }

            if (allUsers.Any(u => u.Email == RegEmail.Text))
            {
                MessageBox.Show("Ten e-mail już istnieje!");
                return;
            }

            var newUser = new UserData { Nick = RegNick.Text, Email = RegEmail.Text, Password = RegPass.Password };
            allUsers.Add(newUser);
            SimpleDb.SaveAll(allUsers);

            currentUser = newUser;
            UpdateProfileUI();
            ShowMainMenu();
            MessageBox.Show("Konto utworzone!");
        }

        private void SavedArticlesList_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void ShowMainMenu() { AuthBorder.Visibility = Visibility.Collapsed; MainMenuPanel.Visibility = Visibility.Visible; }
        private void BtnLogout_Click(object sender, RoutedEventArgs e) { currentUser = null; MainMenuPanel.Visibility = Visibility.Collapsed; AuthBorder.Visibility = Visibility.Visible; }
        private void ToRegister_Click(object sender, RoutedEventArgs e) { LoginPanel.Visibility = Visibility.Collapsed; RegisterPanel.Visibility = Visibility.Visible; }
        private void ToLogin_Click(object sender, RoutedEventArgs e) { RegisterPanel.Visibility = Visibility.Collapsed; LoginPanel.Visibility = Visibility.Visible; }
    }
}