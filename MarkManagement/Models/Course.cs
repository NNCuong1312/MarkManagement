using System;
using System.Collections.Generic;

namespace MarkManagement.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string Title { get; set; } = null!;

    public int SubjectId { get; set; }

    public int TeacherId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public virtual ICollection<StudentCourse> StudentCourses { get; set; } = new List<StudentCourse>();

    public virtual Subject Subject { get; set; } = null!;

    public virtual UserAccount Teacher { get; set; } = null!;
}
