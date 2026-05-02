using CalendarAppointmentApp.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace CalendarAppointmentApp
{
    public partial class AddAppointmentWindow : Window
    {
        public AppointmentInput? AppointmentInput { get; private set; }

        public AddAppointmentWindow(DateTime defaultStart)
        {
            InitializeComponent();

            LoadTimeSlots();

            DatePicker.SelectedDate = defaultStart.Date;
            StartTimeComboBox.SelectedItem = defaultStart.ToString("HH:mm");
            EndTimeComboBox.SelectedItem = defaultStart.AddHours(1).ToString("HH:mm");

            ReminderComboBox.SelectedIndex = 0;
        }

        private void LoadTimeSlots()
        {
            StartTimeComboBox.Items.Clear();
            EndTimeComboBox.Items.Clear();

            for (int hour = 7; hour <= 21; hour++)
            {
                AddTimeSlot($"{hour:00}:00");
                AddTimeSlot($"{hour:00}:30");
            }
        }

        private void AddTimeSlot(string time)
        {
            StartTimeComboBox.Items.Add(time);
            EndTimeComboBox.Items.Add(time);
        }

        private void ReminderCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            ReminderPanel.IsEnabled = ReminderCheckBox.IsChecked == true;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            ErrorTextBlock.Text = "";

            string name = NameTextBox.Text.Trim();
            string location = LocationTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                ErrorTextBlock.Text = "Tên cuộc hẹn không được để trống.";
                return;
            }

            if (DatePicker.SelectedDate == null)
            {
                ErrorTextBlock.Text = "Vui lòng chọn ngày.";
                return;
            }

            if (StartTimeComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Vui lòng chọn giờ bắt đầu.";
                return;
            }

            if (EndTimeComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Vui lòng chọn giờ kết thúc.";
                return;
            }

            DateTime selectedDate = DatePicker.SelectedDate.Value.Date;
            DateTime start = BuildDateTime(selectedDate, StartTimeComboBox.SelectedItem.ToString()!);
            DateTime end = BuildDateTime(selectedDate, EndTimeComboBox.SelectedItem.ToString()!);

            if (end <= start)
            {
                ErrorTextBlock.Text = "Thời gian kết thúc phải lớn hơn thời gian bắt đầu.";
                return;
            }

            bool hasReminder = ReminderCheckBox.IsChecked == true;
            int reminderMinutes = 0;

            if (hasReminder)
            {
                ComboBoxItem? selectedReminder = ReminderComboBox.SelectedItem as ComboBoxItem;

                if (selectedReminder == null)
                {
                    ErrorTextBlock.Text = "Vui lòng chọn thời gian reminder.";
                    return;
                }

                reminderMinutes = int.Parse(selectedReminder.Content.ToString()!);
            }

            AppointmentInput = new AppointmentInput
            {
                Name = name,
                Location = location,
                Start = start,
                End = end,
                HasReminder = hasReminder,
                ReminderMinutesBefore = reminderMinutes
            };

            DialogResult = true;
            Close();
        }

        private DateTime BuildDateTime(DateTime date, string time)
        {
            string[] parts = time.Split(':');

            int hour = int.Parse(parts[0]);
            int minute = int.Parse(parts[1]);

            return date.AddHours(hour).AddMinutes(minute);
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
