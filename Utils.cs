using SFML.System;

internal static class Utils
{
    public static float SqrMagnitude(this Vector2f input)
    {
        var sqrLength = input.X * input.X + input.Y * input.Y;
        return sqrLength;
    }

    public static Vector2f RotateVector(Vector2f input, float angle)
    {
        return new Vector2f(
            input.X * MathF.Cos(angle) - input.Y * MathF.Sin(angle),
            input.X * MathF.Sin(angle) + input.Y * MathF.Cos(angle));
    }

    public static float AngleBetween(Vector2f v1, Vector2f v2)
    {
        return (float)Math.Acos(Dot(v1.Normalize(), v2.Normalize()));
    }

    public static float ToDegrees(this float angle)
    {
        return 180 / MathF.PI * angle;
    }

    public static float ToRadians(this float angle)
    {
        return MathF.PI / 180 * angle;
    }

    public static float Distance(Vector2f v1, Vector2f v2)
    {
        return MathF.Sqrt(SqrMagnitude(v1 - v2));
    }

    public static Vector2f Normalize(this Vector2f input)
    {
        var length = MathF.Sqrt(input.X * input.X + input.Y * input.Y);

        if (length != 0 && length != 1)
        {
            input.X /= length;
            input.Y /= length;
        }

        return input;
    }

    public static float Lerp(this float f1, float f2, float t, bool clamped = true)
    {
        if (clamped)
            t = t > 1.0f ? 1.0f : t;

        return f1 * (1 - t) + f2 * t;
    }

    public static Vector2f Lerp(Vector2f v1, Vector2f v2, float t)
    {
        var x = Lerp(v1.X, v2.X, t);
        var y = Lerp(v1.Y, v2.Y, t);
        return new Vector2f(x, y);
    }

    public static float Dot(Vector2f lhs, Vector2f rhs)
    {
        var dotProduct = lhs.X * rhs.X + lhs.Y * rhs.Y;
        return dotProduct;
    }
}