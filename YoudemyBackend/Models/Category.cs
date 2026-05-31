using System;
using System.Collections.Generic;

namespace YoudemyBackend.Models
{
    public class Category
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? Description { get; set; }

        [System.Text.Json.Serialization.JsonIgnore] public ICollection<Course>? Courses { get; set; }
    }
}
