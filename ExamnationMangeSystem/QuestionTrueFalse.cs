class QuestionTrueFalse : Question
{

    public bool CorrectAnswer { get; set; }

    public QuestionTrueFalse(string questionText, QuestionLevel level, double marks, bool correctAnswer)
        : base(questionText, level, marks) 
    {
        CorrectAnswer = correctAnswer;
    }

   
    public override void Display()
    {
        Console.WriteLine($"\n{QuestionText} (Level: {LevelQuest}, Marks: {Marks})");
        Console.WriteLine("1. True");
        Console.WriteLine("2. False");
    }

    public override bool CheckAnswer(string userAnswer)
    {
    
        bool answer;
        if (userAnswer.ToLower() == "1" || userAnswer.ToLower() == "true")
        {
            answer = true;
        }
        else
        {
            answer = false;
        }

        return answer == CorrectAnswer;
    }
}