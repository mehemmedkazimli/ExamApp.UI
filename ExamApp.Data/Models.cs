using System.Collections.Generic;

namespace ExamApp.Data
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string Name { get; set; }
        public List<ExamResult> Results { get; set; }
    }

    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string GroupName { get; set; }
        public List<ExamResult> Results { get; set; }
    }

    public class ExamResult
    {
        public int ExamResultId { get; set; }
        public int StudentId { get; set; }
        public int SubjectId { get; set; }
        public int Score { get; set; }
        public Student Student { get; set; }
        public Subject Subject { get; set; }
    }
}