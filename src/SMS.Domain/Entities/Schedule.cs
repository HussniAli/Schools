using SMS.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SMS.Domain.Entities
{
    /// <summary>
    /// Schedule entity - represents a schedule entry linking section, teacher, semester, course, and timetable
    /// </summary>
    public class Schedule : BaseEntity
    {
        [ForeignKey("Section")]
        public Nullable<int> SectionId { get; set; }
        public Section Section { get; set; }
        [ForeignKey("Teacher")]
        public Nullable<int> TeacherId { get; set; }
        public Teacher Teacher { get; set; }
        [ForeignKey("Semester")]
        public int SemesterId { get; set; }
        public Semester Semester { get; set; }
        [ForeignKey("Course")]
        public Nullable<int> CourseId { get; set; }
        public Course Course { get; set; }
        [ForeignKey("Timetable")]
        public int TimetableId { get; set; }
        public EducationalStageTimetable Timetable { get; set; }
    }
}
