using HutongGames.PlayMaker.Actions;
using Modding;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using Vasi;

namespace GatlingAspid
{
    public class GatlingAspid : Mod, IGlobalSettings<GlobalSettings>, IMenuMod, ITogglableMod
    {
        public static Dictionary<string, AudioClip> AudioClips = new();
        public static Dictionary<string, GameObject> GameObjects = new();

        private static readonly string[] ToggleValues = { "Off", "On" };
        private static readonly string[] AspidHPValues = RangeValues(0, 100);
        private static readonly string[] ShotsPerBarrageValues = RangeValues(1, 200);
        private static readonly string[] FireRateValues = RangeValues(1, 100);

        private GlobalSettings _globalSettings = new();
        private bool _hooksRegistered;

        public GlobalSettings GlobalSettings => _globalSettings;
        public bool ToggleButtonInsideMenu => false;

        internal static GatlingAspid Instance;

        public override string GetVersion() => "1.1.0.0";

        public GatlingAspid() : base("Gatling Aspid") { }

        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
        {
            return new List<IMenuMod.MenuEntry>
            {
                BoolEntry(
                    "Mod Enabled",
                    "Turns the Gatling Aspid behavior on or off.",
                    value => _globalSettings.Enabled = value,
                    () => _globalSettings.Enabled),
                IntEntry(
                    "Aspid HP",
                    AspidHPValues,
                    0,
                    "0 keeps vanilla HP. 1-100 overrides primal aspid HP.",
                    value => _globalSettings.AspidHP = value,
                    () => _globalSettings.AspidHP),
                BoolEntry(
                    "Crystal Shots",
                    "Uses crystal projectiles instead of normal venom. Restart/reload may be needed after changing.",
                    value => _globalSettings.Crystals = value,
                    () => _globalSettings.Crystals),
                BoolEntry(
                    "Grenades",
                    "Throws a grenade after each barrage. Restart/reload may be needed after changing.",
                    value => _globalSettings.Grenades = value,
                    () => _globalSettings.Grenades),
                IntEntry(
                    "Shots Per Barrage",
                    ShotsPerBarrageValues,
                    1,
                    "How many shots are fired in a barrage.",
                    value => _globalSettings.ShotsPerBarrage = value,
                    () => _globalSettings.ShotsPerBarrage),
                IntEntry(
                    "Fire Rate",
                    FireRateValues,
                    1,
                    "Shots fired per second.",
                    value => _globalSettings.FireRate = value,
                    () => _globalSettings.FireRate),
            };
        }

        public override List<(string, string)> GetPreloadNames()
        {
            List<(string, string)> preloads = new();

            if (!_globalSettings.Enabled)
            {
                return preloads;
            }

            if (_globalSettings.Crystals)
            {
                preloads.Add(("Mines_07", "Crystal Flyer"));
            }

            if (_globalSettings.Grenades)
            {
                preloads.Add(("Fungus3_02", "Jellyfish"));
            }

            return preloads;
        }

        public override void Initialize(Dictionary<string, Dictionary<string, GameObject>> preloadedObjects)
        {
            if (_globalSettings.Crystals)
            {
                var flyer = preloadedObjects["Mines_07"]["Crystal Flyer"].LocateMyFSM("Crystal Flyer");
                var crystal = flyer.GetAction<SpawnObjectFromGlobalPool>("Fire").gameObject.Value;
                GameObjects["Crystal"] = crystal;
            }

            if (_globalSettings.Grenades)
            {
                var jellyDeath = preloadedObjects["Fungus3_02"]["Jellyfish"].GetComponent<EnemyDeathEffects>();
                var corpse = ReflectionHelper.GetField<EnemyDeathEffects, GameObject>(jellyDeath, "corpsePrefab");
                PlayMakerFSM corpseFSM = corpse.LocateMyFSM("corpse");
                GameObject jelly = corpseFSM.GetAction<CreateObject>("Explode", 3).gameObject.Value;
                GameObjects["Jelly"] = jelly;
            }

            Instance = this;

            LoadAssets();

            if (!_hooksRegistered)
            {
                ModHooks.LanguageGetHook += OnLanguageGet;
                On.PlayMakerFSM.Start += OnPFSMStart;
                _hooksRegistered = true;
            }
        }

        public void OnLoadGlobal(GlobalSettings globalSettings)
        {
            _globalSettings = globalSettings ?? new GlobalSettings();
            NormalizeSettings();
        }

        public GlobalSettings OnSaveGlobal()
        {
            NormalizeSettings();
            return _globalSettings;
        }

        public void Unload()
        {
            if (_hooksRegistered)
            {
                ModHooks.LanguageGetHook -= OnLanguageGet;
                On.PlayMakerFSM.Start -= OnPFSMStart;
                _hooksRegistered = false;
            }

            AudioClips.Clear();
            GameObjects.Clear();
            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void LoadAssets()
        {
            Assembly assembly = Assembly.GetExecutingAssembly();
            foreach (string resourceName in assembly.GetManifestResourceNames())
            {
                if (!resourceName.Contains("gatlingaspid")) continue;

                using (Stream stream = assembly.GetManifestResourceStream(resourceName))
                {
                    if (stream == null) continue;

                    var bundle = AssetBundle.LoadFromStream(stream);
                    AudioClips["Firing"] = bundle.LoadAsset<AudioClip>("Firing");
                    AudioClips["Grenade"] = bundle.LoadAsset<AudioClip>("Grenade");
                    GameObjects["Anim"] = bundle.LoadAsset<GameObject>("GatlingAnim");
                    GameObjects["Cln"] = bundle.LoadAsset<GameObject>("GatlingCln");
                }
            }
        }

        private string OnLanguageGet(string key, string sheetTitle, string orig)
        {
            if (!_globalSettings.Enabled)
            {
                return orig;
            }

            switch (key)
            {
                case "NAME_SUPER_SPITTER":
                    return "Gatling Aspid";
                case "DESC_SUPER_SPITTER":
                    return "Ancient, well-armed form of the Aspid. Once thought extinct, they have reappeared at the edges of the world.";
                case "NOTE_SUPER_SPITTER":
                    return "holy shit what is that";
                default:
                    return orig;
            }
        }

        private void OnPFSMStart(On.PlayMakerFSM.orig_Start orig, PlayMakerFSM self)
        {
            if (_globalSettings.Enabled &&
                self.FsmName == "spitter" &&
                self.gameObject.name.Contains("Super Spitter") &&
                self.gameObject.GetComponent<Aspid>() == null)
            {
                self.gameObject.AddComponent<Aspid>();
            }

            orig(self);
        }

        private static IMenuMod.MenuEntry BoolEntry(string name, string description, Action<bool> saver, Func<bool> loader)
        {
            return new IMenuMod.MenuEntry(
                name,
                ToggleValues,
                description,
                index => saver(index == 1),
                () => loader() ? 1 : 0);
        }

        private static IMenuMod.MenuEntry IntEntry(
            string name,
            string[] values,
            int min,
            string description,
            Action<int> saver,
            Func<int> loader)
        {
            return new IMenuMod.MenuEntry(
                name,
                values,
                description,
                index => saver(Clamp(index + min, min, min + values.Length - 1)),
                () => Clamp(loader(), min, min + values.Length - 1) - min);
        }

        private static string[] RangeValues(int min, int max)
        {
            return Enumerable.Range(min, max - min + 1)
                .Select(value => value.ToString())
                .ToArray();
        }

        private void NormalizeSettings()
        {
            _globalSettings.AspidHP = _globalSettings.AspidHP;
            _globalSettings.ShotsPerBarrage = _globalSettings.ShotsPerBarrage;
            _globalSettings.FireRate = _globalSettings.FireRate;
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
