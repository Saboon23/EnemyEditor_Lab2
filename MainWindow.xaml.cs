using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json; // Для работы с JSON
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32; // Для диалогов сохранения файлов

namespace EnemyEditor
{
    public partial class MainWindow : Window
    {
        // Список всех созданных врагов
        private List<CEnemyTemplate> enemies = new List<CEnemyTemplate>();
        // Список иконок, которые мы загрузим из папки
        private List<CIcon> icons = new List<CIcon>();
        // Переменная для хранения имени выбранной картинки
        private string selectedIconName = "";

        public MainWindow()
        {
            InitializeComponent();
            LoadIconsFromFolder(); // Запускаем поиск картинок при старте
        }

        // 1. Метод для загрузки картинок из папки Icons
        private void LoadIconsFromFolder()
        {
            try
            {
                // Ищем папку Icons там же, где лежит сама программа
                string folderPath = @"C:\Users\saboo\Desktop\Lab2\EnemyEditor\Icons";

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                    MessageBox.Show("Папка Icons создана. Положите туда .png картинки и перезапустите.");
                    return;
                }

                string[] files = Directory.GetFiles(folderPath, "*.png");

                foreach (string file in files)
                {
                    CIcon icon = new CIcon(file);

                    // Добавляем событие: что будет, если нажать на картинку
                    icon.rect.MouseDown += (s, e) => {
                        selectedIconName = icon.fileName;
                        // Сбрасываем рамки у всех и рисуем красную у выбранной
                        foreach (var ic in icons) ic.rect.Stroke = Brushes.Black;
                        icon.rect.Stroke = Brushes.Red;
                        icon.rect.StrokeThickness = 3;
                    };

                    icons.Add(icon);
                    IconsListBox.Items.Add(icon.rect); // Добавляем визуальный квадрат в список
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка иконок: " + ex.Message); }
        }

        // 2. Кнопка "Add Enemy"
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(selectedIconName))
                {
                    MessageBox.Show("Сначала выбери иконку справа!");
                    return;
                }

                // Создаем новый шаблон врага (забираем данные из TextBox-ов)
                var enemy = new CEnemyTemplate(
                    NameTxt.Text,
                    selectedIconName,
                    int.Parse(LifeTxt.Text),
                    1.0,
                    int.Parse(GoldTxt.Text),
                    1.0,
                    10.0
                );

                enemies.Add(enemy);
                RefreshEnemyList();
            }
            catch { MessageBox.Show("Проверь, что все поля (жизни, золото) заполнены числами!"); }
        }

        // 3. Кнопка "Remove"
        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (EnemyListBox.SelectedIndex != -1)
            {
                enemies.RemoveAt(EnemyListBox.SelectedIndex);
                RefreshEnemyList();
            }
        }

        // Метод для обновления списка имен на экране
        private void RefreshEnemyList()
        {
            EnemyListBox.Items.Clear();
            foreach (var en in enemies)
            {
                EnemyListBox.Items.Add(en.name);
            }
        }

        // 4. Кнопка "Save"
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dlg = new SaveFileDialog { Filter = "JSON files (*.json)|*.json" };
            if (dlg.ShowDialog() == true)
            {
                string json = JsonSerializer.Serialize(enemies, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(dlg.FileName, json);
                MessageBox.Show("Список сохранен!");
            }
        }

        // 5. Кнопка "Load"
        private void LoadBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "JSON files (*.json)|*.json" };
            if (dlg.ShowDialog() == true)
            {
                string json = File.ReadAllText(dlg.FileName);
                enemies = JsonSerializer.Deserialize<List<CEnemyTemplate>>(json);
                RefreshEnemyList();
                MessageBox.Show("Данные загружены!");
            }
        }
    }
}