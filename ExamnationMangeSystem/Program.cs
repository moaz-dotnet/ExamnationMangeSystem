using ExamnationMangeSystem;
using System.Linq;

internal class Program
{
    static void Main(string[] args)
    {
        List<Student> students = new List<Student>();
        List<Question> questionBank = new List<Question>();

        while (true)
        {
            Console.WriteLine("\n--- Examination Management System ---");
            Console.WriteLine("1. Student Mode");
            Console.WriteLine("2. Professor Mode");
            Console.WriteLine("0. Exit");
            Console.Write("Enter your mode: ");

           
            int input = int.Parse(Console.ReadLine());

            if (input == 0)
                break;

            switch (input)
            {
                case 1:
                    Console.WriteLine("--- Student Mode: Start Exam ---");
                    if (questionBank.Count == 0)
                    {
                        Console.WriteLine("The question bank is empty. Please ask the professor to add questions.");
                        break;
                    }

                    double totalScore = 0;
                    double totalMarks = 0;
                    foreach (Question q in questionBank)
                    {
                        q.Display();
                        Console.Write("Your answer: ");
                        string studentAnswer = Console.ReadLine();

                     
                        if (q.CheckAnswer(studentAnswer))
                        {
                            Console.WriteLine("Correct! +{0} Marks", q.Marks);
                            totalScore += q.Marks;
                        }
                        else
                        {
                            Console.WriteLine("Incorrect.");
                        }
                        totalMarks += q.Marks;
                    }
                    Console.WriteLine("\n--- Exam Finished! ---");
                    Console.WriteLine($"Your final score is: {totalScore} out of {totalMarks}");
                    break;

               
                    Console.WriteLine("--- Professor Mode: Add Questions ---");

                    Console.Write("How many questions do you want to add? ");
                   
                    int numberOfQuestions = int.Parse(Console.ReadLine());

                    for (int i = 0; i < numberOfQuestions; i++)
                    {
                        Console.WriteLine($"\n--- Adding Question {i + 1} of {numberOfQuestions} ---");
                        Console.WriteLine("Select question type:");
                        Console.WriteLine("1. Choose One");
                        Console.WriteLine("2. Multiple Choice");
                        Console.WriteLine("3. True or False");
                        Console.Write("Type (1-3): ");

                        
                        int type = int.Parse(Console.ReadLine());

                        Console.Write("Enter question text: ");
                        string questionText = Console.ReadLine();

                        Console.Write("Enter level (0 for Easy, 1 for Hard): ");
                       
                        QuestionLevel level = (QuestionLevel)int.Parse(Console.ReadLine());

                        Console.Write("Enter marks for this question: ");
                  
                        double marks = double.Parse(Console.ReadLine());

                        Question newQuestion = null;
                        switch (type)
                        {
                            case 1: // Choose One
                                List<string> options = new List<string>();
                                Console.Write("Option 1: "); options.Add(Console.ReadLine());
                                Console.Write("Option 2: "); options.Add(Console.ReadLine());
                                Console.Write("Option 3: "); options.Add(Console.ReadLine());

                                Console.Write("Enter correct answer number (1, 2, or 3): ");
                               
                                int correctIndex = int.Parse(Console.ReadLine()) - 1;

                                newQuestion = new ChooseOneQuestion(questionText, level, marks, options, correctIndex);
                                break;

                            case 2: 
                                List<string> multiOptions = new List<string>();
                                Console.Write("Option 1: "); multiOptions.Add(Console.ReadLine());
                                Console.Write("Option 2: "); multiOptions.Add(Console.ReadLine());
                                Console.Write("Option 3: "); multiOptions.Add(Console.ReadLine());
                                Console.Write("Option 4: "); multiOptions.Add(Console.ReadLine());

                                Console.Write("Enter correct answers (e.g., '1,3'): ");
                                string correctAnswersString = Console.ReadLine();

                                
                                List<int> correctIndices = correctAnswersString.Split(',')
                                    .Select(s => int.Parse(s.Trim()) - 1)
                                    .ToList();

                                newQuestion = new MultipleChoiceQuestion(questionText, level, marks, multiOptions, correctIndices);
                                break;

                            case 3: 
                                Console.Write("Enter correct answer (true or false): ");
                               
                                bool boolAns = bool.Parse(Console.ReadLine());

                                newQuestion = new QuestionTrueFalse(questionText, level, marks, boolAns);
                                break;

                            default:
                                Console.WriteLine("Invalid type. Skipping this question.");
                                i--; 
                                break;
                        }

                        if (newQuestion != null)
                        {
                            questionBank.Add(newQuestion);
                            Console.WriteLine("Question added successfully!");
                        }
                    }
                    break;

                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }
        }
    }
}