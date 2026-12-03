using System;
namespace UnityEngine {
    // Only for offline testing the rules. NOT included in Unity's Assets folder.
    public struct Vector2Int : IEquatable<Vector2Int> {
        public int x,y;
        public Vector2Int(int X,int Y){x=X;y=Y;}
        public static Vector2Int right => new Vector2Int(1,0);
        public static Vector2Int left => new Vector2Int(-1,0);
        public static Vector2Int up => new Vector2Int(0,1);
        public static Vector2Int down => new Vector2Int(0,-1);
        public static Vector2Int operator +(Vector2Int a,Vector2Int b) => new Vector2Int(a.x+b.x,a.y+b.y);
        public static bool operator ==(Vector2Int a,Vector2Int b) => a.Equals(b);
        public static bool operator !=(Vector2Int a,Vector2Int b) => !a.Equals(b);
        public bool Equals(Vector2Int other) => x==other.x&&y==other.y;
        public override bool Equals(object obj) => obj is Vector2Int v&&Equals(v);
        public override int GetHashCode() => HashCode.Combine(x,y);
    }
    public static class Mathf {
        public static int Abs(int x) => Math.Abs(x);
        public static int Max(int a,int b) => Math.Max(a,b);
        public static int Min(int a,int b) => Math.Min(a,b);
        public static int RoundToInt(float a) => (int)MathF.Round(a,MidpointRounding.ToEven);
        public static int CeilToInt(float a) => (int)MathF.Ceiling(a);
        public static int FloorToInt(float a) => (int)MathF.Floor(a);
    }
}
