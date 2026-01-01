using System;

namespace StudentsApp
{
    public class Student
    {
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _middleName = string.Empty;
        private string _gender = string.Empty;

        public string FirstName
        {
            get => _firstName;
            set => _firstName = value ?? string.Empty;
        }

        public string LastName
        {
            get => _lastName;
            set => _lastName = value ?? string.Empty;
        }

        public string MiddleName
        {
            get => _middleName;
            set => _middleName = value ?? string.Empty;
        }

        public DateTime BirthDate { get; set; }
        public int Age { get; set; }
        public int AttendancePercent { get; set; }

        public string Gender
        {
            get => _gender;
            set => _gender = value ?? string.Empty;
        }
    }
}