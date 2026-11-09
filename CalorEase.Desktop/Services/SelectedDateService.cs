using System;

namespace CalorEase.Desktop.Services;

public class SelectedDateService
{
	private DateTime _selectedDate = DateTime.Today;

	public event Action<DateTime>? SelectedDateChanged;

	public DateTime SelectedDate
	{
		get => _selectedDate;
		set
		{
			if (_selectedDate != value)
			{
				_selectedDate = value;
				SelectedDateChanged?.Invoke(value);
			}
		}
	}
}
