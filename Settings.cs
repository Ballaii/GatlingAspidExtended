using System;

namespace GatlingAspid
{
    [Serializable]
    public class GlobalSettings
    {
        private bool _enabled = true;
        public bool Enabled
        {
            get => _enabled;
            set => _enabled = value;
        }

        private int _aspidHP = 0;
        public int AspidHP
        {
            get => _aspidHP;
            set => _aspidHP = Clamp(value, 0, 100);
        }

        private bool _crystals = true;
        public bool Crystals
        {
            get => _crystals;
            set => _crystals = value;
        }

        private bool _grenades;
        public bool Grenades
        {
            get => _grenades;
            set => _grenades = value;
        }
        
        private int _shotsPerBarrage = 80;
        public int ShotsPerBarrage
        {
            get => _shotsPerBarrage;
            set => _shotsPerBarrage = Clamp(value, 1, 200);
        }

        private int _fireRate = 40;
        public int FireRate
        {
            get => _fireRate;
            set => _fireRate = Clamp(value, 1, 100);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }
}
