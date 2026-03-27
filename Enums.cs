namespace ProyectoKryptide
{
    public enum TipoKryptom
    {
        None,
        Darkness,
        Light,
        Fairy,
        Fire,
        Water,
        Plant,
        Psychic,
        Ghost,
        Dragon,
        Ice,
        Bug,
        Rock,
        Sand
    }

    public enum MoveCategory
    {
        Physical,
        Special,
        Status
    }
    
    public enum MoveTarget
    {
        Opponent,
        Self,
        AllOpponents
    }

    public enum MoveEffect
    {
        None,
        Burn, Poison, Paralyze, Freeze, Sleep, Confuse, 
        LowerAttack, LowerDefense, LowerSpAttack, LowerSpDefense, LowerSpeed,
        LowerAccuracy, LowerEvasion,
        RaiseAttack, RaiseDefense, RaiseSpAttack, RaiseSpDefense, RaiseSpeed,
        RaiseAllStats, Recoil, Drain, AlwaysCrit, Trap, WheatherRain, WeatherSun, WeatherSand, WeatherHail,
        SetFieldFairy, SetFieldDark, SetFieldPsychic, IgnoreAbility, CopyMove, Curse
    }

    public enum Stat
    {
        HP,
        Attack,
        Defense,
        SpAttack,
        SpDefense,
        Speed,
        Accuracy,
        Evasion
    }

    public enum StatusCondition
    {
        None,
        Burn,
        Poison,
        Paralyze,
        Freeze,
        Sleep,
        Confuse
    }

    public enum VolatileStatus
    {
        None,
        Confused
    }

    public enum Weather
    {
        None,
        Rain,
        Sun,
        Sand,
        Hail
    }

    public enum BattleState
    {
        Start,
        ActionSelection,
        MoveSelection,
        PerformMove,
        Busy,
        PartyScreen,
        BagScreen,
        AboutToUse,
        MoveToForget,
        BattleOver
    }

    public enum BattleAction
    {
        Move,
        Switch,
        Bag,
        Run
    }

    public enum GrowthRate
    {
        Slow,
        Medium,
        Fast
    }

    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        VeryRare
    }

    public enum ItemType
    {
        Pokemon,
        TmHm,
        Berry,
        Medicine,
        BattleItem,
        KeyItem
    }

    public enum GameState
    {
        FreeRoam,
        Shop,
        Battle,
        MainMenu,
        GameOver,
        Victory
    }

    public enum BiomeID
    {
        UmbralForest, SolarArchipielago, FaeryValley,
        DeepAbyss, PrimordialJungle, EternalCementery,
        DraconicMountains, StoneCanyon, StoneForest, DuneSea, DimensionalNexus,
        MagnaCaldron, VolcanicPeak, CrystalCaverns
    }


}

