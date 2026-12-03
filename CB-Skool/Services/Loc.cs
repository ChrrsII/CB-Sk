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
        // settings navigation
        ["settings.nav.account"] = ("Account", "الحساب"),
        ["settings.nav.notifications"] = ("Notifications", "الإشعارات"),
        ["settings.nav.chat"] = ("Chat", "المحادثات"),
        ["settings.nav.payments"] = ("Payments", "المدفوعات"),

        // A4 notification settings
        ["notifset.title"] = ("Notification settings", "إعدادات الإشعارات"),
        ["notifset.lead"] = ("Choose which notifications appear in your bell. All are on by default.", "اختر الإشعارات التي تظهر في جرس التنبيهات. جميعها مفعّلة افتراضيًا."),
        ["notif.name.WorkPosted"] = ("A new assignment or quiz is posted", "نشر واجب أو اختبار جديد"),
        ["notif.name.WorkDueSoon"] = ("Work is due in 24 hours", "اقتراب موعد تسليم عمل (قبل ٢٤ ساعة)"),
        ["notif.name.WorkMissing"] = ("Work is missing after its due date", "عمل لم يُسلَّم بعد موعده"),
        ["notif.name.WorkGraded"] = ("My work is graded", "تقييم أعمالي"),
        ["notif.name.WeeklyReportReady"] = ("My weekly report is ready", "جاهزية تقريري الأسبوعي"),
        ["notif.name.EventReminder"] = ("A live lesson is about to start", "اقتراب بدء حصة مباشرة"),
        ["notif.name.PaymentDue"] = ("A payment is due in 3 days", "اقتراب موعد دفعة (قبل ٣ أيام)"),
        ["notif.name.PaymentReceived"] = ("A payment is received", "استلام دفعة"),
        ["notif.name.PaymentFailed"] = ("A payment fails", "فشل دفعة"),
        ["notif.name.JoinRequest"] = ("Someone asks to join my group", "طلب انضمام إلى مجموعتي"),
        ["notif.name.NewMember"] = ("A new member joins my group", "انضمام عضو جديد إلى مجموعتي"),
        ["notif.name.WorkSubmitted"] = ("A student turns in work", "تسليم طالب لعمل"),

        // notification texts (A9 and the bell); {0} is the item or person name
        ["notif.text.ChildLinked"] = ("{0} was linked to your account", "تم ربط {0} بحسابك"),
        ["notif.text.WorkPosted"] = ("New work posted: {0}", "عمل جديد: {0}"),
        ["notif.text.WorkDueSoon"] = ("Due soon: {0}", "موعد التسليم قريب: {0}"),
        ["notif.text.WorkMissing"] = ("Not turned in: {0}", "لم يُسلَّم: {0}"),
        ["notif.text.WorkLate"] = ("Late turn-in: {0}", "تسليم متأخر: {0}"),
        ["notif.text.WorkGraded"] = ("Graded: {0}", "تم التقييم: {0}"),
        ["notif.text.WeeklyReportReady"] = ("Weekly report ready: {0}", "التقرير الأسبوعي جاهز: {0}"),
        ["notif.text.EventReminder"] = ("Live lesson soon: {0}", "حصة مباشرة قريبًا: {0}"),
        ["notif.text.PaymentDue"] = ("Payment due: {0}", "موعد دفعة قريب: {0}"),
        ["notif.text.PaymentReceived"] = ("Payment received: {0}", "تم استلام الدفعة: {0}"),
        ["notif.text.PaymentFailed"] = ("Payment failed: {0}", "فشلت الدفعة: {0}"),
        ["notif.text.JoinRequest"] = ("{0} asked to join", "{0} طلب الانضمام"),
        ["notif.text.NewMember"] = ("{0} joined", "{0} انضم"),
        ["notif.text.WorkSubmitted"] = ("{0} turned in work", "{0} سلّم عملًا"),

        // A9 notifications page
        ["notifs.title"] = ("Notifications", "الإشعارات"),
        ["notifs.empty"] = ("No notifications yet.", "لا توجد إشعارات بعد."),
        ["notifs.markall"] = ("Mark all as read", "تحديد الكل كمقروء"),
        ["notifs.allgroups"] = ("All groups", "كل المجموعات"),
        ["notifs.filter"] = ("Filter", "تصفية"),
        ["notifs.unread"] = ("{0} unread", "{0} غير مقروء"),

        // A5 chat settings
        ["chatset.title"] = ("Chat settings", "إعدادات المحادثات"),
        ["chatset.sound"] = ("Play a sound when a message arrives", "تشغيل صوت عند وصول رسالة"),
        ["chatset.groups"] = ("Who can message me", "من يمكنه مراسلتي"),
        ["chatset.groups.hint"] = ("Teachers and assistants can always message you. This chooses whether other students in the group can.", "المعلمون والمساعدون يمكنهم مراسلتك دائمًا. هنا تختار هل يمكن لباقي الطلاب في المجموعة مراسلتك."),
        ["chatset.staffonly"] = ("Teachers and assistants only", "المعلمون والمساعدون فقط"),
        ["chatset.everyone"] = ("Everyone in the group", "كل أعضاء المجموعة"),
        ["chatset.blocked"] = ("Blocked people", "المحظورون"),
        ["chatset.noblocked"] = ("You have not blocked anyone.", "لم تحظر أحدًا."),
        ["btn.unblock"] = ("Unblock", "إلغاء الحظر"),

        // A6 payments
        ["pay.title"] = ("My payments", "مدفوعاتي"),
        ["pay.subs"] = ("Subscriptions", "الاشتراكات"),
        ["pay.nosubs"] = ("You have no subscriptions.", "ليس لديك اشتراكات."),
        ["pay.history"] = ("Payment history", "سجل المدفوعات"),
        ["pay.nohistory"] = ("No payments yet.", "لا توجد مدفوعات بعد."),
        ["pay.group"] = ("Group", "المجموعة"),
        ["pay.amount"] = ("Amount", "المبلغ"),
        ["pay.date"] = ("Date", "التاريخ"),
        ["pay.method"] = ("Method", "الوسيلة"),
        ["pay.status"] = ("Status", "الحالة"),
        ["pay.next"] = ("Next payment", "الدفعة القادمة"),
        ["pay.ref"] = ("Reference", "المرجع"),
        ["pay.status.Pending"] = ("Pending", "قيد الانتظار"),
        ["pay.status.Paid"] = ("Paid", "مدفوعة"),
        ["pay.status.Failed"] = ("Failed", "فاشلة"),
        ["pay.status.Refunded"] = ("Refunded", "مستردة"),
        ["pay.sub.Active"] = ("Active", "نشط"),
        ["pay.sub.Cancelled"] = ("Cancelled", "ملغى"),
        ["pay.sub.PastDue"] = ("Past due", "متأخر"),
        ["btn.cancelsub"] = ("Cancel subscription", "إلغاء الاشتراك"),
        ["pay.methods.note"] = ("Saved payment methods will appear here when the first payment provider is connected.", "ستظهر وسائل الدفع المحفوظة هنا عند ربط أول مزود دفع."),

        // A8 chat
        ["chat.title"] = ("Chat", "المحادثات"),
        ["chat.empty"] = ("No conversations yet. Open a person's profile and choose Message.", "لا توجد محادثات بعد. افتح ملف شخص واختر مراسلة."),
        ["chat.pick"] = ("Choose a conversation.", "اختر محادثة."),
        ["chat.placeholder"] = ("Write a message", "اكتب رسالة"),
        ["chat.send"] = ("Send", "إرسال"),
        ["chat.block"] = ("Block", "حظر"),
        ["chat.you"] = ("You: ", "أنت: "),
        ["chat.cannot"] = ("You cannot send messages in this conversation.", "لا يمكنك إرسال رسائل في هذه المحادثة."),
        ["chat.message"] = ("Message", "مراسلة"),
        ["err.chat_empty"] = ("Write a message first.", "اكتب رسالة أولًا."),
        ["err.chat_long"] = ("The message is too long (2000 characters at most).", "الرسالة طويلة جدًا (٢٠٠٠ حرف كحد أقصى)."),
        ["err.chat_not_allowed"] = ("You cannot message this person.", "لا يمكنك مراسلة هذا الشخص."),
        ["loading"] = ("Loading...", "جارٍ التحميل..."),
        ["join.title"] = ("Join group", "الانضمام إلى المجموعة"),
        ["join.notfound"] = ("This group was not found.", "لم يتم العثور على هذه المجموعة."),
        ["join.back"] = ("Back to my groups", "العودة إلى مجموعاتي"),
        ["join.already"] = ("You are already a member of this group.", "أنت عضو بالفعل في هذه المجموعة."),
        ["join.pending"] = ("Your request is waiting for the teacher to accept it.", "طلبك في انتظار موافقة المعلم."),
        ["join.banned"] = ("You cannot join this group.", "لا يمكنك الانضمام إلى هذه المجموعة."),
        ["join.per_month"] = ("per month", "شهريًا"),
        ["join.per_year"] = ("per year", "سنويًا"),
        ["join.one_time"] = ("one-time payment", "دفعة واحدة"),
        ["join.you_pay_only"] = ("This is the full price. There are no extra fees for you.", "هذا هو السعر كاملًا. لا توجد رسوم إضافية عليك."),
        ["join.approval_note"] = ("The teacher accepts new members. Send your request and wait for the answer.", "المعلم يقبل الأعضاء الجدد. أرسل طلبك وانتظر الرد."),
        ["join.no_methods"] = ("Payment is not available right now. Try again later.", "الدفع غير متاح حاليًا. حاول لاحقًا."),
        ["join.choose_method"] = ("Choose how to pay", "اختر طريقة الدفع"),
        ["join.btn.pay"] = ("Continue to payment", "المتابعة إلى الدفع"),
        ["join.btn.request"] = ("Send request", "إرسال الطلب"),
        ["join.btn.join"] = ("Join", "انضمام"),
        ["pay.method.instapay"] = ("Instapay", "إنستا باي"),
        ["pay.method.fawry"] = ("Fawry", "فوري"),
        ["pay.method.wallet"] = ("Mobile wallet (Vodafone Cash and others)", "محفظة موبايل (فودافون كاش وغيرها)"),
        ["pay.method.card"] = ("Debit or credit card", "بطاقة خصم أو ائتمان"),
        ["err.join_answers"] = ("Answer all the questions.", "أجب عن جميع الأسئلة."),
        ["err.join_method"] = ("Choose a payment method.", "اختر طريقة الدفع."),
        ["return.title"] = ("Payment result", "نتيجة الدفع"),
        ["return.paid"] = ("Payment received", "تم استلام الدفعة"),
        ["return.paid.note"] = ("Welcome to {0}. You are now a member.", "أهلًا بك في {0}. أصبحت الآن عضوًا."),
        ["return.failed"] = ("Payment failed", "فشلت عملية الدفع"),
        ["return.failed.note"] = ("You were not charged. You can try again.", "لم يتم خصم أي مبلغ. يمكنك المحاولة مرة أخرى."),
        ["return.try_again"] = ("Try again", "حاول مرة أخرى"),
        ["return.pending"] = ("Waiting for payment confirmation", "في انتظار تأكيد الدفع"),
        ["return.pending.note"] = ("Some payment methods take a few minutes to confirm. You will get a notification when it is done.", "بعض وسائل الدفع تحتاج بضع دقائق للتأكيد. سيصلك إشعار عند اكتمالها."),
        ["return.refresh"] = ("Check again", "تحقق مرة أخرى"),
        ["dev.pay.note"] = ("Test payment page (Development only). No money moves.", "صفحة دفع تجريبية (للتطوير فقط). لا يتم تحويل أي مبلغ."),
        ["dev.pay.paid"] = ("Pay successfully", "دفع ناجح"),
        ["dev.pay.failed"] = ("Fail the payment", "فشل الدفع"),

        // A10 search
        ["search.title"] = ("Search", "بحث"),
        ["search.placeholder"] = ("Search people", "ابحث عن أشخاص"),
        ["search.members"] = ("People", "الأشخاص"),
        ["search.none"] = ("No results.", "لا توجد نتائج."),
        ["search.short"] = ("Type at least 2 letters.", "اكتب حرفين على الأقل."),
        ["search.scope"] = ("Searches the members of your own groups.", "يبحث في أعضاء مجموعاتك فقط."),
        ["nav.chat"] = ("Chat", "المحادثات"),
        ["nav.notifications"] = ("Notifications", "الإشعارات"),
        ["notfound"] = ("Page not found", "الصفحة غير موجودة"),
    };
}
