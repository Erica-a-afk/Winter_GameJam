namespace PAP
{
    public enum JarContent { Empty, Water, Ice, Lava }

    /// <summary>항아리에 담긴 것을 쏟아 부으면 반응하는 것.</summary>
    public interface IPourTarget
    {
        bool Accepts(JarContent content);
        void Pour(JarContent content);
    }

    /// <summary>불이 붙어 있으면 빈 항아리로 용암을 다시 떠 올 수 있는 것.</summary>
    public interface IFireSource
    {
        bool IsLit { get; }
    }
}
