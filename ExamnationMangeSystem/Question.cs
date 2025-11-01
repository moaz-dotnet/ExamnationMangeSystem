
public enum QuestionLevel
{
    Easy,
    Hard
}

public abstract class Question
{
    
    public string QuestionText { get; set; }
    public QuestionLevel LevelQuest { get; set; }
    public double Marks { get; set; } 

    public Question(string questionText, QuestionLevel level, double marks)
    {
        QuestionText = questionText;
        LevelQuest = level;
        Marks = marks;
    }

    public abstract void Display();

   
    public abstract bool CheckAnswer(string userAnswer);
}