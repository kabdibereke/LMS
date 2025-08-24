using FluentValidation;

namespace LMS.Application.Students.Commands.CancelEnrollment;

public sealed class CancelEnrollmentValidator : AbstractValidator<CancelEnrollmentCommand>
{
    public CancelEnrollmentValidator()
    {
        RuleFor(x => x.StudentId).NotEmpty();
        RuleFor(x => x.CourseId).NotEmpty();
       
    }
}