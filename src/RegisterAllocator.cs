/*
 * MIT License
 * 
 * Copyright (c) 2025 Runic Compiler Toolkit Contributors
 * 
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 * 
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 * 
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 */

using System;
using System.Collections.Generic;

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
