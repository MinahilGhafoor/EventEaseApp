using System.Collections.Generic;
namespace EventEaseApp.Services
{
public class AttendenceService
{
    private Dictionary<int, List<string>> attendence = new();
    public void Register(int eventId, string name)
    {
        if (!attendence.ContainsKey(eventId))
        {
            attendence[eventId] = new List<string>();
        }
        attendence[eventId].Add(name);
    }

    public List<string> GetAttendes(int eventId)
    {
        return attendence.ContainsKey(eventId) ? attendence[eventId] : new List<string>();
    }

}
}