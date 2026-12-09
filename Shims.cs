global using Random = System.Random;
global using Object = UnityEngine.Object;
global using Logger = BepInEx.Logging.Logger;
global using AoenMusicPlayer.Shim;

namespace AoenMusicPlayer.Shim;

// .NET Framework 的 string.Split 没有 (char, StringSplitOptions) 重载
internal static class StringCompat
{
    public static string[] Split(this string s, char separator, System.StringSplitOptions options)
    {
        return s.Split(new[] { separator }, options);
    }
}
internal static class ImageCompat
{
    private static System.Reflection.MethodInfo load;

    // Unity 6 的 LoadImage 有 ReadOnlySpan 重载，net472 编译时解析不到；
    // 运行时用反射直接调用 byte[] 重载。
    public static bool Load(UnityEngine.Texture2D tex, byte[] data)
    {
        if (load == null)
        {
            foreach (System.Reflection.MethodInfo m in typeof(UnityEngine.ImageConversion).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static))
            {
                System.Reflection.ParameterInfo[] ps = m.GetParameters();
                if (m.Name == "LoadImage" && ps.Length == 3 &&
                    ps[0].ParameterType == typeof(UnityEngine.Texture2D) &&
                    ps[1].ParameterType == typeof(byte[]))
                {
                    load = m;
                    break;
                }
            }
        }
        return load != null && (bool)load.Invoke(null, new object[] { tex, data, false });
    }
}
