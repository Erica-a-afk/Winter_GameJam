namespace PAP
{
    /// <summary>게임에서 나는 소리. 이름이 Audio 폴더의 파일 이름 앞부분과 같다. StepSand면 StepSand_1, StepSand_2…가 번갈아 난다.</summary>
    public enum Sound
    {
        // 거북이
        StepGrass, StepSand, StepSnow, StepIce, StepAsh, StepStone, StepWater, PickUp, Throw, Dive, Surface, ShakeOff,
        // 구슬
        OrbLand, OrbSeat, OrbLift, OrbFly,
        // 섬이 합쳐지고 갈라질 때
        IsleRise, IsleSink, LandJoin, LandSplash, ShardJoin, Grow, MoodPlain, MoodDesert, MoodRiver, MoodIce, MoodVolcano,
        // 퍼즐 장치
        StonePush, StoneSettle, Nudge, CartBump, PressIn, TileTurn, WaterFill, PlateDown, IceSlide, IceBreak, LavaSink, LavaStep, SpotOpen, Solve,
        // 문과 고리
        GateSlip, GateFall, GateThud, GateBurst, BoltRattle, BoltDrop, ShardLift, RingHit, RingDone, Burrow,
        // 화면
        Tick, Accept,
        // 가끔 들리는 자연
        Bird, Gull, Wave, Insect, IceCreak, Rumble, Creak, Gust, SandGust, FishJump, Frost, LavaPop,
        // 퍼즐을 되돌리는 종
        Bell,
        // 물길에 용암이 차오를 때
        LavaFill
    }

    /// <summary>밟으면 제 소리를 내는 땅.</summary>
    public interface IStepSound
    {
        Sound Step { get; }
    }
}
