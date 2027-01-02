using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Resources;
using System.Threading;
using System.Windows;

namespace MouseJoypad.Helpers
{
    /// <summary>
    /// 仿制UWP的 x:Uid (AI编写)
    /// </summary>
    public static class UwpX
    {
        // ---------- 默认资源管理器 ----------
        private static ResourceManager? _defaultResourceManager;

        public static ResourceManager? DefaultResourceManager
        {
            get => _defaultResourceManager;
            set => _defaultResourceManager = value;
        }

        // ---------- 多 resx：文件名 → ResourceManager ----------
        private static readonly ConcurrentDictionary<string, ResourceManager> _namedManagers
            = new ConcurrentDictionary<string, ResourceManager>(StringComparer.OrdinalIgnoreCase);

        public static void Register(string fileName, ResourceManager? rm)
        {
            if (string.IsNullOrEmpty(fileName) || rm is null) return;
            _namedManagers[fileName] = rm;
        }

        public static void Register(string fileName, string baseName, Assembly? assembly = null)
        {
            assembly ??= Assembly.GetEntryAssembly();
            if (assembly is null) return;
            Register(fileName, new ResourceManager(baseName, assembly));
        }

        public static void Init(Assembly? assembly = null)
        {
            assembly ??= Assembly.GetEntryAssembly();
            if (assembly is null) return;

            var root = assembly.GetName().Name ?? string.Empty;
            ResourceManager? propsDefault = null;
            ResourceManager? firstAny = null;

            foreach (var resourceName in assembly.GetManifestResourceNames())
            {
                if (!resourceName.EndsWith(".resources", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (resourceName.EndsWith(".g.resources", StringComparison.OrdinalIgnoreCase))
                    continue;

                var baseName = resourceName.Substring(0, resourceName.Length - ".resources".Length);
                var lastDot = baseName.LastIndexOf('.');
                var shortName = lastDot >= 0 ? baseName.Substring(lastDot + 1) : baseName;

                try
                {
                    var rm = new ResourceManager(baseName, assembly);
                    _ = rm.GetString("__probe__");

                    Register(shortName, rm);
                    firstAny ??= rm;

                    if (shortName.Equals("Resources", StringComparison.OrdinalIgnoreCase)
                        && baseName.StartsWith(root + ".Properties.", StringComparison.OrdinalIgnoreCase))
                    {
                        propsDefault ??= rm;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"[Localization] Skip '{baseName}': {ex.Message}");
                }
            }

            _defaultResourceManager ??= propsDefault ?? firstAny;
        }

        // ---------- 附加属性 ----------
        public static readonly DependencyProperty UidProperty =
            DependencyProperty.RegisterAttached(
                "Uid", typeof(string), typeof(Localization),
                new PropertyMetadata(null, OnUidChanged));

        public static string? GetUid(DependencyObject obj) => (string?)obj.GetValue(UidProperty);
        public static void SetUid(DependencyObject obj, string? value) => obj.SetValue(UidProperty, value);

        private static readonly ConcurrentDictionary<Type, DependencyProperty[]> _dpCache
            = new ConcurrentDictionary<Type, DependencyProperty[]>();

        private static void OnUidChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is not string uid || string.IsNullOrEmpty(uid)) return;

            if (d is FrameworkElement fe)
            {
                fe.Loaded -= OnFrameworkElementLoaded;
                if (fe.IsLoaded) ApplyResources(fe, uid);
                else fe.Loaded += OnFrameworkElementLoaded;
            }
            else
            {
                ApplyResources(d, uid);
            }
        }

        private static void OnFrameworkElementLoaded(object sender, RoutedEventArgs e)
        {
            var fe = (FrameworkElement)sender;
            fe.Loaded -= OnFrameworkElementLoaded;
            var uid = GetUid(fe);
            if (!string.IsNullOrEmpty(uid)) ApplyResources(fe, uid);
        }

        private static void ApplyResources(DependencyObject element, string rawUid)
        {
            if (!TryResolveUid(rawUid, out var rm, out var uid) || rm is null) return;

            var culture = Thread.CurrentThread.CurrentUICulture;
            foreach (var dp in GetDependencyProperties(element.GetType()))
            {
                if (dp.ReadOnly) continue;

                var value = rm.GetString($"{uid}.{dp.Name}", culture);
                if (value is null) continue;

                try
                {
                    var target = dp.PropertyType;
                    object? converted =
                        (target == typeof(string) || target == typeof(object))
                            ? value
                            : (TypeDescriptor.GetConverter(target).CanConvertFrom(typeof(string))
                                ? TypeDescriptor.GetConverter(target).ConvertFromInvariantString(value)
                                : null);

                    if (converted is not null) element.SetValue(dp, converted);
                }
                catch { /* 单属性失败不影响其余 */ }
            }
        }

        /// <summary>
        /// 解析 rawUid：
        ///   "/filename/Uid"        → 查 filename 对应 resx
        ///   "/folder/filename/Uid" → 按最后一个 / 分割
        ///   "/Uid"                 → 默认 resx
        ///   "Uid"                  → 默认 resx（向后兼容）
        /// </summary>
        private static bool TryResolveUid(string rawUid, out ResourceManager? rm, out string uid)
        {
            rm = null;
            uid = string.Empty;
            if (string.IsNullOrEmpty(rawUid)) return false;

            if (!rawUid.StartsWith('/'))
            {
                rm = _defaultResourceManager;
                uid = rawUid;
                return rm is not null;
            }

            var lastSlash = rawUid.LastIndexOf('/');
            if (lastSlash == 0)
            {
                rm = _defaultResourceManager;
                uid = rawUid.Substring(1);
            }
            else
            {
                var fileName = rawUid.Substring(1, lastSlash - 1);
                uid = rawUid.Substring(lastSlash + 1);

                if (!_namedManagers.TryGetValue(fileName, out var found))
                {
                    Debug.WriteLine($"[Localization] Unknown resx '{fileName}' in Uid '{rawUid}'.");
                    return false;
                }
                rm = found;
            }

            return rm is not null && !string.IsNullOrEmpty(uid);
        }

        private static DependencyProperty[] GetDependencyProperties(Type type)
        {
            return _dpCache.GetOrAdd(type, t =>
            {
                var list = new List<DependencyProperty>();
                var seen = new HashSet<DependencyProperty>();
                var cur = t;
                while (cur is not null && cur != typeof(object))
                {
                    foreach (var f in cur.GetFields(
                        BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                    {
                        if (f.FieldType == typeof(DependencyProperty)
                            && f.GetValue(null) is DependencyProperty dp
                            && seen.Add(dp))
                        {
                            list.Add(dp);
                        }
                    }
                    cur = cur.BaseType;
                }
                return list.ToArray();
            });
        }
    }
}