using CalendarAppointmentApp.Models;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CalendarAppointmentApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<AppointmentItem> appointments = new ObservableCollection<AppointmentItem>();
        private ObservableCollection<GroupMeetingItem> groupMeetings = new ObservableCollection<GroupMeetingItem>();

        public MainWindow()
        {
            InitializeComponent();

            LoadTimeSlots();
            LoadSampleData();

            AppointmentGrid.ItemsSource = appointments;
            GroupMeetingList.ItemsSource = groupMeetings;

            ActiveDatePicker.SelectedDate = DateTime.Today;
            ActiveTimeComboBox.SelectedIndex = 2;
        }

        private void LoadTimeSlots()
        {
            ActiveTimeComboBox.Items.Clear();

            for (int hour = 7; hour <= 20; hour++)
            {
                ActiveTimeComboBox.Items.Add($"{hour:00}:00");
                ActiveTimeComboBox.Items.Add($"{hour:00}:30");
            }
        }

        private void LoadSampleData()
        {
            appointments.Add(new AppointmentItem
            {
                Name = "Study OOAD",
                Location = "Library",
                Start = DateTime.Today.AddHours(8),
                End = DateTime.Today.AddHours(9),
                HasReminder = true,
                ReminderMinutesBefore = 15,
                Status = "Personal Appointment"
            });

            groupMeetings.Add(new GroupMeetingItem
            {
                Name = "OOAD Meeting",
                Start = DateTime.Today.AddHours(10),
                End = DateTime.Today.AddHours(11),
                ParticipantCount = 3
            });

            groupMeetings.Add(new GroupMeetingItem
            {
                Name = "Project Demo",
                Start = DateTime.Today.AddHours(14),
                End = DateTime.Today.AddHours(15),
                ParticipantCount = 5
            });
        }

        private void AddAppointment_Click(object sender, RoutedEventArgs e)
        {
            DateTime selectedStart = GetActiveDateTime();

            while (true)
            {
                AddAppointmentWindow addWindow = new AddAppointmentWindow(selectedStart);
                addWindow.Owner = this;

                bool? result = addWindow.ShowDialog();

                if (result != true || addWindow.AppointmentInput == null)
                    return;

                AppointmentInput input = addWindow.AppointmentInput;

                AppointmentItem? conflictAppointment = FindConflict(input.Start, input.End);

                if (conflictAppointment != null)
                {
                    MessageBoxResult conflictResult = MessageBox.Show(
                        $"Bạn đã có cuộc hẹn trong khoảng thời gian này:\n\n" +
                        $"{conflictAppointment.Name}\n" +
                        $"{conflictAppointment.Start:dd/MM/yyyy HH:mm} - {conflictAppointment.End:HH:mm}\n\n" +
                        $"Yes = Thay thế cuộc hẹn cũ\n" +
                        $"No = Chọn thời gian khác\n" +
                        $"Cancel = Hủy thao tác",
                        "Conflict Warning",
                        MessageBoxButton.YesNoCancel,
                        MessageBoxImage.Warning);

                    if (conflictResult == MessageBoxResult.Yes)
                    {
                        appointments.Remove(conflictAppointment);
                        AddNewAppointment(input, "Personal Appointment");
                        ShowSuccess();
                        return;
                    }

                    if (conflictResult == MessageBoxResult.No)
                    {
                        selectedStart = input.Start;
                        continue;
                    }

                    return;
                }

                GroupMeetingItem? matchingMeeting = FindMatchingGroupMeeting(input);

                if (matchingMeeting != null)
                {
                    MessageBoxResult joinResult = MessageBox.Show(
                        $"Có một group meeting trùng tên và thời lượng:\n\n" +
                        $"{matchingMeeting.Name}\n" +
                        $"{matchingMeeting.Start:dd/MM/yyyy HH:mm} - {matchingMeeting.End:HH:mm}\n\n" +
                        $"Bạn có muốn tham gia group meeting này không?",
                        "Join Group Meeting",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (joinResult == MessageBoxResult.Yes)
                    {
                        matchingMeeting.ParticipantCount++;

                        appointments.Add(new AppointmentItem
                        {
                            Name = matchingMeeting.Name,
                            Location = "Group Meeting",
                            Start = matchingMeeting.Start,
                            End = matchingMeeting.End,
                            HasReminder = input.HasReminder,
                            ReminderMinutesBefore = input.ReminderMinutesBefore,
                            Status = "Joined Group Meeting"
                        });

                        GroupMeetingList.Items.Refresh();
                        ShowSuccess();
                        return;
                    }
                }

                AddNewAppointment(input, "Personal Appointment");
                ShowSuccess();
                return;
            }
        }

        private DateTime GetActiveDateTime()
        {
            DateTime selectedDate = ActiveDatePicker.SelectedDate ?? DateTime.Today;

            string selectedTime = ActiveTimeComboBox.SelectedItem?.ToString() ?? "08:00";
            string[] parts = selectedTime.Split(':');

            int hour = int.Parse(parts[0]);
            int minute = int.Parse(parts[1]);

            return selectedDate.Date.AddHours(hour).AddMinutes(minute);
        }

        private AppointmentItem? FindConflict(DateTime start, DateTime end)
        {
            return appointments.FirstOrDefault(a =>
                start < a.End && end > a.Start);
        }

        private GroupMeetingItem? FindMatchingGroupMeeting(AppointmentInput input)
        {
            TimeSpan inputDuration = input.End - input.Start;

            return groupMeetings.FirstOrDefault(g =>
                g.Name.Equals(input.Name, StringComparison.OrdinalIgnoreCase)
                && g.Duration == inputDuration);
        }

        private void AddNewAppointment(AppointmentInput input, string status)
        {
            appointments.Add(new AppointmentItem
            {
                Name = input.Name,
                Location = input.Location,
                Start = input.Start,
                End = input.End,
                HasReminder = input.HasReminder,
                ReminderMinutesBefore = input.ReminderMinutesBefore,
                Status = status
            });
        }

        private void ShowSuccess()
        {
            MessageBox.Show(
                "Thêm lịch hẹn thành công.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}