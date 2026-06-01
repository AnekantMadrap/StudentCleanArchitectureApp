using StudentCleanArchApp.core.Entities;

namespace StudentCleanArchApp.Models
{
    public class StudentRequest
    {
        public string StudentName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Status { get; set; }

        public StudentEntity ToEntity()
        {
            return new StudentEntity
            {
                studentName = StudentName,
                mobileNo = MobileNo,
                email = Email,
                status = Status
            };
        }
    }
}
