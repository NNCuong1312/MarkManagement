using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using MarkManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;

namespace MarkManagement
{
    /// <summary>
    /// Interaction logic for TeacherWindow.xaml
    /// </summary>
    public partial class TeacherWindow : Window
    {
        private readonly MarkManagementContext context = new MarkManagementContext();
        private List<Dictionary<string, object>> fullGradeData = new();
        private List<Student> availableStudents = new();
        private List<Student> fullStudentList = new();
        private int CurrentTeacherId = 4;
        public TeacherWindow()
        {
            InitializeComponent();
            LoadSubjects();
            LoadSubjectsForGrades();
            LoadSubjectsForExport();
        }



        private void LoadSubjects()
        {
            var subjects = context.Courses
                .Where(c => c.TeacherId == CurrentTeacherId)
                .Select(c => c.Subject)
                .Distinct()
                .ToList();

            cmbSubject.ItemsSource = subjects;
            cmbSubject.DisplayMemberPath = "Title";
            cmbSubject.SelectedValuePath = "SubjectId";
        }

        // list student
        private void cmbSubject_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSubject.SelectedValue is int subjectId)
            {
                var courses = context.Courses
                    .Where(c => c.SubjectId == subjectId && c.TeacherId == CurrentTeacherId)
                    .ToList();

                cmbCourseBySubject.ItemsSource = courses;
                cmbCourseBySubject.DisplayMemberPath = "Title";
                cmbCourseBySubject.SelectedValuePath = "CourseId";
            }
        }

        private void cmbCourseBySubject_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbCourseBySubject.SelectedValue is int courseId)
            {
                fullStudentList = context.StudentCourses
                .Where(sc => sc.CourseId == courseId)
               .Include(sc => sc.Student)
              .ThenInclude(s => s.User)
              .Select(sc => sc.Student)
              .ToList();


                dgStudents.ItemsSource = fullStudentList;

                LoadAvailableStudents(courseId);
            }
        }

        private void BtnSearchStudent_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtSearchStudent.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(keyword))
            {
                var filtered = fullStudentList
                    .Where(s => s.User.FullName.ToLower().Contains(keyword))
                    .ToList();
                dgStudents.ItemsSource = filtered;
            }
        }

        private void BtnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearchStudent.Clear();
            dgStudents.ItemsSource = fullStudentList;
        }

        private void LoadAvailableStudents(int courseId)
        {
            var enrolledStudentIds = context.StudentCourses
                .Where(sc => sc.CourseId == courseId)
                .Select(sc => sc.StudentId)
                .ToList();

            availableStudents = context.Students
                .Include(s => s.User)
                .Where(s => !enrolledStudentIds.Contains(s.StudentId))
                .ToList();

            cmbAddStudent.ItemsSource = availableStudents;
            cmbAddStudent.DisplayMemberPath = "User.FullName";
            cmbAddStudent.SelectedValuePath = "StudentId";
        }
        private void BtnAddStudentToCourse_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCourseBySubject.SelectedValue is not int courseId ||
              cmbAddStudent.SelectedValue is not int studentId) return;

            var alreadyEnrolled = context.StudentCourses.Any(sc => sc.StudentId == studentId && sc.CourseId == courseId);
            if (!alreadyEnrolled)
            {
                context.StudentCourses.Add(new StudentCourse
                {
                    StudentId = studentId,
                    CourseId = courseId
                });
                context.SaveChanges();
                MessageBox.Show("Student added to course.");

                cmbCourseBySubject_SelectionChanged(null, null); // Refresh list
            }
            else
            {
                MessageBox.Show("This student is already enrolled in the course.");
            }
        }







        // mark


        private void LoadSubjectsForGrades()
        {
            var subjects = context.Courses
                .Where(c => c.TeacherId == CurrentTeacherId)
                .Select(c => c.Subject)
                .Distinct()
                .ToList();

            cmbSubjectGrades.ItemsSource = subjects;
            cmbSubjectGrades.DisplayMemberPath = "Title";
            cmbSubjectGrades.SelectedValuePath = "SubjectId";
        }

        private void cmbSubjectGrades_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSubjectGrades.SelectedValue is int subjectId)
            {
                var courses = context.Courses
                    .Where(c => c.SubjectId == subjectId && c.TeacherId == CurrentTeacherId)
                    .ToList();

                cmbCourseGrades.ItemsSource = courses;
                cmbCourseGrades.DisplayMemberPath = "Title";
                cmbCourseGrades.SelectedValuePath = "CourseId";
            }
        }

        private void cmbCourseGrades_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void BtnLoadGrades_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCourseGrades.SelectedValue is not int courseId) return;

            var course = context.Courses.Include(c => c.Subject).FirstOrDefault(c => c.CourseId == courseId);
            var gradeItems = context.GradeItems.Where(g => g.SubjectId == course.SubjectId).ToList();

            var students = context.StudentCourses
                .Where(sc => sc.CourseId == courseId)
                .Include(sc => sc.Student)
                .ThenInclude(s => s.User)
                .Select(sc => sc.Student)
                .ToList();


            var marks = context.Marks.Where(m => m.CourseId == courseId).ToList();

            var data = new List<Dictionary<string, object>>();

            foreach (var student in students)
            {
                var row = new Dictionary<string, object>
                {
                    ["StudentId"] = student.StudentId,
                    ["Full Name"] = student.User.FullName
                };

                foreach (var grade in gradeItems)
                {
                    var mark = marks.FirstOrDefault(m => m.StudentId == student.StudentId && m.GradeId == grade.GradeId);
                    row[grade.Title] = mark?.Value ?? 0;
                }
                data.Add(row);
            }
            fullGradeData = data;
            dgGrades.Columns.Clear();
            //dgGrades.Items.Clear();
            dgGrades.ItemsSource = null; // Reset nguồn trước khi gán mới (tuỳ chọn)
            dgGrades.ItemsSource = data;

            dgGrades.Columns.Add(new DataGridTextColumn
            {
                Header = "Full Name",
                Binding = new System.Windows.Data.Binding("[Full Name]"),
                IsReadOnly = true
            });

            foreach (var grade in gradeItems)
            {
                dgGrades.Columns.Add(new DataGridTextColumn
                {
                    Header = grade.Title,
                    Binding = new System.Windows.Data.Binding($"[{grade.Title}]")
                });
            }

            dgGrades.ItemsSource = data;
        }

        private void BtnSaveGrades_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCourseGrades.SelectedValue is not int courseId) return;

            var course = context.Courses.Include(c => c.Subject).FirstOrDefault(c => c.CourseId == courseId);
            var gradeItems = context.GradeItems.Where(g => g.SubjectId == course.SubjectId).ToList();

            foreach (Dictionary<string, object> row in dgGrades.ItemsSource)
            {
                int studentId = (int)row["StudentId"];
                foreach (var grade in gradeItems)
                {
                    decimal value = Convert.ToDecimal(row[grade.Title]);
                    var mark = context.Marks.FirstOrDefault(m =>
                        m.StudentId == studentId &&
                        m.CourseId == courseId &&
                        m.GradeId == grade.GradeId);

                    if (mark != null) mark.Value = value;
                    else
                        context.Marks.Add(new Mark
                        {
                            StudentId = studentId,
                            CourseId = courseId,
                            GradeId = grade.GradeId,
                            Value = value
                        });
                }
            }
            context.SaveChanges();
            MessageBox.Show("Grades saved.");
        }

        private void BtnSearchGrade_Click(object sender, RoutedEventArgs e)
        {
            string keyword = txtSearchGrade.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(keyword))
            {
                var filtered = fullGradeData
                    .Where(row => row.ContainsKey("FullName") && row["FullName"].ToString().ToLower().Contains(keyword))
                    .ToList();

                dgGrades.ItemsSource = filtered;
            }
        }

        private void BtnClearGradeSearch_Click(object sender, RoutedEventArgs e)
        {
            txtSearchGrade.Clear();
            dgGrades.ItemsSource = fullGradeData;
        }






        //Emport, Import


        private void LoadSubjectsForExport()
        {
            var subjects = context.Courses
                .Where(c => c.TeacherId == CurrentTeacherId)
                .Select(c => c.Subject)
                .Distinct()
                .ToList();

            cmbSubjectExport.ItemsSource = subjects;
            cmbSubjectExport.DisplayMemberPath = "Title";
            cmbSubjectExport.SelectedValuePath = "SubjectId";
        }

        private void cmbSubjectExport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSubjectExport.SelectedValue is int subjectId)
            {
                var courses = context.Courses
                    .Where(c => c.SubjectId == subjectId && c.TeacherId == CurrentTeacherId)
                    .ToList();

                cmbCourseExport.ItemsSource = courses;
                cmbCourseExport.DisplayMemberPath = "Title";
                cmbCourseExport.SelectedValuePath = "CourseId";
            }
        }

        private void cmbCourseExport_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }


        private void BtnExportGrades_Click(object sender, RoutedEventArgs e)
        {
            if (dgGrades.ItemsSource is not IEnumerable<Dictionary<string, object>> rows)
            {
                MessageBox.Show("No data to export!");
                return;
            }

            var headers = dgGrades.Columns.Select(c => c.Header.ToString()).ToList();
            if (!headers.Contains("Full Name"))
            {
                MessageBox.Show("'Full Name' column is required for import.");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine(string.Join(",", headers));

            foreach (var row in rows)
            {
                var values = headers.Select(h => row.ContainsKey(h) ? row[h]?.ToString() : "").ToArray();
                sb.AppendLine(string.Join(",", values));
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "Save Grades CSV",
                Filter = "CSV files (*.csv)|*.csv"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, sb.ToString());
                txtStatus.Text = $"Exported to: {saveFileDialog.FileName}";
                MessageBox.Show("Export successful!");
            }
        }

        // ✅ IMPORT CSV
        private void BtnImportGrades_Click(object sender, RoutedEventArgs e)
        {
            if (cmbCourseExport.SelectedValue is not int courseId)
            {
                MessageBox.Show("Please select a course.");
                return;
            }

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Select CSV file",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() != true) return;

            string[] lines = File.ReadAllLines(openFileDialog.FileName);
            if (lines.Length == 0)
            {
                MessageBox.Show("File is empty.");
                return;
            }

            var course = context.Courses.Include(c => c.Subject).FirstOrDefault(c => c.CourseId == courseId);
            if (course == null)
            {
                MessageBox.Show("Course not found.");
                return;
            }

            var gradeItems = context.GradeItems.Where(g => g.SubjectId == course.SubjectId).ToList();
            var headers = lines[0].Split(',').Select(h => h.Trim()).ToList();

            for (int i = 1; i < lines.Length; i++)
            {
                var values = lines[i].Split(',');
                if (values.Length != headers.Count) continue;

                var row = headers.Zip(values, (h, v) => new { h, v }).ToDictionary(x => x.h.Trim(), x => x.v.Trim());

                if (!row.TryGetValue("Full Name", out var fullNameCsv)) continue;
                var fullNameLower = fullNameCsv.ToLower();

                var student = context.Students.Include(s => s.User)
                    .FirstOrDefault(s => s.User.FullName.ToLower() == fullNameLower);
                if (student == null) continue;

                foreach (var grade in gradeItems)
                {
                    var matchedKey = headers.FirstOrDefault(h => h.Equals(grade.Title, StringComparison.OrdinalIgnoreCase));
                    if (matchedKey == null || !row.ContainsKey(matchedKey)) continue;

                    if (decimal.TryParse(row[matchedKey], out decimal value))
                    {
                        var mark = context.Marks.FirstOrDefault(m =>
                            m.StudentId == student.StudentId &&
                            m.CourseId == courseId &&
                            m.GradeId == grade.GradeId);

                        if (mark != null)
                        {
                            mark.Value = value;
                        }
                        else
                        {
                            context.Marks.Add(new Mark
                            {
                                StudentId = student.StudentId,
                                CourseId = courseId,
                                GradeId = grade.GradeId,
                                Value = value
                            });
                        }
                    }
                }
            }

            try
            {
                context.SaveChanges();
                txtStatus.Text = $"Imported from: {System.IO.Path.GetFileName(openFileDialog.FileName)}";
                MessageBox.Show("Import successful!");

                // Cập nhật lại combo để đồng bộ dữ liệu
                cmbCourseExport.SelectedValue = courseId;

                // Refresh lại bảng điểm
                BtnLoadGrades_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while importing: " + ex.Message);
            }
        }

    }
}
