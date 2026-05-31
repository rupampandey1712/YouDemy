using System;
using System.Collections.Generic;

namespace YoudemyBackend.Models
{
    public class Section
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore] public Course? Course { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Order { get; set; }

        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
