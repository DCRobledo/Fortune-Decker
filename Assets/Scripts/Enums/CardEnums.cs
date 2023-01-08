public enum CardType
{
    SHOOT,
    AOE,
    EFFECT,
    SPECIAL,
    FINAL
}

public enum CardRarity 
{
    COMMON,
    INFREQUENT,
    RARE,
    SPECIAL,
    WIN
}

public enum ProjectileSpeed 
{
    SLOW = 5,
    MEDIUM = 15,
    FAST = 30
}

public enum ProjectileRange 
{
    SHORT = 5,
    MEDIUM = 8,
    LONG = 15,
    INFINITE = -1
}

public enum TargetStat 
{
    SPEED,
    DAMAGE,
    HEALTH,
    COOLDOWN
}