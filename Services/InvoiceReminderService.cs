using Finlab.Models;

namespace Finlab.Services
{
    public class InvoiceReminderService 
    {
        private readonly List<InvoiceReminder> _reminders = new();

        public async Task<List<InvoiceReminder>> GetActiveRemindersAsync()
        {
            return await Task.FromResult(
                _reminders.Where(r => r.IsActive && r.Status != ReminderStatus.Paid).ToList()
            );
        }

        public async Task<List<InvoiceReminder>> GetOverdueInvoicesAsync()
        {
            return await Task.FromResult(
                _reminders.Where(r => r.IsActive
                                    && r.DueDate.HasValue
                                    && r.DueDate.Value < DateTime.Today
                                    && r.Status != ReminderStatus.Paid).ToList()
            );
        }

        public async Task<List<InvoiceReminder>> GetDueTodayAsync()
        {
            return await Task.FromResult(
                _reminders.Where(r => r.IsActive
                                    && r.DueDate.HasValue
                                    && r.DueDate.Value.Date == DateTime.Today
                                    && r.Status != ReminderStatus.Paid).ToList()
            );
        }

        public async Task<List<InvoiceReminder>> GetDueThisWeekAsync()
        {
            var startOfWeek = DateTime.Today;
            var endOfWeek = startOfWeek.AddDays(7);

            return await Task.FromResult(
                _reminders.Where(r => r.IsActive
                                    && r.DueDate.HasValue
                                    && r.DueDate.Value >= startOfWeek
                                    && r.DueDate.Value <= endOfWeek
                                    && r.Status != ReminderStatus.Paid).ToList()
            );
        }

        public async Task<bool> MarkAsPaidAsync(int id)
        {
            var reminder = _reminders.FirstOrDefault(r => r.Id == id);
            if (reminder != null)
            {
                reminder.Status = ReminderStatus.Paid;
                reminder.IsActive = false;
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        public async Task<bool> SendReminderAsync(int id)
        {
            var reminder = _reminders.FirstOrDefault(r => r.Id == id);
            if (reminder != null)
            {
                reminder.LastReminderSent = DateTime.UtcNow;
                reminder.ReminderCount++;
                reminder.Status = ReminderStatus.Sent;
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        public async Task<bool> ConfirmInvoiceAsync(int id)
        {
            var reminder = _reminders.FirstOrDefault(r => r.Id == id);
            if (reminder != null)
            {
                reminder.Status = ReminderStatus.Sent;
                return await Task.FromResult(true);
            }
            return await Task.FromResult(false);
        }

        public async Task<InvoiceReminder> CreateReminderAsync(InvoiceReminder reminder)
        {
            reminder.Id = _reminders.Count + 1;
            reminder.CreatedDate = DateTime.UtcNow;
            reminder.IsActive = true;
            reminder.Status = ReminderStatus.Pending;
            _reminders.Add(reminder);
            return await Task.FromResult(reminder);
        }

        public async Task<int> GetReminderCountAsync()
        {
            return await Task.FromResult(_reminders.Count(r => r.IsActive));
        }

        // ✅ Priority is int in your model, so we filter by int
        public async Task<List<InvoiceReminder>> GetByPriorityAsync(int priority)
        {
            return await Task.FromResult(
                _reminders.Where(r => r.IsActive && r.Priority == priority).ToList()
            );
        }
    }
}
