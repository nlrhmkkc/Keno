using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace KenoGUI
{
    public partial class MainWindow : Window
    {
        private List<int> sorsoltSzamok = new List<int>();
        private List<int> aktualisTippek = new List<int>();
        private int aktualisTet = 1;

        public MainWindow()
        {
            InitializeComponent();
            InitKenoGrid();
        }

        private void InitKenoGrid()
        {
            gridKeno.Children.Clear();
            for (int i = 1; i <= 80; i++)
            {
                int row = (i - 1) / 8;
                int col = (i - 1) % 8;

                Border border = new Border
                {
                    BorderBrush = Brushes.DarkGreen,
                    BorderThickness = new Thickness(1),
                    Background = Brushes.ForestGreen,
                    Tag = i
                };

                TextBlock tb = new TextBlock
                {
                    Text = i.ToString(),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Brushes.White,
                    FontWeight = FontWeights.SemiBold,
                    FontSize = 13
                };

                border.Child = tb;
                Grid.SetRow(border, row);
                Grid.SetColumn(border, col);
                gridKeno.Children.Add(border);
            }
        }

        private void UpdateKenoGrid()
        {
            foreach (UIElement el in gridKeno.Children)
            {
                if (el is Border b && b.Tag is int num)
                {
                    bool isTipp = aktualisTippek.Contains(num);
                    b.Background = isTipp ? Brushes.Yellow : Brushes.ForestGreen;
                    if (b.Child is TextBlock tb)
                        tb.Foreground = isTipp ? Brushes.Black : Brushes.White;
                }
            }
        }

        private void BtnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Text fájl (*.txt)|*.txt|Bármilyen fájl (*.*)|*.*",
                Title = "Szelvény fájl megnyitása"
            };

            string filePath = "szelvenyek.txt";

            if (ofd.ShowDialog() == true)
                filePath = ofd.FileName;
            else if (!File.Exists(filePath))
            {
                MessageBox.Show("Nem sikerült fájlt betölteni.");
                return;
            }

            lstSzelvenyek.Items.Clear();
            try
            {
                foreach (string line in File.ReadAllLines(filePath))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        lstSzelvenyek.Items.Add(line.Trim());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba a fájl olvasásakor: " + ex.Message);
            }
        }

        private void BtnSorsolas_Click(object sender, RoutedEventArgs e)
        {
            lstSorsolas.Items.Clear();
            sorsoltSzamok.Clear();

            Random rnd = new Random();
            HashSet<int> set = new HashSet<int>();
            while (set.Count < 20)
                set.Add(rnd.Next(1, 81));

            sorsoltSzamok = set.OrderBy(x => x).ToList();
            foreach (int sz in sorsoltSzamok)
                lstSorsolas.Items.Add(sz);

            if (lstSzelvenyek.SelectedItem != null)
                ShowSzelveny(lstSzelvenyek.SelectedItem.ToString());
        }

        private void LstSzelvenyek_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lstSzelvenyek.SelectedItem == null) return;
            ShowSzelveny(lstSzelvenyek.SelectedItem.ToString());
        }

        private void ShowSzelveny(string sor)
        {
            try
            {
                string s = sor.Trim();
                if (!s.StartsWith("KN")) return;

                s = s.Substring(2);
                string[] parts = s.Split('!');
                if (parts.Length != 2) return;

                string[] meta = parts[0].Split(',');
                int jatekTipus = int.Parse(meta[0]);
                aktualisTet = int.Parse(meta[1]);
                txtSzorzo.Text = aktualisTet.ToString();

                aktualisTippek = parts[1].Split(',')
                    .Select(x => int.Parse(x.Trim()))
                    .ToList();

                UpdateKenoGrid();

                if (sorsoltSzamok.Count > 0)
                {
                    int szorzo = Szorzo(sorsoltSzamok, aktualisTippek);
                    int nyeremeny = szorzo * aktualisTet * 200;
                    txtNyeremeny.Text = nyeremeny > 0 ? nyeremeny.ToString() : "0";
                }
                else
                {
                    txtNyeremeny.Text = "";
                }
            }
            catch
            {
            }
        }

        private int Szorzo(List<int> kenoSzamai, List<int> tippek)
        {
            Dictionary<String, int> nyeroParok = new Dictionary<string, int>(){
                {"10-10",1000000}, {"10-9",8000}, {"10-8",350}, {"10-7",30}, {"10-6",3}, {"10-5",1}, {"10-0",2},
                {"9-9",100000}, {"9-8",1200}, {"9-7",100}, {"9-6",12}, {"9-5",3}, {"9-0",1},
                {"8-8",20000}, {"8-7",350}, {"8-6",25}, {"8-5",5}, {"8-0",1},
                {"7-7",5000}, {"7-6",60}, {"7-5",6}, {"7-4",1}, {"7-0",1},
                {"6-6",500}, {"6-5",20}, {"6-4",3}, {"6-0",1},
                {"5-5",200}, {"5-4",10}, {"5-3",2},
                {"4-4",100}, {"4-3",2},
                {"3-3",15}, {"3-2",1},
                {"2-2",6},
                {"1-1",2}
            };
            int jatekTipus = tippek.Count;
            int talalatokSzama = 0;
            foreach (int tipp in tippek)
            {
                if (kenoSzamai.Contains(tipp))
                    talalatokSzama++;
            }
            string kulcs = jatekTipus + "-" + talalatokSzama;

            if (nyeroParok.ContainsKey(kulcs))
                return nyeroParok[kulcs];
            else
                return 0;
        }
    }
}
