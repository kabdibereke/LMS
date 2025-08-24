using FluentValidation;

namespace LMS.Application.Courses.Commands.PublishCourse;

public sealed class PublishCourseValidator : AbstractValidator<PublishCourseCommand>
{
    public PublishCourseValidator()
    {
        RuleFor(x => x.CourseId).NotEmpty();
    }
}
