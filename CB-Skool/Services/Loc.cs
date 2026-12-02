using System.Globalization;
using CB_Skool.Data;

namespace CB_Skool.Services;

/// <summary>
/// Small Arabic and English text lookup. The current language comes from the request culture,
/// which the "ClassBridge language" cookie sets (see the /culture endpoint in Program.cs).
/// Replace with .resx files later if you prefer; pages only call L["key"].
/// </summary>
public class Loc
{
    public static readonly string[] Supported = ["ar", "en"];

    public string Lang => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "en" ? "en" : "ar";
    public bool IsRtl => Lang == "ar";
    public string Dir => IsRtl ? "rtl" : "ltr";

    public string this[string key] =>
        Texts.TryGetValue(key, out var t) ? (Lang == "en" ? t.En : t.Ar) : key;

    public string GroupRoleName(GroupRole role) => role switch
    {
        GroupRole.Teacher => this["role.teacher"],
        GroupRole.Assistant => this["role.assistant"],
        _ => this["role.student"]
    };

    public string ParentRoleName(ParentRole role, string? text) => role switch
    {
        ParentRole.Father => this["role.father"],
        ParentRole.Mother => this["role.mother"],
        _ => string.IsNullOrWhiteSpace(text) ? this["role.other"] : text
    };

    public string Format(string key, params object[] args) => string.Format(this[key], args);

    private static readonly Dictionary<string, (string En, string Ar)> Texts = new()
    {
        ["brand"] = ("ClassBridge", "كلاس بريدج"),

        // navigation
        ["nav.login"] = ("Log in", "تسجيل الدخول"),
        ["nav.register"] = ("Create account", "إنشاء حساب"),
        ["nav.logout"] = ("Log out", "تسجيل الخروج"),
        ["nav.language"] = ("العربية", "English"),

        // landing
        ["home.title"] = ("Teach, share and follow progress in one place", "علّم وشارك وتابع التقدم في مكان واحد"),
        ["home.lead"] = (
            "ClassBridge is a community and course platform for teachers. Students learn and turn in their work, and parents follow their children's progress.",
            "كلاس بريدج منصة مجتمع ودورات للمعلمين. الطلاب يتعلمون ويسلّمون واجباتهم، وأولياء الأمور يتابعون تقدم أبنائهم."),

        // fields
        ["f.name"] = ("Full name", "الاسم الكامل"),
        ["f.email"] = ("Email", "البريد الإلكتروني"),
        ["f.email.hint"] = ("Used only to reset your password", "يُستخدم فقط لاستعادة كلمة المرور"),
        ["f.phone"] = ("Phone number", "رقم الهاتف"),
        ["f.phone.hint"] = ("Egyptian mobile, for example 01012345678", "رقم موبايل مصري مثل 01012345678"),
        ["f.password"] = ("Password", "كلمة المرور"),
        ["f.newpassword"] = ("New password", "كلمة المرور الجديدة"),
        ["f.confirm"] = ("Confirm password", "تأكيد كلمة المرور"),
        ["f.remember"] = ("Remember me", "تذكرني"),
        ["f.identifier"] = ("Email or phone number", "البريد الإلكتروني أو رقم الهاتف"),
        ["f.parent.section"] = ("Parent details", "بيانات ولي الأمر"),
        ["f.parent.name"] = ("Parent's name", "اسم ولي الأمر"),
        ["f.parent.phone"] = ("Parent's phone number", "رقم هاتف ولي الأمر"),
        ["f.parent.role"] = ("Parent's role", "صلة ولي الأمر"),
        ["f.parent.roletext"] = ("If other, write it here", "إذا اخترت أخرى فاكتبها هنا"),
        ["role.father"] = ("Father", "أب"),
        ["role.mother"] = ("Mother", "أم"),
        ["role.other"] = ("Other", "أخرى"),

        // buttons
        ["btn.register"] = ("Create account", "إنشاء الحساب"),
        ["btn.login"] = ("Log in", "دخول"),
        ["btn.send"] = ("Send reset link", "إرسال رابط الاستعادة"),
        ["btn.reset"] = ("Change password", "تغيير كلمة المرور"),
        ["btn.claim"] = ("Set up my account", "إعداد حسابي"),

        // register
        ["reg.title"] = ("Create your account", "إنشاء حساب"),
        ["reg.choose"] = ("I am a…", "أنا…"),
        ["reg.student"] = ("Student", "طالب"),
        ["reg.teacher"] = ("Teacher", "معلم"),
        ["reg.parent"] = ("Parent", "ولي أمر"),
        ["reg.student.title"] = ("Student account", "حساب طالب"),
        ["reg.teacher.title"] = ("Teacher account", "حساب معلم"),
        ["reg.haveaccount"] = ("Already have an account?", "لديك حساب بالفعل؟"),

        // login
        ["login.title"] = ("Log in", "تسجيل الدخول"),
        ["login.forgot"] = ("Forgot your password?", "نسيت كلمة المرور؟"),
        ["login.parent"] = ("Parent logging in for the first time?", "ولي أمر وتدخل لأول مرة؟"),
        ["login.noaccount"] = ("No account yet?", "ليس لديك حساب؟"),
        ["err.login"] = (
            "Wrong details. A parent logging in for the first time should use the first-visit page.",
            "البيانات غير صحيحة. إذا كنت ولي أمر وتدخل لأول مرة فاستخدم صفحة الزيارة الأولى."),
        ["err.lockout"] = ("Too many tries. Wait 10 minutes and try again.", "محاولات كثيرة. انتظر ١٠ دقائق ثم حاول مجددًا."),

        // parent first visit
        ["claim.title"] = ("Parent first visit", "زيارة ولي الأمر الأولى"),
        ["claim.lead"] = (
            "Enter the phone number your child entered when registering, then choose a password and add your email.",
            "أدخل رقم الهاتف الذي سجّله ابنك أو ابنتك عند التسجيل، ثم اختر كلمة مرور وأضف بريدك الإلكتروني."),
        ["claim.name.hint"] = ("Needed only if your child has not registered yet", "مطلوب فقط إذا لم يسجّل ابنك أو ابنتك بعد"),
        ["err.claimed"] = ("This account is already set up. Please log in.", "تم إعداد هذا الحساب بالفعل. سجّل الدخول من فضلك."),

        // password reset
        ["forgot.title"] = ("Reset your password", "استعادة كلمة المرور"),
        ["forgot.done"] = ("If that email has an account, a reset link is on its way.", "إذا كان هذا البريد مسجلًا فقد أُرسل إليه رابط الاستعادة."),
        ["reset.title"] = ("Choose a new password", "اختيار كلمة مرور جديدة"),
        ["reset.done"] = ("Your password was changed. You can log in now.", "تم تغيير كلمة المرور. يمكنك تسجيل الدخول الآن."),
        ["reset.invalid"] = ("This link is not valid or has expired.", "هذا الرابط غير صالح أو انتهت صلاحيته."),

        // validation
        ["err.name"] = ("Enter your name.", "أدخل اسمك."),
        ["err.email"] = ("Enter a valid email.", "أدخل بريدًا إلكترونيًا صحيحًا."),
        ["err.email_taken"] = ("This email is already used.", "هذا البريد مستخدم بالفعل."),
        ["err.phone"] = ("Enter a valid Egyptian mobile number.", "أدخل رقم موبايل مصري صحيحًا."),
        ["err.pass_short"] = ("Password must be at least 8 characters.", "يجب ألا تقل كلمة المرور عن ٨ أحرف."),
        ["err.pass_mismatch"] = ("The passwords do not match.", "كلمتا المرور غير متطابقتين."),
        ["err.parent_name"] = ("Enter the parent's name.", "أدخل اسم ولي الأمر."),
        ["err.parent_phone"] = ("Enter a valid Egyptian mobile number for the parent.", "أدخل رقم موبايل مصري صحيحًا لولي الأمر."),
        ["err.parent_same"] = ("The parent's number must be different from yours.", "يجب أن يختلف رقم ولي الأمر عن رقمك."),
        ["err.parent_roletext"] = ("Write the parent's role.", "اكتب صلة ولي الأمر."),
        ["err.generic"] = ("Something went wrong. Try again.", "حدث خطأ. حاول مرة أخرى."),

        // home screens (stubs for now)
        ["groups.title"] = ("My groups", "مجموعاتي"),
        ["groups.empty"] = ("You have not joined any group yet.", "لم تنضم إلى أي مجموعة بعد."),
        ["parent.title"] = ("Parent dashboard", "لوحة ولي الأمر"),
        ["parent.children"] = ("Linked children", "الأبناء المرتبطون"),
        ["parent.empty"] = ("No children are linked to this account yet.", "لا يوجد أبناء مرتبطون بهذا الحساب بعد."),
        ["parent.roleline"] = ("You are: {0}", "صلتك: {0}"),
        ["role.teacher"] = ("Teacher", "معلم"),
        ["role.assistant"] = ("Assistant", "مساعد"),
        ["role.student"] = ("Student", "طالب"),
        ["groups.members"] = ("{0} members", "{0} عضو"),
        ["groups.owner"] = ("Owner", "المالك"),
        ["profile.title"] = ("Profile", "الملف الشخصي"),
        ["profile.since"] = ("Member since {0}", "عضو منذ {0}"),
        ["profile.city"] = ("City", "المدينة"),
        ["profile.nobio"] = ("No bio yet.", "لا توجد نبذة بعد."),
        ["profile.groups"] = ("Groups in common", "المجموعات المشتركة"),
        ["profile.parent"] = ("Parent (visible to teachers and assistants only)", "ولي الأمر (يظهر للمعلمين والمساعدين فقط)"),
        ["profile.parent.none"] = ("No parent is linked to this student.", "لا يوجد ولي أمر مرتبط بهذا الطالب."),
        ["profile.parent.claimed"] = ("Account set up", "تم إعداد الحساب"),
        ["profile.parent.unclaimed"] = ("Waiting for the parent's first visit", "في انتظار أول زيارة لولي الأمر"),
        ["profile.parent.remove"] = ("Remove link", "إزالة الربط"),
        ["nav.settings"] = ("Settings", "الإعدادات"),
        ["settings.title"] = ("Account settings", "إعدادات الحساب"),
        ["settings.saved"] = ("Saved.", "تم الحفظ."),
        ["settings.profile"] = ("Your details", "بياناتك"),
        ["settings.parent.hint"] = ("Changing the phone number links you to a different parent account.", "تغيير رقم الهاتف يربطك بحساب ولي أمر آخر."),
        ["settings.password"] = ("Change password", "تغيير كلمة المرور"),
        ["settings.delete"] = ("Delete account", "حذف الحساب"),
        ["settings.delete.warn"] = ("This permanently deletes your account and your memberships. It cannot be undone.", "سيؤدي هذا إلى حذف حسابك وعضوياتك نهائيًا ولا يمكن التراجع عنه."),
        ["btn.save"] = ("Save", "حفظ"),
        ["btn.delete"] = ("Delete my account", "حذف حسابي"),
        ["f.bio"] = ("Bio", "نبذة"),
        ["f.city"] = ("City", "المدينة"),
        ["f.language"] = ("Language", "اللغة"),
        ["f.timezone"] = ("Time zone", "المنطقة الزمنية"),
        ["f.currentpassword"] = ("Current password", "كلمة المرور الحالية"),
        ["lang.ar"] = ("العربية", "العربية"),
        ["lang.en"] = ("English", "English"),
        ["err.pass_wrong"] = ("The current password is wrong.", "كلمة المرور الحالية غير صحيحة."),
        ["err.delete_owner"] = ("You own a group. Delete or hand over your groups first.", "أنت تملك مجموعة. احذف مجموعاتك أو انقلها أولًا."),
        ["profile.edit"] = ("Edit profile", "تعديل الملف"),
        ["groups.create"] = ("Create group", "إنشاء مجموعة"),
        ["group.new.title"] = ("Create a group", "إنشاء مجموعة"),
        ["group.new.note"] = ("Pricing and the cover photo are set later in the group settings.", "السعر وصورة الغلاف يُضبطان لاحقًا من إعدادات المجموعة."),
        ["f.group.name"] = ("Group name", "اسم المجموعة"),
        ["f.group.slug"] = ("Link name", "اسم الرابط"),
        ["f.group.slug.hint"] = ("English letters, numbers and dashes, for example math-grade-1. Leave empty to create it from the name.", "حروف إنجليزية وأرقام وشرطات مثل math-grade-1. اتركه فارغًا ليُنشأ من الاسم."),
        ["f.group.desc"] = ("Short description", "وصف مختصر"),
        ["btn.creategroup"] = ("Create group", "إنشاء المجموعة"),
        ["err.group_name"] = ("Enter the group name.", "أدخل اسم المجموعة."),
        ["err.slug"] = ("The link name must be 3 to 40 English letters, numbers or dashes.", "يجب أن يتكون اسم الرابط من ٣ إلى ٤٠ حرفًا إنجليزيًا أو رقمًا أو شرطة."),
        ["err.slug_taken"] = ("This link name is taken.", "اسم الرابط مستخدم."),
        ["notfound"] = ("Page not found", "الصفحة غير موجودة"),
    };
}
