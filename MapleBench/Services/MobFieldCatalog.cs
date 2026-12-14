namespace MapleBench.Services;

/// <summary>How a mob field should be presented and validated.</summary>
public enum MobFieldKind
{
    /// <summary>A number. The overwhelming majority.</summary>
    Int,

    /// <summary>A 0/1 int the client treats as a boolean — render a checkbox.</summary>
    Flag,

    /// <summary>Free text.</summary>
    Text,

    /// <summary>The packed elemental table, e.g. "F2I1" — fire weak, ice immune.</summary>
    Elem,
}

/// <summary>
/// One field of a mob's <c>info</c> node, described well enough to render.
/// </summary>
/// <param name="Key">The raw WZ property name. This is what gets written.</param>
/// <param name="Label">What a person calls it.</param>
/// <param name="Group">Section heading on the card.</param>
/// <param name="Unit">"ms", "%", "px" — appended after the input. Null for a bare number.</param>
/// <param name="Hint">One line of help, shown where there is room.</param>
public sealed record MobFieldSpec(
    string Key,
    string Label,
    string Group,
    MobFieldKind Kind = MobFieldKind.Int,
    string? Unit = null,
    string? Hint = null);

/// <summary>
/// The names, groupings and labels for a mob's <c>info</c> node.
///
/// This lives in C#, and deliberately not in the view, because three separate
/// consumers need the same answer: the mob card's layout, the bulk editor's field
/// picker, and validation. The reference implementation this is modelled on kept
/// its equivalent inside a React component, which is exactly why its bulk-edit
/// dialog carries a second, shorter, partly-wrong field list — including one entry
/// (<c>count</c>) that is not a Mob.wz field at all.
///
/// The catalog is descriptive, not prescriptive: a mob may carry fields that are
/// not here (they surface as "extra"), and may be missing most of the ones that
/// are. Nothing is written unless the user edits it.
///
/// Labels matter more than they look. "pushed" is the single most valuable
/// relabel in the set — it is knockback resistance, and left as "pushed" it is a
/// number people leave alone because they cannot guess what it does.
/// </summary>
public static class MobFieldCatalog
{
    /// <summary>Section order on the card. Anything uncatalogued lands in "Other".</summary>
    public static readonly string[] GroupOrder =
    {
        "身份", "生命", "战斗", "防御", "移动",
        "恢复", "标志", "奖励", "行为", "显示", "其他",
    };

    private static readonly MobFieldSpec[] All =
    {
        // --- Identity -------------------------------------------------------
        new("level",              "等级",                   "身份"),
        new("mobType",            "怪物类型",               "身份", MobFieldKind.Text),
        new("category",           "类别",                   "身份"),
        new("link",               "链接至",                 "身份", MobFieldKind.Text,
            Hint: "此怪物的真实数据在链接的图像里，在这里改不会生效。"),
        new("summonType",         "召唤类型",               "身份"),

        // --- Vitals ---------------------------------------------------------
        new("maxHP",              "最大 HP",                "生命"),
        new("maxMP",              "最大 MP",                "生命"),
        new("hp",                 "HP",                     "生命"),
        new("mp",                 "MP",                     "生命"),
        new("exp",                "经验",                   "生命"),

        // --- Combat ---------------------------------------------------------
        new("PADamage",           "物理攻击",               "战斗"),
        new("MADamage",           "魔法攻击",               "战斗"),
        new("acc",                "命中",                   "战斗"),
        new("eva",                "回避",                   "战斗"),
        new("pushed",             "击退抗性",               "战斗", Hint: "打断怪物所需的伤害。"),
        new("fixedDamage",        "固定伤害",               "战斗",
            Hint: "每次攻击固定造成此值。-1 表示关闭——这是数字，不是标志。"),

        // --- Defense --------------------------------------------------------
        new("PDDamage",           "物理防御",               "防御"),
        new("MDDamage",           "魔法防御",               "防御"),
        new("PDRate",             "物理防御 %",             "防御", MobFieldKind.Int, "%"),
        new("MDRate",             "魔法防御 %",             "防御", MobFieldKind.Int, "%"),
        new("elemAttr",           "元素表",                 "防御", MobFieldKind.Elem,
            Hint: "成对的压缩值，如 F2I1——火弱、冰免疫。"),

        // --- Movement -------------------------------------------------------
        new("speed",              "速度",                   "移动"),
        new("flySpeed",           "飞行速度",               "移动"),
        new("chaseSpeed",         "追击速度",               "移动"),

        // --- Recovery -------------------------------------------------------
        new("hpRecovery",         "HP 恢复",                "恢复"),
        new("mpRecovery",         "MP 恢复",                "恢复"),

        // --- Flags ----------------------------------------------------------
        new("boss",               "BOSS",                   "标志", MobFieldKind.Flag),
        new("undead",             "不死",                   "标志", MobFieldKind.Flag),
        new("firstAttack",        "主动攻击",               "标志", MobFieldKind.Flag),
        new("bodyAttack",         "身体攻击",               "标志", MobFieldKind.Flag),
        new("invincible",         "无敌",                   "标志", MobFieldKind.Flag),
        new("notAttack",          "不可被攻击",             "标志", MobFieldKind.Flag),
        new("changeableAttr",     "可变更属性",             "标志", MobFieldKind.Flag),
        new("escort",             "护送",                   "标志", MobFieldKind.Flag),
        new("partyBonusMob",      "组队奖励怪",             "标志", MobFieldKind.Flag),
        new("noFlip",             "从不翻转",               "标志", MobFieldKind.Flag),
        new("onlyNormalAttack",   "仅普通攻击",             "标志", MobFieldKind.Flag),

        // --- Rewards --------------------------------------------------------
        new("publicReward",       "公共奖励",               "奖励", MobFieldKind.Flag),
        new("explosiveReward",    "爆炸奖励",               "奖励", MobFieldKind.Flag),
        new("dropItemPeriod",     "掉落周期",               "奖励"),
        new("rareItemDropLevel",  "稀有掉落等级",           "奖励"),
        new("getCP",              "嘉年华点数",             "奖励"),
        new("charismaEXP",        "领袖气质经验",           "奖励"),

        // --- Behaviour ------------------------------------------------------
        new("removeAfter",        "消失时间",               "行为", MobFieldKind.Int, "ms"),
        new("chargeCount",        "冲锋次数",               "行为"),
        new("mobZone",            "怪物区域",               "行为"),
        new("buff",               "受击增益",               "行为",
            Hint: "未设置时为 -1。"),
        new("ignoreFieldOut",     "忽略出界",               "行为", MobFieldKind.Flag),

        // --- Display --------------------------------------------------------
        new("hpTagColor",         "血条颜色",               "显示"),
        new("hpTagBgcolor",       "血条背景色",             "显示"),
        new("hideHP",             "隐藏血条",               "显示", MobFieldKind.Flag),
        new("hideName",           "隐藏名称",               "显示", MobFieldKind.Flag),
        new("speakWidth",         "对话框宽度",             "显示", MobFieldKind.Int, "px"),
    };

    private static readonly Dictionary<string, MobFieldSpec> ByKey =
        All.ToDictionary(f => f.Key, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyList<MobFieldSpec> Fields => All;

    public static MobFieldSpec? Find(string key) =>
        ByKey.TryGetValue(key, out MobFieldSpec? spec) ? spec : null;

    /// <summary>
    /// Where an uncatalogued key should appear. Everything unknown is still shown
    /// — a field this catalog has never heard of is exactly the thing a user
    /// editing an unusual client most needs to see.
    /// </summary>
    public static MobFieldSpec Unknown(string key) =>
        new(key, key, "其他", MobFieldKind.Text);

    /// <summary>The catalog's index for a group, for stable ordering.</summary>
    public static int GroupRank(string group)
    {
        int index = Array.IndexOf(GroupOrder, group);
        return index < 0 ? GroupOrder.Length : index;
    }
}
