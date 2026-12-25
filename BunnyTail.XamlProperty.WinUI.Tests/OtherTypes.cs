namespace BunnyTail.XamlProperty;

internal static class OtherTypes
{
    public const string Source =
        """
        namespace Test
        {
            public sealed class Other
            {
                public const int Number = 1;

                public static Other Default { get; } = new();
            }

            public static class Pair
            {
                public const int Size = 2;
            }

            public static class OtherExtensions
            {
                public static int Twice(this int value) => value * 2;
            }

            public partial class Settings
            {
                public static Settings Default { get; } = new(1);

                public static int[,] Matrix { get; } = new int[1, 1];

                public int Size { get; set; }

                public Settings(int size)
                {
                    Size = size;
                }

                public static Settings Create(string text) => new(text.Length);

                public int Scale(string text) => text.Length;

                public static implicit operator Settings(int size) => new(size);

                public static implicit operator int(Settings settings) => settings.Size;
            }

            public partial class TestElement
            {
                private static int OtherSize => 1;
            }
        }

        namespace Test.Others
        {
            public enum OtherKind
            {
                First,
                Second
            }

            public static class OtherValues
            {
                public const int Answer = 42;
            }
        }
        """;
}
