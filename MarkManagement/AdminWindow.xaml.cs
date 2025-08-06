using System;
using System.Collections.Generic;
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
using System.Xml.Linq;
using MarkManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.ApplicationServices;

namespace MarkManagement
{
    /// <summary>
    /// Interaction logic for AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        MarkManagementContext context = new MarkManagementContext();
        public UserAccount userV1 { get; set; }

        public Subject subjectV1 { get; set; }

        public Course courseV1 { get; set; }
        public AdminWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded_1(object sender, RoutedEventArgs e)
        {
            dgUsers.ItemsSource = context.UserAccounts.ToList();
            dgSubjects.ItemsSource = context.Subjects.ToList();
            dgCourses.ItemsSource = context.Courses.Include("Subject").Include("Teacher").ToList();

            // cmb of course

            cmbCourseSubject.ItemsSource = context.Subjects.ToList();
            cmbCourseSubject.DisplayMemberPath = "Title";
            cmbCourseSubject.SelectedValuePath = "SubjectId";

            cmbCourseTeacher.ItemsSource = context.UserAccounts.ToList().Where(c => c.Role.Equals("Teacher")).Distinct();
            cmbCourseTeacher.DisplayMemberPath = "FullName";
            cmbCourseTeacher.SelectedValuePath = "UserId";
        }

        private void btnAddAccount_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all user account fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            UserAccount userAccount = new UserAccount();

            userAccount.Username = txtUsername.Text;
            userAccount.PasswordHash = txtPassword.Text;
            userAccount.FullName = txtFullName.Text;
            userAccount.Email = txtEmail.Text;
            userAccount.Role = cmbRole.Text;

            if (userV1 == null)
            {
                context.UserAccounts.Add(userAccount);
                context.SaveChanges();
                MessageBox.Show("Add UserAccount Successfully.", "Notification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dgUsers.ItemsSource = context.UserAccounts.ToList();
        }

        private void btnUpdateAccount_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
               string.IsNullOrWhiteSpace(txtPassword.Text) ||
               string.IsNullOrWhiteSpace(txtFullName.Text) ||
               string.IsNullOrWhiteSpace(txtEmail.Text) ||
               cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Please fill in all user account fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Invalid email format.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            userV1 = dgUsers.SelectedItem as UserAccount;
            if (userV1 == null)
            {
                MessageBox.Show("Please select a project to edit.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            userV1.Username = txtUsername.Text;
            userV1.PasswordHash = txtPassword.Text;
            userV1.FullName = txtFullName.Text;
            userV1.Email = txtEmail.Text;
            userV1.Role = cmbRole.Text;

            if (userV1 != null)
            {
                context.UserAccounts.Update(userV1);
                context.SaveChanges();
                MessageBox.Show("Edit Successfully", "Notification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dgUsers.ItemsSource = context.UserAccounts.ToList();
        }

        private void btnDeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            userV1 = dgUsers.SelectedItem as UserAccount;
            if (userV1 == null)
            {
                MessageBox.Show("Please select an account to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this account and related data?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // Nếu là Teacher → Xóa Course, Mark, StudentCourse liên quan
                if (userV1.Role == "Teacher")
                {
                    var teacherCourses = context.Courses.Where(c => c.TeacherId == userV1.UserId).ToList();
                    foreach (var course in teacherCourses)
                    {
                        var marks = context.Marks.Where(m => m.CourseId == course.CourseId).ToList();
                        context.Marks.RemoveRange(marks);

                        var scs = context.StudentCourses.Where(sc => sc.CourseId == course.CourseId).ToList();
                        context.StudentCourses.RemoveRange(scs);

                        context.Courses.Remove(course);
                    }
                }

                // Nếu là Student → Xóa Mark, StudentCourse, Student
                if (userV1.Role == "Student")
                {
                    var student = context.Students.FirstOrDefault(s => s.UserId == userV1.UserId);
                    if (student != null)
                    {
                        var marks = context.Marks.Where(m => m.StudentId == student.StudentId).ToList();
                        context.Marks.RemoveRange(marks);

                        var scs = context.StudentCourses.Where(sc => sc.StudentId == student.StudentId).ToList();
                        context.StudentCourses.RemoveRange(scs);

                        context.Students.Remove(student);
                    }
                }

                // Cuối cùng: xóa UserAccount
                context.UserAccounts.Remove(userV1);
                context.SaveChanges();

                MessageBox.Show("Delete UserAccount and related data successfully.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
                dgUsers.ItemsSource = context.UserAccounts.ToList();
            }
        }


        public void Search(string name)
        {
            var filter = context.UserAccounts.AsQueryable();

            if (!string.IsNullOrEmpty(name))
            {
                filter = filter.Where(x => x.FullName.Contains(name));
            }
            dgUsers.ItemsSource = filter.ToList();
        }
        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            
            string FullName = txtFullName1.Text;
            Search(FullName);
        }



       // Subject


        private void btnAddSubject_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtSubjectTitle.Text) ||
                string.IsNullOrWhiteSpace(txtSubjectCredit.Text) ||
               string.IsNullOrWhiteSpace(txtSubjectDesc.Text))
            {
                MessageBox.Show("Please fill in all subject fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtSubjectCredit.Text, out int credit) || credit < 1 || credit > 10)
            {
                MessageBox.Show("Credit must be a valid number between 1 and 10.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Subject sub = new Subject();

            sub.Title = txtSubjectTitle.Text;
            sub.Credit = int.Parse(txtSubjectCredit.Text);
            sub.Description = txtSubjectDesc.Text;

            if (subjectV1 == null)
            {
                context.Subjects.Add(sub);
                context.SaveChanges();
                MessageBox.Show("Add Subject Successfully.", "Notification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dgSubjects.ItemsSource = context.UserAccounts.ToList();
        }

        private void btnUpdateSubject_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubjectTitle.Text) ||
                string.IsNullOrWhiteSpace(txtSubjectCredit.Text) ||
                string.IsNullOrWhiteSpace(txtSubjectDesc.Text))
            {
                MessageBox.Show("Please fill in all subject fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(txtSubjectCredit.Text, out int credit) || credit < 1 || credit > 10)
            {
                MessageBox.Show("Credit must be a valid number between 1 and 10.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            subjectV1 = dgSubjects.SelectedItem as Subject;
            if (subjectV1 == null)
            {
                MessageBox.Show("Please select a project to edit.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            subjectV1.Title = txtSubjectTitle.Text;
            subjectV1.Credit = int.Parse(txtSubjectCredit.Text);
            subjectV1.Description = txtSubjectDesc.Text;

            if (subjectV1 != null)
            {
                context.Subjects.Update(subjectV1);
                context.SaveChanges();
                MessageBox.Show("Edit Successfully", "Notification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dgSubjects.ItemsSource = context.UserAccounts.ToList();
        }

        private void btnDeleteSubject_Click(object sender, RoutedEventArgs e)
        {
            subjectV1 = dgSubjects.SelectedItem as Subject;
            if (subjectV1 == null)
            {
                MessageBox.Show("Please select a subject to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this subject and all related data?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // 1. Xóa GradeItems liên quan
                var gradeItems = context.GradeItems.Where(g => g.SubjectId == subjectV1.SubjectId).ToList();
                context.GradeItems.RemoveRange(gradeItems);

                // 2. Xóa các Course của Subject này và liên quan
                var subjectCourses = context.Courses.Where(c => c.SubjectId == subjectV1.SubjectId).ToList();
                foreach (var course in subjectCourses)
                {
                    var marks = context.Marks.Where(m => m.CourseId == course.CourseId).ToList();
                    context.Marks.RemoveRange(marks);

                    var scs = context.StudentCourses.Where(sc => sc.CourseId == course.CourseId).ToList();
                    context.StudentCourses.RemoveRange(scs);

                    context.Courses.Remove(course);
                }

                // 3. Xóa Subject
                context.Subjects.Remove(subjectV1);
                context.SaveChanges();

                MessageBox.Show("Delete Subject and related data successfully.", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
                dgSubjects.ItemsSource = context.Subjects.ToList();
            }
        }


        public void Search1(string names)
        {
            var filter = context.Subjects.AsQueryable();

            if (!string.IsNullOrEmpty(names))
            {
                filter = filter.Where(x => x.Title.Contains(names));
            }
            dgSubjects.ItemsSource = filter.ToList();
        }

        private void btnSearch1_Click(object sender, RoutedEventArgs e)
        {
            string FullName = txtSubject1.Text;
            Search1(FullName);
        }




        //Courses
        private void btnAddCourses_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtCourseTitle.Text) ||
                cmbCourseSubject.SelectedItem == null ||
                cmbCourseTeacher.SelectedItem == null ||
                dpStartDate.SelectedDate == null ||
                dpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Please fill in all course fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpEndDate.SelectedDate <= dpStartDate.SelectedDate)
            {
                MessageBox.Show("End date must be after start date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Course cou = new Course();

            cou.SubjectId = (int)cmbCourseSubject.SelectedValue;
            cou.TeacherId = (int)cmbCourseTeacher.SelectedValue;
            cou.Title = txtCourseTitle.Text;
            cou.StartDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value);
            cou.EndDate = DateOnly.FromDateTime(dpEndDate.SelectedDate.Value);


            if (courseV1 == null)
            {
                context.Courses.Add(cou);
                context.SaveChanges();
                MessageBox.Show("Add Courses Successfully.", "Notification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dgCourses.ItemsSource = context.Courses.Include("Subject").Include("Teacher").ToList();
        }

        private void btnUpdateCourses_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtCourseTitle.Text) ||
                cmbCourseSubject.SelectedItem == null ||
                cmbCourseTeacher.SelectedItem == null ||
               dpStartDate.SelectedDate == null ||
                dpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Please fill in all course fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (dpEndDate.SelectedDate <= dpStartDate.SelectedDate)
            {
                MessageBox.Show("End date must be after start date.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            courseV1 = dgCourses.SelectedItem as Course;
            if (courseV1 == null)
            {
                MessageBox.Show("Please select a project to edit.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            courseV1.SubjectId = (int)cmbCourseSubject.SelectedValue;
            courseV1.TeacherId = (int)cmbCourseTeacher.SelectedValue;
            courseV1.StartDate = DateOnly.FromDateTime(dpStartDate.SelectedDate.Value);
            courseV1.EndDate = DateOnly.FromDateTime(dpEndDate.SelectedDate.Value);


            if (courseV1 != null)
            {
                context.Courses.Update(courseV1);
                context.SaveChanges();
                MessageBox.Show("Edit Successfully", "Notification", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            dgCourses.ItemsSource = context.Courses.Include("Subject").Include("Teacher").ToList();
        }

        private void btnDeleteCourses_Click(object sender, RoutedEventArgs e)
        {
            courseV1 = dgCourses.SelectedItem as Course;
            if (courseV1 == null)
            {
                MessageBox.Show("Please select a course to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Xác nhận
            MessageBoxResult result = MessageBox.Show("Are you sure you want to delete this course and related data?", "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                // 1. Xóa Mark liên quan
                var marksToRemove = context.Marks.Where(m => m.CourseId == courseV1.CourseId).ToList();
                context.Marks.RemoveRange(marksToRemove);

                // 2. Xóa StudentCourse liên quan
                var scToRemove = context.StudentCourses.Where(sc => sc.CourseId == courseV1.CourseId).ToList();
                context.StudentCourses.RemoveRange(scToRemove);

                // 3. Xóa Course
                context.Courses.Remove(courseV1);

                // 4. Lưu thay đổi
                context.SaveChanges();

                MessageBox.Show("Delete Course and related data Successfully", "Notification", MessageBoxButton.OK, MessageBoxImage.Information);
                dgCourses.ItemsSource = context.Courses.Include("Subject").Include("Teacher").ToList();
            }
        }


        public void Search2(string keyword)
        {
            var filter = context.Courses.Include("Teacher").Include("Subject").AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                filter = filter.Where(x => x.Title.Contains(keyword) || x.Teacher.FullName.Contains(keyword));
            }

            dgCourses.ItemsSource = filter.ToList();
        }

        private void btnSearch2_Click(object sender, RoutedEventArgs e)
        {
            string FullName = txtCourses.Text;
            Search2(FullName);
        }
    }
}
