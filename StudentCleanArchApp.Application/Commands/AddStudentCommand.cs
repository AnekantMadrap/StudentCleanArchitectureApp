using MediatR;
using StudentCleanArchApp.Application.Commands;
using StudentCleanArchApp.core.Entities;
using StudentCleanArchApp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace StudentCleanArchApp.Application.Commands
{
    public record AddStudentCommand(StudentEntity Student) : IRequest<StudentEntity>;

    public class AddStudentCommandHandler(IStudentRepository studentRepository)
        : IRequestHandler<AddStudentCommand, StudentEntity>
    {
        public async Task<StudentEntity> Handle(AddStudentCommand request, CancellationToken cancellationToken)
        {
            return await studentRepository.AddStudents(request.Student);
        }
    }
}
