using System;
using System.Xml.Linq;

namespace Runic.Algorithms
{
    public abstract class RegisterAllocator
    {
        public virtual uint NextRandomValue() { return 0; }
        public virtual bool NextRandomBool() { return NextRandomValue() < uint.MaxValue / 2; }

        HashSet<uint> _registers = new HashSet<uint>();
        List<uint> _registersList = new List<uint>();
        Dictionary<uint, HashSet<uint>> _interferences = new Dictionary<uint, HashSet<uint>>();
        public void AddInterference(uint a, uint b)
        {
            lock (this)
            {
                HashSet<uint> interferences = new HashSet<uint>();
                if (!_interferences.TryGetValue(a, out interferences))
                {
                    interferences = new HashSet<uint>();
                    _interferences.Add(a, interferences);
                }
                interferences.Add(b);
                if (!_interferences.TryGetValue(b, out interferences))
                {
                    interferences = new HashSet<uint>();
                    _interferences.Add(b, interferences);
                }
                interferences.Add(a);
                if (!_registers.Contains(a))
                {
                    _registers.Add(a);
                    _registersList.Add(a);
                }
                if (!_registers.Contains(b))
                {
                    _registers.Add(b);
                    _registersList.Add(b);
                }
            }
        }
        public void AddRegister(uint a)
        {
            lock (this)
            {
                if (!_registers.Contains(a))
                {
                    _registers.Add(a);
                    _registersList.Add(a);
                }
            }
        }
        uint PickColor(HashSet<uint> busyColors, HashSet<uint> usedColors, ref uint nextColor)
        {
            foreach (uint usedColor in usedColors)
            {
                if (!busyColors.Contains(usedColor))
                {
                    if (NextRandomBool())
                    {
                        return usedColor;
                    }
                }
            }
            uint color = nextColor;
            nextColor++;
            usedColors.Add(color);
            return color;
        }
        void ColorNode(uint node, Dictionary<uint, uint> colors, HashSet<uint> usedColors, ref uint nextColor)
        {
            HashSet<uint> busyColors = new HashSet<uint>();
            HashSet<uint> neighbors = _interferences[node];
            foreach (uint neighbor in neighbors)
            {
                uint neighborColor;
                if (colors.TryGetValue(neighbor, out neighborColor))
                {
                    busyColors.Add(neighborColor);
                }
            }
            uint color = PickColor(busyColors, usedColors, ref nextColor);
            colors.Add(node, color);
        }
        public Dictionary<uint, uint> AllocateRegisters()
        {
            lock (this)
            {
                uint startingNode = (uint)(NextRandomValue() % (uint)_registersList.Count);
                uint color = 0;
                Dictionary<uint, uint> colors = new Dictionary<uint, uint>();
                HashSet<uint> usedColors = new HashSet<uint>();
                for (uint n = 0; n < (uint)_registersList.Count; n++)
                {
                    uint index = (n + startingNode) % (uint)_registersList.Count;
                    ColorNode(_registersList[(int)index], colors, usedColors, ref color);
                }
                return colors;
            }
        }
    }
}
