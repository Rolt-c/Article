using Microsoft.AspNetCore.Identity;

namespace ArticlProject.Code
{
    /// <summary>Arabic messages for the errors produced by ASP.NET Core Identity.</summary>
    public class ArabicIdentityErrorDescriber : IdentityErrorDescriber
    {
        public override IdentityError DefaultError() =>
            new IdentityError { Code = nameof(DefaultError), Description = "حدث خطأ غير معروف." };

        public override IdentityError ConcurrencyFailure() =>
            new IdentityError { Code = nameof(ConcurrencyFailure), Description = "تم تعديل البيانات من قبل مستخدم آخر. الرجاء المحاولة مرة أخرى." };

        public override IdentityError PasswordMismatch() =>
            new IdentityError { Code = nameof(PasswordMismatch), Description = "كلمة السر غير صحيحة." };

        public override IdentityError InvalidToken() =>
            new IdentityError { Code = nameof(InvalidToken), Description = "الرمز غير صالح أو انتهت صلاحيته." };

        public override IdentityError LoginAlreadyAssociated() =>
            new IdentityError { Code = nameof(LoginAlreadyAssociated), Description = "هذا الحساب مرتبط بمستخدم آخر." };

        public override IdentityError InvalidUserName(string? userName) =>
            new IdentityError { Code = nameof(InvalidUserName), Description = $"اسم المستخدم '{userName}' غير صالح." };

        public override IdentityError InvalidEmail(string? email) =>
            new IdentityError { Code = nameof(InvalidEmail), Description = $"البريد الإلكتروني '{email}' غير صالح." };

        public override IdentityError DuplicateUserName(string userName) =>
            new IdentityError { Code = nameof(DuplicateUserName), Description = $"اسم المستخدم '{userName}' مستخدم مسبقاً." };

        public override IdentityError DuplicateEmail(string email) =>
            new IdentityError { Code = nameof(DuplicateEmail), Description = $"البريد الإلكتروني '{email}' مستخدم مسبقاً." };

        public override IdentityError InvalidRoleName(string? role) =>
            new IdentityError { Code = nameof(InvalidRoleName), Description = $"اسم الدور '{role}' غير صالح." };

        public override IdentityError DuplicateRoleName(string role) =>
            new IdentityError { Code = nameof(DuplicateRoleName), Description = $"اسم الدور '{role}' مستخدم مسبقاً." };

        public override IdentityError UserAlreadyHasPassword() =>
            new IdentityError { Code = nameof(UserAlreadyHasPassword), Description = "لدى المستخدم كلمة سر مسبقاً." };

        public override IdentityError UserLockoutNotEnabled() =>
            new IdentityError { Code = nameof(UserLockoutNotEnabled), Description = "قفل الحساب غير مفعل لهذا المستخدم." };

        public override IdentityError UserAlreadyInRole(string role) =>
            new IdentityError { Code = nameof(UserAlreadyInRole), Description = $"المستخدم موجود مسبقاً في الدور '{role}'." };

        public override IdentityError UserNotInRole(string role) =>
            new IdentityError { Code = nameof(UserNotInRole), Description = $"المستخدم غير موجود في الدور '{role}'." };

        public override IdentityError PasswordTooShort(int length) =>
            new IdentityError { Code = nameof(PasswordTooShort), Description = $"كلمة السر قصيرة جداً. الحد الأدنى {length} أحرف." };

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            new IdentityError { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "يجب أن تحتوي كلمة السر على رمز واحد على الأقل (مثل ! أو @ أو #)." };

        public override IdentityError PasswordRequiresDigit() =>
            new IdentityError { Code = nameof(PasswordRequiresDigit), Description = "يجب أن تحتوي كلمة السر على رقم واحد على الأقل (0-9)." };

        public override IdentityError PasswordRequiresLower() =>
            new IdentityError { Code = nameof(PasswordRequiresLower), Description = "يجب أن تحتوي كلمة السر على حرف صغير واحد على الأقل (a-z)." };

        public override IdentityError PasswordRequiresUpper() =>
            new IdentityError { Code = nameof(PasswordRequiresUpper), Description = "يجب أن تحتوي كلمة السر على حرف كبير واحد على الأقل (A-Z)." };

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            new IdentityError { Code = nameof(PasswordRequiresUniqueChars), Description = $"يجب أن تحتوي كلمة السر على {uniqueChars} أحرف مختلفة على الأقل." };

        public override IdentityError RecoveryCodeRedemptionFailed() =>
            new IdentityError { Code = nameof(RecoveryCodeRedemptionFailed), Description = "رمز الاسترداد غير صحيح." };
    }
}
