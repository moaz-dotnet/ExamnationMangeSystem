class MultipleChoiceQuestion : Question
{
    
    public List<string> Options { get; set; } = new List<string>();

   
    public List<int> CorrectAnswersIndices { get; set; } = new List<int>();

    public MultipleChoiceQuestion(
        string questionText,
        QuestionLevel level,
        double marks,
        List<string> options,
        List<int> correctIndices)
        : base(questionText, level, marks)
    {
        Options = options;
        CorrectAnswersIndices = correctIndices;
        
        CorrectAnswersIndices.Sort();
    }


    public override void Display()
    {
        Console.WriteLine($"\n{QuestionText} (Level: {LevelQuest}, Marks: {Marks})");
        Console.WriteLine("(You can choose more than one answer, e.g., '1,3')"); 
        for (int i = 0; i < Options.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {Options[i]}");
        }
    }

   
    public override bool CheckAnswer(string userAnswer)
    {
       
            // "1,3" -> ["1", "3"]
            string[] parts = userAnswer.Split(',');

            // ["1", "3"] -> [1, 3] -> [0, 2]
            List<int> studentIndices = parts
                .Select(part => int.Parse(part.Trim()) - 1) 
                .OrderBy(index => index) 
                .ToList();

           
            return studentIndices.SequenceEqual(CorrectAnswersIndices);
        }
        
    }
