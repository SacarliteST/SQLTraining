using FluentValidation;
using SqlTraining.Contracts.DbmsDictionary;

namespace SqlTraining.Web.DbmsDictionaries;

/// <summary>
/// Валидатор для запроса на обновление записи СУБД.
/// </summary>
public sealed class UpdateDbmsDictionaryRequestValidator : AbstractValidator<UpdateDbmsDictionaryRequest>
{
    /// <summary>
    /// Инициализирует правила валидации.
    /// </summary>
    public UpdateDbmsDictionaryRequestValidator()
    {
        RuleFor(x => x.DbmsName)
            .NotEmpty().WithMessage("Человекочитаемое наименование СУБД обязательно.")
            .MaximumLength(100);

        RuleFor(x => x.DbmsSystemName)
            .NotEmpty().WithMessage("Системное наименование СУБД обязательно.")
            .Matches("^[a-z0-9_-]+$").WithMessage("Только строчные латинские буквы, цифры и дефис.");

        RuleFor(x => x.DockerImage)
            .NotEmpty().WithMessage("Укажите Docker-образ (например, postgres:15-alpine).");

        RuleFor(x => x.DefaultPort)
            .NotEmpty().WithMessage("Порт по умолчанию обязателен.")
            .Must(port => int.TryParse(port, out _)).WithMessage("Порт должен быть числом.");

        RuleFor(x => x.DefaultDatabase).NotEmpty().WithMessage("Имя БД по умолчанию обязательно.");
        RuleFor(x => x.DefaultUsername).NotEmpty().WithMessage("Имя пользователя обязательно.");
        RuleFor(x => x.DefaultPassword).NotEmpty().WithMessage("Пароль обязателен.");
        RuleFor(x => x.EnvUserKey).NotEmpty().WithMessage("Укажите переменную окружения для Пользователя (напр. POSTGRES_USER)");
        RuleFor(x => x.EnvPasswordKey).NotEmpty().WithMessage("Укажите переменную окружения для Пароля");
    }
}
