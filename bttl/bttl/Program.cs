using System;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace baitaptrenlop
{
    // Lớp Student theo yêu cầu bài tập
    public class Student
    {
        private string studentID;
        private string fullName;
        private float averageScore;
        private string faculty;

        public string StudentID { get => studentID; set => studentID = value; }
        public string FullName { get => fullName; set => fullName = value; }
        public float AverageScore { get => averageScore; set => averageScore = value; }
        public string Faculty { get => faculty; set => faculty = value; }

        public Student() { }

        public Student(string studentID, string fullName, float averageScore, string faculty)
        {
            this.studentID = studentID;
            this.fullName = fullName;
            this.averageScore = averageScore;
            this.faculty = faculty;
        }

        public void Input()
        {
            Console.Write("Nhập MSSV: ");
            StudentID = Console.ReadLine();
            Console.Write("Nhập Họ tên Sinh viên: ");
            FullName = Console.ReadLine();
            Console.Write("Nhập Điểm TB: ");
            float score;
            while (!float.TryParse(Console.ReadLine(), out score))
            {
                Console.Write("Giá trị không hợp lệ. Nhập lại Điểm TB (số thực): ");
            }
            AverageScore = score;
            Console.Write("Nhập Khoa: ");
            Faculty = Console.ReadLine();
        }

        public void Show()
        {
            Console.WriteLine("MSSV:{0}  Họ Tên:{1}  Khoa:{2}  ĐiểmTB:{3}", this.StudentID, this.FullName, this.Faculty, this.AverageScore);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var studentList = new List<Student>
            {
                new Student("SV001", "Nguyen Van A", 8.5f, "CNTT"),
                new Student("SV002", "Tran Thi B", 6.2f, "KT"),
                new Student("SV003", "Le Van C", 4.8f, "CNTT"),
                new Student("SV004", "Pham Thi D", 9.1f, "CNTT"),
                new Student("SV005", "Hoang E", 7.0f, "QT"),
            };

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine(new string('=', 60));
                Console.WriteLine("        QUẢN LÝ SINH VIÊN - MENU CHỨC NĂNG");
                Console.WriteLine(new string('-', 60));
                Console.WriteLine(" 1. Thêm sinh viên");
                Console.WriteLine(" 2. Hiển thị danh sách sinh viên");
                Console.WriteLine(" 3. Hiển thị sinh viên thuộc khoa 'CNTT'");
                Console.WriteLine(" 4. Hiển thị sinh viên có điểm TB >= 5");
                Console.WriteLine(" 5. Hiển thị danh sách sắp theo điểm TB tăng dần");
                Console.WriteLine(" 6. Hiển thị sinh viên có điểm TB >=5 và thuộc khoa 'CNTT'");
                Console.WriteLine(" 7. Hiển thị sinh viên có điểm TB cao nhất thuộc khoa 'CNTT'");
                Console.WriteLine(" 8. Thống kê số lượng theo xếp loại");
                Console.WriteLine(" 0. Thoát");
                Console.Write("Chọn chức năng (0-8): ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddStudent(studentList);
                        break;
                    case "2":
                        DisplayStudentList(studentList);
                        break;
                    case "3":
                        DisplayStudentsByFaculty(studentList, "CNTT");
                        break;
                    case "4":
                        DisplayStudentsWithHighAverageScore(studentList, 5.0f);
                        break;
                    case "5":
                        SortStudentsByAverageScore(studentList);
                        break;
                    case "6":
                        DisplayStudentsByFacultyAndScore(studentList, "CNTT", 5.0f);
                        break;
                    case "7":
                        DisplayStudentsWithHighestAverageScoreByFaculty(studentList, "CNTT");
                        break;
                    case "8":
                        DisplayGradeStatistics(studentList);
                        break;
                    case "0":
                        exit = true;
                        Console.WriteLine("Kết thúc chương trình.");
                        break;
                    default:
                        Console.WriteLine("Tùy chọn không hợp lệ. Vui lòng chọn lại.");
                        break;
                }

                Console.WriteLine();
            }
        }

        static void AddStudent(List<Student> studentList)
        {
            Console.WriteLine("=== Nhập thông tin sinh viên ===");
            Student student = new Student();
            student.Input();
            studentList.Add(student);
            Console.WriteLine("Thêm sinh viên thành công!");
        }

        static void DisplayStudentList(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sách chi tiết thông tin sinh viên ===");
            if (studentList == null || studentList.Count == 0)
            {
                Console.WriteLine("Không có sinh viên trong danh sách.");
                return;
            }

            // Header
            Console.WriteLine(new string('-', 70));
            Console.WriteLine("{0,-10} | {1,-30} | {2,-10} | {3,8}", "MSSV", "HỌ TÊN", "KHOA", "ĐTB");
            Console.WriteLine(new string('-', 70));

            // Rows
            foreach (Student student in studentList)
            {
                Console.WriteLine("{0,-10} | {1,-30} | {2,-10} | {3,8:F2}",
                    student.StudentID, Truncate(student.FullName, 30), student.Faculty, student.AverageScore);
            }
            Console.WriteLine(new string('-', 70));
        }

        // helper to avoid very long names breaking table
        static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength - 3) + "...";
        }

        static void DisplayStudentsByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine("=== Danh sách sinh viên thuộc khoa {0} ===", faculty);
            var students = studentList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighAverageScore(List<Student> studentList, float minDTB)
        {
            Console.WriteLine("=== Danh sách sinh viên có điểm TB >= {0} ===", minDTB);
            var students = studentList.Where(s => s.AverageScore >= minDTB).ToList();
            DisplayStudentList(students);
        }

        static void SortStudentsByAverageScore(List<Student> studentList)
        {
            Console.WriteLine("=== Danh sách sinh viên được sắp xếp theo điểm trung bình tăng dần ===");
            var sortedStudents = studentList.OrderBy(s => s.AverageScore).ToList();
            DisplayStudentList(sortedStudents);
        }

        static void DisplayStudentsByFacultyAndScore(List<Student> studentList, string faculty, float minDTB)
        {
            Console.WriteLine("=== Danh sách sinh viên có điểm TB >= {0} và thuộc khoa {1} ===", minDTB, faculty);
            var students = studentList.Where(s => s.AverageScore >= minDTB && s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase)).ToList();
            DisplayStudentList(students);
        }

        static void DisplayStudentsWithHighestAverageScoreByFaculty(List<Student> studentList, string faculty)
        {
            Console.WriteLine("=== Học sinh có điểm TB cao nhất thuộc khoa {0} ===", faculty);
            var studentsInFaculty = studentList.Where(s => s.Faculty.Equals(faculty, StringComparison.OrdinalIgnoreCase));
            if (!studentsInFaculty.Any())
            {
                Console.WriteLine("Không có sinh viên thuộc khoa {0}", faculty);
                return;
            }
            var maxScore = studentsInFaculty.Max(s => s.AverageScore);
            var topStudents = studentsInFaculty.Where(s => Math.Abs(s.AverageScore - maxScore) < 0.0001f).ToList();
            DisplayStudentList(topStudents);
        }

        static void DisplayGradeStatistics(List<Student> studentList)
        {
            Console.WriteLine("=== Thống kê số lượng theo xếp loại ===");
            var groups = new Dictionary<string, int>
            {
                { "Xuất sắc", 0 },
                { "Giỏi", 0 },
                { "Khá", 0 },
                { "Trung bình", 0 },
                { "Yếu", 0 },
                { "Kém", 0 }
            };

            foreach (var s in studentList)
            {
                var score = s.AverageScore;
                if (score >= 9.0f && score <= 10.0f) groups["Xuất sắc"]++;
                else if (score >= 8.0f && score < 9.0f) groups["Giỏi"]++;
                else if (score >= 7.0f && score < 8.0f) groups["Khá"]++;
                else if (score >= 5.0f && score < 7.0f) groups["Trung bình"]++;
                else if (score >= 4.0f && score < 5.0f) groups["Yếu"]++;
                else groups["Kém"]++;
            }

            foreach (var kvp in groups)
            {
                Console.WriteLine("{0}: {1}", kvp.Key, kvp.Value);
            }
        }
    }
}
