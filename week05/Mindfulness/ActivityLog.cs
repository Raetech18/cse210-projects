using System;
using System.Collections.Generic;
using System.IO;

public class ActivityLog
{
    private string _filename;
    private Dictionary<string, int> _timesCompleted;
    private Dictionary<string, int> _secondsSpent;

    public ActivityLog(string filename)
    {
        _filename = filename;
        _timesCompleted = new Dictionary<string, int>();
        _secondsSpent = new Dictionary<string, int>();
    }

    public void Record(string activityName, int seconds)
    {
        if (!_timesCompleted.ContainsKey(activityName))
        {
            _timesCompleted[activityName] = 0;
            _secondsSpent[activityName] = 0;
        }

        _timesCompleted[activityName]++;
        _secondsSpent[activityName] += seconds;
    }

    public void Load()
    {
        if (!File.Exists(_filename))
        {
            return;
        }

        foreach (string line in File.ReadAllLines(_filename))
        {
            string[] parts = line.Split('|');
            if (parts.Length == 3 && int.TryParse(parts[1], out int times) && int.TryParse(parts[2], out int seconds))
            {
                _timesCompleted[parts[0]] = times;
                _secondsSpent[parts[0]] = seconds;
            }
        }
    }

    public void Save()
    {
        List<string> lines = new List<string>();
        foreach (string name in _timesCompleted.Keys)
        {
            lines.Add($"{name}|{_timesCompleted[name]}|{_secondsSpent[name]}");
        }
        File.WriteAllLines(_filename, lines);
    }

    public void Display()
    {
        Console.WriteLine("Your mindfulness log:");
        Console.WriteLine();

        if (_timesCompleted.Count == 0)
        {
            Console.WriteLine("No activities completed yet.");
            return;
        }

        foreach (string name in _timesCompleted.Keys)
        {
            Console.WriteLine($"{name}: {_timesCompleted[name]} session(s), {_secondsSpent[name]} seconds total");
        }
    }
}