namespace MapleBench.Services;

/// <summary>How a skill field should be presented and validated.</summary>
public enum SkillFieldKind
{
    /// <summary>A number. The overwhelming majority.</summary>
    Int,

    /// <summary>A 0/1 int the client treats as a boolean — render a checkbox.</summary>
    Flag,

    /// <summary>Free text.</summary>
    Text,

    /// <summary>An (x, y) pair — the corners of an attack box. Written "12, 34".</summary>
    Point,
}

/// <summary>
/// One field of a skill's level data, described well enough to render.
/// </summary>
/// <param name="Key">The raw WZ property name. This is what gets written.</param>
/// <param name="Label">What a person calls it.</param>
/// <param name="Group">Section heading on the card / column group in the table.</param>
/// <param name="Unit">"s", "ms", "%", "px" — appended after the value. Null for a bare number.</param>
/// <param name="Hint">One line of help, shown where there is room.</param>
public sealed record SkillFieldSpec(
    string Key,
    string Label,
    string Group,
    SkillFieldKind Kind = SkillFieldKind.Int,
    string? Unit = null,
    string? Hint = null);

/// <summary>
/// The names, groupings, labels and units for a skill's per-level fields.
///
/// Same shape and same reasoning as <see cref="MobFieldCatalog"/>: it lives in C#
/// because three consumers need the same answer — the level table's column
/// headers, the bulk editor's field picker, and write-time type inference — and a
/// copy of it inside a view component is how the reference app ended up with two
/// disagreeing field lists.
///
/// Every key here was taken from a v232 client rather than from a wiki. The
/// frequency counts in the comments are the number of skills whose <c>common</c>
/// block carries that key, out of 3,937 that have one.
///
/// The unit column is the part that earns its keep, and it is also the part the
/// documentation gets wrong. <c>time</c>, <c>subTime</c> and <c>cooltime</c> are
/// <b>seconds</b>, not milliseconds: Hyper Body (1301007) stores
/// <c>time = "80+12*x"</c> against <c>maxLevel = 10</c>, which is 200 — a
/// 200-second buff, and 200 ms of Hyper Body is not a thing. The millisecond
/// fields are the ones that say so (<c>cooltimeMS</c>) or that describe animation
/// (<c>attackDelay</c>, <c>ballDelay</c>). Labelling a seconds field "ms" would
/// have someone multiply by a thousand and wonder why the buff never ends.
///
/// The catalog is descriptive, not prescriptive: a skill may carry keys that are
/// not here (they surface under "Other" with their raw name, which is exactly what
/// someone editing a private-server client needs), and will be missing most of the
/// ones that are.
/// </summary>
public static class SkillFieldCatalog
{
    /// <summary>Section order. Anything uncatalogued lands in "Other".</summary>
    public static readonly string[] GroupOrder =
    {
        "成长", "伤害", "消耗", "时机", "目标",
        "效果", "属性", "需求", "槽位", "其他",
    };

    private static readonly SkillFieldSpec[] All =
    {
        // --- Progression ----------------------------------------------------
        new("maxLevel",        "最大等级",               "成长", SkillFieldKind.Int, null,
            Hint: "通用公式计算到第几级。只有存在通用技能块（common）时才有意义。"),
        new("masterLevel",     "精通等级",               "成长", SkillFieldKind.Int, null,
            Hint: "使用精通书之前的上限。"),
        new("combatOrders",    "战斗命令影响",           "成长", SkillFieldKind.Flag),

        // --- Damage ---------------------------------------------------------
        new("damage",          "伤害",                   "伤害", SkillFieldKind.Int, "%",   // 1,362 skills
            Hint: "是角色攻击力的百分比，不是固定数值。"),
        new("damagepc",        "每段伤害",               "伤害", SkillFieldKind.Int, "%"),
        new("attackCount",     "每次攻击段数",           "伤害"),                            // 983
        new("bulletCount",     "发射子弹数",             "伤害"),                            // 124
        new("mobCount",        "命中怪物数",             "伤害"),                            // 1,278
        new("mastery",         "精通",                   "伤害", SkillFieldKind.Int, "%"),   // 99
        new("pad",             "物理攻击",               "伤害"),
        new("mad",             "魔法攻击",               "伤害"),
        new("padX",            "物理攻击加成",           "伤害"),                            // 131
        new("madX",            "魔法攻击加成",           "伤害"),                            // 64
        new("fixdamage",       "固定伤害",               "伤害", SkillFieldKind.Int, null,
            Hint: "每次攻击固定造成此值，无视攻击力。-1 表示关闭。"),
        new("criticaldamage",  "暴击伤害",               "伤害", SkillFieldKind.Int, "%"),   // 82
        new("criticaldamageMin", "最小暴击伤害",         "伤害", SkillFieldKind.Int, "%"),
        new("criticaldamageMax", "最大暴击伤害",         "伤害", SkillFieldKind.Int, "%"),
        new("cr",              "暴击率",                 "伤害", SkillFieldKind.Int, "%"),   // 131
        new("damR",            "伤害增加",               "伤害", SkillFieldKind.Int, "%"),   // 184
        new("bdR",             "BOSS 伤害",              "伤害", SkillFieldKind.Int, "%"),   // 66
        new("ignoreMobpdpR",   "无视怪物防御",           "伤害", SkillFieldKind.Int, "%"),   // 109
        new("dot",             "持续伤害",               "伤害", SkillFieldKind.Int, null,   // 106
            Hint: "每一跳造成的伤害，持续 dotTime 秒。"),
        new("dotTime",         "持续伤害时长",           "伤害", SkillFieldKind.Int, "s"),   // 91
        new("dotInterval",     "持续伤害跳间隔",         "伤害", SkillFieldKind.Int, "s"),   // 88
        new("damPlus",         "固定伤害加成",           "伤害"),                            // 47

        // --- Cost -----------------------------------------------------------
        new("mpCon",           "MP 消耗",                "消耗"),                              // 1,522
        new("hpCon",           "HP 消耗",                "消耗"),                              // 36
        new("mpRCon",          "MP 消耗（最大 MP 的百分比）", "消耗", SkillFieldKind.Int, "%"),
        new("hpRCon",          "HP 消耗（最大 HP 的百分比）", "消耗", SkillFieldKind.Int, "%"),     // 26
        new("forceCon",        "能量消耗",               "消耗"),                              // 82
        new("bulletConsume",   "消耗子弹数",             "消耗"),                              // 16
        new("itemCon",         "消耗物品",               "消耗", SkillFieldKind.Int, null,
            Hint: "这里是物品 ID，不是数量——数量在 itemConNo 里。"),
        new("itemConNo",       "消耗物品数量",           "消耗"),
        new("iceGageCon",      "冰系量表消耗",           "消耗"),                              // 100
        new("mpConReduce",     "MP 消耗减少",            "消耗", SkillFieldKind.Int, "%"),

        // --- Timing ---------------------------------------------------------
        // Seconds unless the key says otherwise; see the class comment.
        new("time",            "持续时间",               "时机", SkillFieldKind.Int, "s"),   // 1,207
        new("subTime",         "次要持续时间",           "时机", SkillFieldKind.Int, "s"),   // 166
        new("cooltime",        "冷却时间",               "时机", SkillFieldKind.Int, "s"),   // 651
        new("cooltimeMS",      "冷却时间（毫秒）",       "时机", SkillFieldKind.Int, "ms"),  // 27
        new("attackDelay",     "攻击延迟",               "时机", SkillFieldKind.Int, "ms"),  // 65
        new("ballDelay",       "弹道延迟",               "时机", SkillFieldKind.Int, "ms"),  // 32
        new("cancelableTime",  "可取消时间",             "时机", SkillFieldKind.Int, "ms"),  // 88
        new("updatableTime",   "可刷新时间",             "时机", SkillFieldKind.Int, "ms"),  // 64

        // --- Targeting ------------------------------------------------------
        new("lt",              "攻击范围：左上",         "目标", SkillFieldKind.Point, null,   // 1,309
            Hint: "相对角色的坐标。以点存储，所以各级都一样。"),
        new("rb",              "攻击范围：右下",         "目标", SkillFieldKind.Point),      // 1,309
        new("lt2",             "第二范围：左上",         "目标", SkillFieldKind.Point),        // 71
        new("rb2",             "第二范围：右下",         "目标", SkillFieldKind.Point),      // 71
        new("range",           "范围",                   "目标", SkillFieldKind.Int, "px"),    // 223

        // --- Effects --------------------------------------------------------
        new("prop",            "触发几率",               "效果", SkillFieldKind.Int, "%"),  // 500
        new("subProp",         "次要几率",               "效果", SkillFieldKind.Int, "%"),  // 19
        new("hcProp",          "超级几率",               "效果", SkillFieldKind.Int, "%"),  // 52
        new("stanceProp",      "霸体几率",               "效果", SkillFieldKind.Int, "%"),  // 30
        new("morph",           "变身 ID",                "效果"),                           // 29
        new("speed",           "移动速度",               "效果", SkillFieldKind.Int, "%"),  // 43
        new("jump",            "跳跃力",                 "效果", SkillFieldKind.Int, "%"),  // 7
        new("asrR",            "异常状态抗性",           "效果", SkillFieldKind.Int, "%"),  // 71
        new("terR",            "元素抗性",               "效果", SkillFieldKind.Int, "%"),  // 52
        new("mhpR",            "最大 HP",                "效果", SkillFieldKind.Int, "%"),  // 70
        new("mmpR",            "最大 MP",                "效果", SkillFieldKind.Int, "%"),  // 36
        new("er",              "回避率",                 "效果", SkillFieldKind.Int, "%"),  // 31
        new("speedMax",        "速度上限",               "效果", SkillFieldKind.Int, "%"),  // 38
        new("actionSpeed",     "攻击速度",               "效果"),                           // 37
        new("psdSpeed",        "被动速度",               "效果", SkillFieldKind.Int, "%"),  // 54
        new("psdJump",         "被动跳跃",               "效果", SkillFieldKind.Int, "%"),  // 41
        new("expR",            "经验获取",               "效果", SkillFieldKind.Int, "%"),  // 16

        // --- Stats ----------------------------------------------------------
        new("pdd",             "武器防御",               "属性"),
        new("mdd",             "魔法防御",               "属性"),
        new("acc",             "命中",                   "属性"),
        new("eva",             "回避",                   "属性"),
        new("strX",            "力量加成",               "属性"),                             // 83
        new("dexX",            "敏捷加成",               "属性"),                             // 92
        new("intX",            "智力加成",               "属性"),                             // 66
        new("lukX",            "幸运加成",               "属性"),                             // 68
        new("indiePad",        "攻击（独立）",           "属性", SkillFieldKind.Int, null,    // 128
            Hint: "'indie' 加成与其他所有来源叠加，而不是替换它们。"),
        new("indieMad",        "魔法攻击（独立）",       "属性"),                         // 109
        new("indieDamR",       "伤害（独立）",           "属性", SkillFieldKind.Int, "%"),    // 70

        // --- Requirements ---------------------------------------------------
        new("req",             "前置技能",               "需求", SkillFieldKind.Text, null,
            Hint: "是「技能 ID -> 等级」的一组条目，不是单个数值。"),
        new("reqLev",          "所需角色等级",           "需求"),
        new("reqSkillLevel",   "所需技能等级",           "需求"),
        new("reqGuildLevel",   "所需公会等级",           "需求"),

        // --- Slots ----------------------------------------------------------
        // The generic carriers. The description string in String.wz refers to them
        // by name ("Attack Power: +#x, Magic ATT: +#y"), so what they mean is
        // per-skill and the label cannot say more than this honestly.
        new("x",               "槽位 x",                 "槽位", SkillFieldKind.Int, null,    // 1,640
            Hint: "通用数值。技能描述文本里用 #x 引用它。"),
        new("y",               "槽位 y",                 "槽位", SkillFieldKind.Int, null,    // 866
            Hint: "通用数值，在描述里用 #y 引用。"),
        new("z",               "槽位 z",                 "槽位"),                             // 476
        new("u",               "槽位 u",                 "槽位"),                             // 221
        new("v",               "槽位 v",                 "槽位"),                             // 245
        new("w",               "槽位 w",                 "槽位"),                             // 390
        new("s",               "槽位 s",                 "槽位"),                             // 198
        new("q",               "槽位 q",                 "槽位"),                             // 142
        new("t",               "槽位 t",                 "槽位"),                             // 47

        // --- Other ----------------------------------------------------------
        new("hs",              "描述键",                 "其他", SkillFieldKind.Text, null,   // 1,782 level nodes
            Hint: "指定 String.wz 显示哪段描述。不是数字。"),
        new("dateExpire",      "到期时间",               "其他", SkillFieldKind.Text, null,
            Hint: "格式 yyyyMMddHH。此后技能失效。"),
    };

    private static readonly Dictionary<string, SkillFieldSpec> ByKey =
        All.ToDictionary(f => f.Key, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyList<SkillFieldSpec> Fields => All;

    public static SkillFieldSpec? Find(string key) =>
        ByKey.TryGetValue(key, out SkillFieldSpec? spec) ? spec : null;

    /// <summary>
    /// Where an uncatalogued key should appear. Everything unknown is still shown
    /// — a client that adds its own skill fields is precisely the case where
    /// hiding them would make this tool useless.
    /// </summary>
    public static SkillFieldSpec Unknown(string key) =>
        new(key, key, "其他", SkillFieldKind.Text);

    /// <summary>The catalog's index for a group, for stable ordering.</summary>
    public static int GroupRank(string group)
    {
        int index = Array.IndexOf(GroupOrder, group);
        return index < 0 ? GroupOrder.Length : index;
    }

    /// <summary>
    /// A key's position in the catalog, so columns come out in a stable, meaningful
    /// order rather than in whatever order the archive happens to store them.
    /// Uncatalogued keys sort after every known one, alphabetically among themselves.
    /// </summary>
    public static int Rank(string key)
    {
        for (int i = 0; i < All.Length; i++)
        {
            if (string.Equals(All[i].Key, key, StringComparison.OrdinalIgnoreCase))
                return i;
        }
        return All.Length;
    }
}
