using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cloud.Models
{
    public class Student
    {
        public string id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Address[] Addresses { get; set; }
        public  Course[] Courses { get; set; }

        public static List<Student> ConvertStringIntoListOfStudents(string studentsAsStr)
        {
            if(string.IsNullOrEmpty(studentsAsStr)) return new List<Student>();
            return System.Text.Json.JsonSerializer.Deserialize<List<Student>>(studentsAsStr);
        }


        public override string ToString()
        {
            string studentStr = string.Empty;

            studentStr += "Hi, I am student #" + id;
            studentStr += (string.IsNullOrEmpty(FirstName)) ? "" : "\nMy first name is " + FirstName;
            studentStr += (string.IsNullOrEmpty(LastName)) ? "" : "\nMy last name is " + LastName;
            studentStr += (Addresses == null || Addresses.Length == 0) ? "\nNo documented address" : "\nI have " + Addresses.Length + " addresses";
           
            if (Addresses != null && Addresses.Length > 0)
            {
                foreach (Address address in Addresses)
                    if (address != null)
                        studentStr += "\n" + address.ToString();
            }

            studentStr += (Courses == null || Courses.Length == 0) ? "\nNo documented address" : "\nI learn " + Courses.Length + " courses";
            if (Courses != null && Courses.Length > 0)
            {
                foreach (Course course in Courses)
                    if (course != null)
                        studentStr += "\n" + course.ToString();
            }

            return studentStr;
        }


    }

    public class Address
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int HouseNumber { get; set; }


        public override string ToString()
        {
            string addrAdStr = string.Empty;

            addrAdStr += (string.IsNullOrEmpty(City)) ? "" : " City: " + City;
            addrAdStr += (string.IsNullOrEmpty(Street)) ? "" : " Street: " + Street;
            addrAdStr += (HouseNumber <= 0) ? "" : " HouseNum: " + HouseNumber;

            return addrAdStr;
        }


    }

    public class Course
    {
        public string CourseName { get; set; }
        public string Teacher { get; set; }
        public bool Mandatory { get; set; }
        public int Grade { get; set; }
        public int Rate { get; set; }

        public override string ToString()
        {
            string addrAdStr = string.Empty;

            addrAdStr += (string.IsNullOrEmpty(CourseName)) ? "" : " Course Name: " + CourseName;
            addrAdStr += (string.IsNullOrEmpty(Teacher)) ? "" : " Teacher: " + Teacher;
            addrAdStr += (Grade < 0) ? "" : " Grade: " + Grade;
            addrAdStr += (Rate < 0) ? "" : " Rate: " + Rate;

            return addrAdStr;
        }


    }
}
