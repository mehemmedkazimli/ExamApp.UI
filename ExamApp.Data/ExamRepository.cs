using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace ExamApp.Data
{
    public interface IExamRepository
    {
        List<Subject> GetSubjects();
        void AddSubject(Subject s);
        void DeleteSubject(int id);

        List<Student> GetStudents();
        void AddStudent(Student s);
        void DeleteStudent(int id);

        List<ExamResult> GetResults();
        void AddResult(ExamResult r);
        void DeleteResult(int id);
    }

    public class ExamRepository : IExamRepository
    {
        public List<Subject> GetSubjects()
        {
            using (var db = new ExamContext()) return db.Subjects.ToList();
        }

        public void AddSubject(Subject s)
        {
            using (var db = new ExamContext()) { db.Subjects.Add(s); db.SaveChanges(); }
        }

        public void DeleteSubject(int id)
        {
            using (var db = new ExamContext())
            {
                var x = db.Subjects.Find(id);
                if (x != null) { db.Subjects.Remove(x); db.SaveChanges(); }
            }
        }

        public List<Student> GetStudents()
        {
            using (var db = new ExamContext()) return db.Students.ToList();
        }

        public void AddStudent(Student s)
        {
            using (var db = new ExamContext()) { db.Students.Add(s); db.SaveChanges(); }
        }

        public void DeleteStudent(int id)
        {
            using (var db = new ExamContext())
            {
                var x = db.Students.Find(id);
                if (x != null) { db.Students.Remove(x); db.SaveChanges(); }
            }
        }

        public List<ExamResult> GetResults()
        {
            using (var db = new ExamContext())
            {
                return db.ExamResults
                    .Include(x => x.Student)
                    .Include(x => x.Subject)
                    .ToList();
            }
        }

        public void AddResult(ExamResult r)
        {
            using (var db = new ExamContext()) { db.ExamResults.Add(r); db.SaveChanges(); }
        }

        public void DeleteResult(int id)
        {
            using (var db = new ExamContext())
            {
                var x = db.ExamResults.Find(id);
                if (x != null) { db.ExamResults.Remove(x); db.SaveChanges(); }
            }
        }
    }
}