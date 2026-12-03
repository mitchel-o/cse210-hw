
public abstract class Goal
{
    private string _name;
    private string _description;
    private int _points;
    private bool _isComplete;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
        _isComplete = false;
    }

    public abstract int RecordEvent();

    public virtual bool IsComplete()
    {
        return _isComplete;
    }

    public virtual string GetDetailsString()
    {
        return $"{_name} ({_description})";
    }


    public string GetName()
    {
        return _name;
    }

    public int GetPoints()
    {
        return _points;
    }

    public void SetComplete()
    {
        _isComplete = true;
    }
    public string GetDescription()
    {
        return _description;
    }
    public virtual string GetSaveString()
    {
        return "";
    }

}
