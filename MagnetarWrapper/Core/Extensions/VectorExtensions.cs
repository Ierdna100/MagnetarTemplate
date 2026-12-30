using BotWorld.wit.Imports.magnetar.bot;

namespace MagnetarWrapper.Core.Extensions;

using Vector = IIoImports.Vector;

/// <summary>
/// Helper Vector extension methods. Implemented to work nicely with the exported IIoImports.Vector class with
/// double-precision floating point numbers. You may instead use the Vector2 class from C# for single-precision
/// floating point numbers.
/// </summary>
public static class VectorExtensions
{
    public const double vectorEqualEpsilon = 1e-5;
    public const double pi3 = 3 * Math.PI;

    extension(in IIoImports.Position v)
    {
        /// <summary>
        /// Creates a copy in form of a Vector.
        /// </summary>
        /// <returns>Vector representation of Position.</returns>
        public Vector ToVector()
        {
            return new(v.x, v.y);
        }
    }

    extension(in IIoImports.Velocity v)
    {
        /// <summary>
        /// Creates a copy in the form of a Vector.
        /// </summary>
        /// <returns>Vector representation of Velocity.</returns>
        public Vector ToVector()
        {
            return new(v.x, v.y);
        }
    }

    extension(in Vector v)
    {
        /// <summary>
        /// Magnitude of vector. Re-calculates the value each time, it is recommended to cache it in calls for this reason.
        /// 
        /// Equivalent to Sqrt(x * x + y * y)
        /// </summary>
        public double Magnitude
        {
            get
            {
                return Math.Sqrt(v.x * v.x + v.y * v.y);
            }
        }

        /// <summary>
        /// Magnitude squared of a vector (avoids a square root call). Re-calculates the value each time, it is recommended
        /// to cache it in calls for this reason.
        /// 
        /// Equivalent to (x * x + y * y)
        /// </summary>
        public double SqrMagnitude
        {
            get
            {
                return v.x * v.x + v.y * v.y;
            }
        }

        /// <summary>
        /// New vector instance perpendicular to this one (counter-clockwise, as +Y is CCW to +X).
        /// 
        /// New.x = -old.y
        /// New.y = old.x
        /// </summary>
        public Vector Perpendicular
        {
            get
            {
                return new Vector(-v.y, v.x);
            }
        }
    }

    extension(ref Vector v)
    {
        /// <summary>
        /// Normalize this vector instance (modify it so it has a magnitude of 1).
        /// </summary>
        /// <returns>Existing vector for chained operations.</returns>
        public Vector Normalize()
        {
            double magnitude = v.Magnitude;
            if (magnitude < vectorEqualEpsilon)
            {
                return Vector.Zero;
            }
            v.x /= magnitude;
            v.y /= magnitude;
            return v;
        }

        /// <summary>
        /// Modify this vector instance so each component is multiplied by the scalar value provided.
        /// </summary>
        /// <param name="scale">Component-wise multiplier to apply.</param>
        /// <returns>Existing vector for chained operations.</returns>
        public Vector Scale(double scale)
        {
            v.x *= scale;
            v.y *= scale;
            return v;
        }

        /// <summary>
        /// Modify this vector to override components.
        /// </summary>
        /// <returns>Existing vector for chained operations.</returns>
        public Vector Set(double newX, double newY)
        {
            v.x = newX;
            v.y = newY;
            return v;
        }
    }

    extension(Vector v)
    {
        /// <summary>
        /// New vector instance normalized (modified so it has a unit length of 1).
        /// </summary>
        public Vector Normalized
        {
            get
            {
                return v.Normalize();
            }
        }
    }

    extension(Vector)
    {
        /// <summary>
        /// Shorthand for new Vector(0, 0)
        /// </summary>
        public static Vector Zero => new(0, 0);

        /// <summary>
        /// Shorthand for new Vector(1, 1)
        /// </summary>
        public static Vector One => new(1, 1);

        /// <summary>
        /// Shorthand for new Vector(1, 0)
        /// </summary>
        public static Vector Right => new(1, 0);

        /// <summary>
        /// Shorthand for new Vector(-1, 0)
        /// </summary>
        public static Vector Left => new(-1, 0);

        /// <summary>
        /// Shorthand for new Vector(0, 1)
        /// </summary>
        public static Vector Up => new(0, 1);

        /// <summary>
        /// Shorthand for new Vector(0, -1)
        /// </summary>
        public static Vector Down => new(0, -1);

        /// <summary>
        /// Shorthand for new Vector(double.PositiveInfinity, double.PositiveInfinity)
        /// </summary>
        public static Vector PositiveInfinity => new(double.PositiveInfinity, double.PositiveInfinity);

        /// <summary>
        /// Shorthand for new Vector(double.NegativeInfinity, double.NegativeInfinity)
        /// </summary>
        public static Vector NegativeInfinity => new(double.NegativeInfinity, double.NegativeInfinity);

        public static Vector FromAngle(double angle, double magnitude = 1)
        {
            return new Vector(Math.Cos(angle) * magnitude, Math.Sin(angle) * magnitude);
        }

        /// <summary>
        /// Absolute angle (between 0 and 2π radians) of a vector.
        /// </summary>
        public static double Angle(in Vector v)
        {
            double angle = Math.Atan2(v.y, v.x);
            return angle < 0 ? angle + Math.Tau : angle;
        }

        /// <summary>
        /// Smallest absolute angle between two vectors. Always between 0 and π. Angle(a, b) = Angle(b, a).
        /// </summary>
        public static double Angle(in Vector from, in Vector to)
        {
            return Math.Abs(SignedAngle(from, to));
        }

        /// <summary>
        /// Smallest signed angle between two vectors. Always between -π and π. Angle(a, b) = -Angle(b, a). 
        /// A negative angle indicates the <paramref name="from"/> vector needs to turn clockwise to reach <paramref name="to"/>.
        /// A positive angle indicates the <paramref name="from"/> vector needs to turn counter-clockwise to reach <paramref name="to"/>
        /// </summary>
        public static double SignedAngle(in Vector from, in Vector to)
        {
            double angleFrom = Vector.Angle(from);
            double angleTo = Vector.Angle(to);
            return ((angleTo - angleFrom) + pi3) % Math.Tau - Math.PI;

            // Unsure why the code below returns the wrong value, the code above does not match in execution.
            //return Math.Acos(Vector.Dot(from, to) / Math.Sqrt(from.SqrMagnitude * to.SqrMagnitude));
        }

        /// <summary>
        /// New vector instance that has a magnitude not exceeding <paramref name="magnitude"/>. If the original vector's
        /// magnitude does not exceed <paramref name="magnitude"/>, it is simply cloned.
        /// </summary>
        public static Vector ClampMagnitude(Vector v, double magnitude)
        {
            double vMagnitude = v.Magnitude;
            if (vMagnitude <= magnitude)
            {
                return v;
            }
            return v * (magnitude / vMagnitude);
        }

        /// <summary>
        /// Calculate distance between <paramref name="from"/> and <paramref name="to"/>.
        /// </summary>
        public static double Distance(in Vector from, in Vector to)
        {
            return (from - to).Magnitude;
        }

        /// <summary>
        /// Dot product between <paramref name="left"/> and <paramref name="right"/>. <paramref name="left"/> is the
        /// left-hand side operator of a mathematical dot product, and <paramref name="right"/> is the right-hand side.
        /// 
        /// If <paramref name="left"/> and <paramref name="right"/> are perpendicular, returns 0.
        /// If <paramref name="left"/> and <paramref name="right"/> point in the same direction, returns a positive value.
        /// If <paramref name="left"/> and <paramref name="right"/> point in opposite directions, returns a negative value.
        /// 
        /// Equivalent to (left.x * left.y + right.x * right.y)
        /// </summary>
        public static double Dot(in Vector left, in Vector right)
        {
            return left.x * right.x + left.y * right.y;
        }

        /// <summary>
        /// Interpolates between <paramref name="from"/> and <paramref name="to"/> vectors by a factor of <paramref name="t"/>.
        /// 
        /// <paramref name="t"/> is clamped between 0 and 1. Use <see cref="LerpUnclamped(in Vector, in Vector, double)"/> for usage
        /// with an unclamped <paramref name="t"/> parameter.
        /// 
        /// Equivalent to (from + (to - from) * Clamp(t, 0, 1)).
        /// 
        /// Returns a new vector.
        /// </summary>
        public static Vector Lerp(in Vector from, in Vector to, double t)
        {
            return from + (to - from) * Math.Clamp(t, 0, 1);
        }

        /// <summary>
        /// Interpolates between <paramref name="from"/> and <paramref name="to"/> vectors by a factor of <paramref name="t"/>.
        /// 
        /// Equivalent to (from + (to - from) * t).
        /// 
        /// Returns a new vector.
        /// </summary>
        public static Vector LerpUnclamped(in Vector from, in Vector to, double t)
        {
            return from + (to - from) * t;
        }

        /// <summary>
        /// New vector instance made of the maximum of the original two componentwise.
        /// </summary>
        public static Vector Max(in Vector left, in Vector right)
        {
            return new Vector(Math.Max(left.x, right.x), Math.Max(left.y, right.y));
        }

        /// <summary>
        /// New vector instance made of the minimum of the original two componentwise.
        /// </summary>
        public static Vector Min(in Vector left, in Vector right)
        {
            return new Vector(Math.Min(left.x, right.x), Math.Min(left.y, right.y));
        }

        /// <summary>
        /// New vector instance advanced by <paramref name="maxDistanceDelta"/> units at most in the <paramref name="to"/> direction.
        /// </summary>
        public static Vector MoveTowards(in Vector from, in Vector to, double maxDistanceDelta)
        {
            return LerpUnclamped(from, to, Math.Clamp(maxDistanceDelta / (to - from).Magnitude, 0, 1));
        }

        /// <summary>
        /// New vector instance representing the vector reflection of <paramref name="v"/> on normal vector <paramref name="normal"/>
        /// 
        /// Equivalent to (v - (2 * Dot(v, normal) * normal))
        /// </summary>
        public static Vector Reflect(in Vector v, in Vector normal)
        {
            return v - (2 * Vector.Dot(v, normal) * normal);
        }

        /// <summary>
        /// Multiply two vectors componentwise.
        /// </summary>
        public static Vector Scale(in Vector left, in Vector right)
        {
            return new(left.x * right.x, left.y * right.y);
        }

        /// <summary>
        /// New vector instance of <paramref name="original"/>'s projection onto <paramref name="parallel"/>.
        /// </summary>
        public static Vector Project(in Vector original, in Vector parallel)
        {
            return (Vector.Dot(original, parallel) / Vector.Dot(parallel, parallel)) * parallel;
        }

        /// <summary>
        /// New vector instance of <paramref name="original"/>'s rejection onto <paramref name="parallel"/>.
        /// 
        /// Equivalent to (<paramref name="original"/> - Project(<paramref name="original"/>, <paramref name="perpendicular"/>).
        /// </summary>
        public static Vector Reject(in Vector original, in Vector perpendicular)
        {
            return original - Vector.Project(original, perpendicular);
        }


        /// <summary>
        /// New vector instance of a vector in local rotation space from a vector in global rotation space.
        /// </summary>
        public static Vector GlobalToLocal(Vector globalVector, Vector localDirection)
        {
            return Vector.GlobalToLocal(globalVector, Vector.Angle(localDirection));
        }

        /// <summary>
        /// New vector instance of a vector in local rotation space from a vector in global rotation space.
        /// </summary>
        public static Vector GlobalToLocal(Vector globalVector, double localDirection)
        {
            double cos = Math.Cos(localDirection);
            double sin = Math.Sin(localDirection);
            return new(globalVector.x * cos + globalVector.y * sin, -globalVector.x * sin + globalVector.y * cos);
        }

        /// <summary>
        /// New vector instance of a vector in global rotation space from a vector in local rotation space.
        /// </summary>
        public static Vector LocalToGlobal(Vector localVector, Vector localDirection)
        {
            return Vector.Rotate(localVector, Vector.Angle(localDirection));
        }

        /// <summary>
        /// New vector instance of a vector in local rotation space from a vector in global rotation space.
        /// </summary>
        public static Vector LocalToGlobal(Vector localVector, double localDirection)
        {
            return Vector.Rotate(localVector, localDirection);
        }

        /// <summary>
        /// New vector instance of a vector rotated by <paramref name="angle"/> (in radians).
        /// </summary>
        public static Vector Rotate(Vector original, double angle)
        {
            double cos = Math.Cos(angle);
            double sin = Math.Sin(angle);
            return new(original.x * cos - original.y * sin, original.x * sin + original.y * cos);
        }

        /// <summary>
        /// String representation of a vector.
        /// </summary>
        public static string Format(in Vector v)
        {
            return $"({v.x}, {v.y})";
        }

        /// <summary>
        /// Returns true if vectors have a difference of at most 1e-5 for each component. 
        /// </summary>
        public static bool operator ==(in Vector left, in Vector right)
        {
            return Math.Abs(left.x - right.x) < vectorEqualEpsilon && Math.Abs(left.y - right.y) < vectorEqualEpsilon;
        }

        /// <summary>
        /// Returns false if vectors have a difference of at most 1e-5 for each component. 
        /// </summary>
        public static bool operator !=(in Vector left, in Vector right) => !(left == right);

        /// <summary>
        /// New vector instance of the original vector negated componentwise.
        /// </summary>
        public static Vector operator -(in Vector v) => new(-v.x, -v.y);

        /// <summary>
        /// New vector instance of the original vectors subtracted componentwise.
        /// </summary>
        public static Vector operator -(in Vector left, in Vector right) => new(left.x - right.x, left.y - right.y);

        /// <summary>
        /// New vector instance of the original vectors added componentwise.
        /// </summary>
        public static Vector operator +(in Vector left, in Vector right) => new(left.x + right.x, left.y + right.y);

        /// <summary>
        /// New vector instance of the original vector multiplied by the scalar.
        /// </summary>
        public static Vector operator *(in Vector v, double scalar) => new(v.x * scalar, v.y * scalar);

        /// <summary>
        /// New vector instance of the original vector multiplied by the scalar.
        /// </summary>
        public static Vector operator *(double scalar, in Vector v) => new(v.x * scalar, v.y * scalar);

        /// <summary>
        /// New vector instance of the original vector divided by the scalar. Division by zero returns a double.NaN.
        /// </summary>
        public static Vector operator /(in Vector v, double scalar) => new(v.x / scalar, v.y / scalar);
    }
}
