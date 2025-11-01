class ChooseOneQuestion : Question
{
    
    public List<string> Options { get; set; } = new List<string>();

    // الإجابة الصحيحة هي "رقم" الاختيار (index)
    public int CorrectAnswerIndex { get; set; }

    public ChooseOneQuestion(string questionText, QuestionLevel level, double marks, List<string> options, int correctIndex)
        : base(questionText, level, marks)
    {
        Options = options;
        CorrectAnswerIndex = correctIndex;
    }

    public override void Display()
    {
        Console.WriteLine($"\n{QuestionText} (Level: {LevelQuest}, Marks: {Marks})");
       
        for (int i = 0; i < Options.Count; i++)
        {

            Console.WriteLine($"{i + 1}. {Options[i]}");
        }
    }

    public override bool CheckAnswer(string userAnswer)
    {
 
        if (int.TryParse(userAnswer, out int answerIndex))
        {
           
            return (answerIndex - 1) == CorrectAnswerIndex;
        }
        return false; // إذا أدخل نصًا بدلاً من رقم
    }
}

