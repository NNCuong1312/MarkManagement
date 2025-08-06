using System;
using System.Collections.Generic;

namespace MarkManagement.Models;

public partial class Subject
{
    public int SubjectId { get; set; }

    public string Title { get; set; } = null!;

    public int Credit { get; set; }

    public string Description { get; set; } = null!;

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<GradeItem> GradeItems { get; set; } = new List<GradeItem>();
}
