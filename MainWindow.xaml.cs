using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace lb22oop
{
    public partial class MainWindow : Window
    {
        private int documentCounter = 1;

        public MainWindow()
        {
            InitializeComponent();

            cmbFontFamily.ItemsSource = Fonts.SystemFontFamilies.OrderBy(f => f.Source);
            cmbFontSize.ItemsSource = new List<double>() { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

            CreateNewDocument();
        }

        private RichTextBox CurrentEditor()
        {
            TabItem tab = tabDocuments.SelectedItem as TabItem;

            if (tab == null)
            {
                return null;
            }

            return tab.Content as RichTextBox;
        }

        private void CreateNewDocument()
        {
            RichTextBox editor = new RichTextBox();
            editor.FontSize = 14;
            editor.AcceptsTab = true;
            editor.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            editor.SelectionChanged += Editor_SelectionChanged;

            TabItem tab = new TabItem();
            tab.Header = "Документ " + documentCounter;
            tab.Content = editor;
            tab.Tag = "";

            tabDocuments.Items.Add(tab);
            tabDocuments.SelectedItem = tab;

            documentCounter++;
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            CreateNewDocument();
        }

        private void Open_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "RTF файли (*.rtf)|*.rtf|Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                CreateNewDocument();

                RichTextBox editor = CurrentEditor();
                TabItem tab = tabDocuments.SelectedItem as TabItem;

                TextRange range = new TextRange(editor.Document.ContentStart, editor.Document.ContentEnd);

                using (FileStream fileStream = new FileStream(dialog.FileName, FileMode.Open))
                {
                    if (Path.GetExtension(dialog.FileName).ToLower() == ".rtf")
                    {
                        range.Load(fileStream, DataFormats.Rtf);
                    }
                    else
                    {
                        range.Load(fileStream, DataFormats.Text);
                    }
                }

                tab.Header = Path.GetFileName(dialog.FileName);
                tab.Tag = dialog.FileName;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();
            TabItem tab = tabDocuments.SelectedItem as TabItem;

            if (editor == null || tab == null)
            {
                MessageBox.Show("Немає активного документа");
                return;
            }

            string path = tab.Tag as string;

            if (string.IsNullOrEmpty(path))
            {
                SaveFileDialog dialog = new SaveFileDialog();
                dialog.Filter = "RTF файли (*.rtf)|*.rtf";
                dialog.DefaultExt = "rtf";

                if (dialog.ShowDialog() == true)
                {
                    path = dialog.FileName;
                    tab.Tag = path;
                    tab.Header = Path.GetFileName(path);
                }
                else
                {
                    return;
                }
            }

            TextRange range = new TextRange(editor.Document.ContentStart, editor.Document.ContentEnd);

            using (FileStream fileStream = new FileStream(path, FileMode.Create))
            {
                range.Save(fileStream, DataFormats.Rtf);
            }

            MessageBox.Show("Документ збережено");
        }

        private void Bold_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null)
            {
                EditingCommands.ToggleBold.Execute(null, editor);
            }
        }

        private void Italic_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null)
            {
                EditingCommands.ToggleItalic.Execute(null, editor);
            }
        }

        private void Underline_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null)
            {
                EditingCommands.ToggleUnderline.Execute(null, editor);
            }
        }

        private void FontFamily_Changed(object sender, SelectionChangedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null && cmbFontFamily.SelectedItem != null)
            {
                editor.Selection.ApplyPropertyValue(TextElement.FontFamilyProperty, cmbFontFamily.SelectedItem);
            }
        }

        private void FontSize_Changed(object sender, TextChangedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null && !string.IsNullOrWhiteSpace(cmbFontSize.Text))
            {
                editor.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, cmbFontSize.Text);
            }
        }

        private void AlignLeft_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null)
            {
                editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Left);
            }
        }

        private void AlignCenter_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null)
            {
                editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Center);
            }
        }

        private void AlignRight_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor != null)
            {
                editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Right);
            }
        }

        private void Image_Click(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor == null)
            {
                MessageBox.Show("Немає активного документа");
                return;
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Зображення|*.png;*.jpg;*.jpeg;*.bmp;*.gif";

            if (dialog.ShowDialog() == true)
            {
                BitmapImage bitmap = new BitmapImage(new Uri(dialog.FileName));

                Image image = new Image();
                image.Source = bitmap;
                image.Width = 250;

                InlineUIContainer container = new InlineUIContainer(image, editor.CaretPosition);
            }
        }

        private void Editor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            RichTextBox editor = CurrentEditor();

            if (editor == null)
            {
                return;
            }

            object temp = editor.Selection.GetPropertyValue(TextElement.FontWeightProperty);
            btnBold.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(FontWeights.Bold);

            temp = editor.Selection.GetPropertyValue(TextElement.FontStyleProperty);
            btnItalic.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(FontStyles.Italic);

            temp = editor.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
            btnUnderline.IsChecked = (temp != DependencyProperty.UnsetValue) && temp.Equals(TextDecorations.Underline);

            temp = editor.Selection.GetPropertyValue(TextElement.FontFamilyProperty);
            if (temp != DependencyProperty.UnsetValue)
            {
                cmbFontFamily.SelectedItem = temp;
            }

            temp = editor.Selection.GetPropertyValue(TextElement.FontSizeProperty);
            if (temp != DependencyProperty.UnsetValue)
            {
                cmbFontSize.Text = temp.ToString();
            }
        }
    }
}