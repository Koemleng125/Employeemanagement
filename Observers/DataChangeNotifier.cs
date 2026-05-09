using System;
using System.Collections.Generic;

namespace EmployeeMNM.Observers
{
    // ============================================================
    // Observer Pattern
    // Notifies Dashboard (and any other observer) when data changes.
    // ============================================================

    /// <summary>
    /// Types of data-change events the system can raise.
    /// </summary>
    public enum DataChangeType
    {
        EmployeeAdded,
        EmployeeUpdated,
        EmployeeDeleted,
        AttendanceAdded,
        AttendanceUpdated,
        AttendanceDeleted,
        DepartmentChanged,
        PositionChanged,
        SalaryChanged
    }

    /// <summary>
    /// Event data carried by a notification.
    /// </summary>
    public class DataChangeEventArgs : EventArgs
    {
        public DataChangeType ChangeType { get; }
        public string Message { get; }
        public DateTime Timestamp { get; }

        public DataChangeEventArgs(DataChangeType changeType, string message = "")
        {
            ChangeType = changeType;
            Message = message;
            Timestamp = DateTime.Now;
        }
    }

    // ── IObserver / ISubject interfaces ──────────────────────────────────────

    /// <summary>Observer contract.</summary>
    public interface IDataObserver
    {
        void OnDataChanged(object sender, DataChangeEventArgs e);
    }

    /// <summary>Subject (publisher) contract.</summary>
    public interface IDataSubject
    {
        void RegisterObserver(IDataObserver observer);
        void RemoveObserver(IDataObserver observer);
        void NotifyObservers(DataChangeType changeType, string message = "");
    }

    // ── Concrete Subject ─────────────────────────────────────────────────────

    /// <summary>
    /// Singleton event bus used throughout the application.
    /// Any form or service can publish / subscribe through this class.
    /// </summary>
    public sealed class DataChangeNotifier : IDataSubject
    {
        private static DataChangeNotifier _instance;
        private static readonly object _lock = new object();

        private readonly List<IDataObserver> _observers = new List<IDataObserver>();

        private DataChangeNotifier() { }

        public static DataChangeNotifier Instance
        {
            get
            {
                if (_instance == null)
                    lock (_lock)
                        if (_instance == null)
                            _instance = new DataChangeNotifier();
                return _instance;
            }
        }

        public void RegisterObserver(IDataObserver observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void RemoveObserver(IDataObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers(DataChangeType changeType, string message = "")
        {
            var args = new DataChangeEventArgs(changeType, message);
            // Iterate over a copy so observers can safely unregister inside the callback
            foreach (var observer in new List<IDataObserver>(_observers))
                observer.OnDataChanged(this, args);
        }
    }
}
