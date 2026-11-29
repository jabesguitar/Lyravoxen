namespace Lyravoxen.Models;

public static class LyricsNavigation
{
    public static int WrapIndex(int currentIndex, int direction, int count)
    {
        if (count <= 0) return -1;
        if (currentIndex < 0) return direction < 0 ? count - 1 : 0;
        var step = Math.Sign(direction);
        if (step == 0) return Math.Clamp(currentIndex, 0, count - 1);
        return ((currentIndex + step) % count + count) % count;
    }
}
