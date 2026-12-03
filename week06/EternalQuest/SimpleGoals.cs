
public class SimpleGoal : Goal
{
    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        if (!IsComplete())
        {
            SetComplete();
            return GetPoints();
        }

        return 0;
    }
    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        return $"{status} {GetName()} ({GetPoints()} points)";
    }
    public override string GetSaveString()
    {
        return $"SimpleGoal|{GetName()}|{GetDescription()}|" +
               $"{GetPoints()}|{IsComplete()}";
    }

}
