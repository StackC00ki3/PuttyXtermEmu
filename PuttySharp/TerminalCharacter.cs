// Copyright (c) 2010 Michael B. Edwin Rickert
//
// See the file LICENSE.txt for copying permission.

using System.Diagnostics;

namespace Putty
{
    /// <summary>NetHack window IDs (NHW_*)</summary>
    public enum NethackWindow
    {
        None       = 0,
        Message    = 1,
        Status     = 2,
        Map        = 3,
        Menu       = 4,
        Text       = 5,
        PermInvent = 6,
    }

    /// <summary>NetHack mapglyph flags (MG_*)</summary>
    [System.Flags]
    public enum GlyphFlags : uint
    {
        None    = 0x00,
        Corpse  = 0x01,
        Invis   = 0x02,
        Detect  = 0x04,
        Pet     = 0x08,
        Ridden  = 0x10,
        Statue  = 0x20,
        ObjPile = 0x40,
        BwLava  = 0x80,
    }

    [DebuggerDisplay("{Character} {Attributes}")]
    public struct TerminalCharacter
    {
        public TerminalCharacter(uint charValue, uint attrValue, int ccNextValue = 0)
        {
            chr         = charValue;
            attr        = attrValue;
            cc_next     = ccNextValue;
            nhw_window  = 0;
            glyph_id    = -1;
            glyph_flags = 0u;
        }
        private uint _chr;
        private uint chr
        {
            set { _chr = value; }
            get { return _chr; }
        }

        private uint _attr;
        private uint attr
        {
            set { _attr = value; }
            get { return _attr; }
        }

        private int _cc_next;
        private int cc_next
        {
            set { _cc_next = value; }
            get { return _cc_next; }
        }

        // ---- NetHack fields (must match termchar layout in terminal.h) ----
        private int _nhw_window;
        private int nhw_window
        {
            set { _nhw_window = value; }
            get { return _nhw_window; }
        }

        private int _glyph_id;
        private int glyph_id
        {
            set { _glyph_id = value; }
            get { return _glyph_id; }
        }

        private uint _glyph_flags;
        private uint glyph_flags
        {
            set { _glyph_flags = value; }
            get { return _glyph_flags; }
        }

        // ---- Standard terminal properties ----
        public char Character { get { return (char)chr; } }
        public uint Attributes =>
            (attr | (uint)cc_next);

        public bool Blink { get { return (0x200000u & Attributes) != 0; } }
        public bool Wide { get { return (0x400000u & Attributes) != 0; } }
        public bool Narrow { get { return (0x800000u & Attributes) != 0; } }
        public bool Bold { get { return (0x040000u & Attributes) != 0; } }
        public bool Underline { get { return (0x080000u & Attributes) != 0; } }
        public bool Reverse { get { return (0x100000u & Attributes) != 0; } }
        public int ForegroundPaletteIndex { get { var fg = (0x0001FFu & Attributes) >> 0; if (fg < 16 && Bold) fg |= 8; if (fg > 255 && Bold) fg |= 1; return (int)fg; } }
        public int BackgroundPaletteIndex { get { var bg = (0x03FE00u & Attributes) >> 9; if (bg < 16 && Blink) bg |= 8; if (bg > 255 && Blink) bg |= 1; return (int)bg; } }

        // ---- NetHack window / glyph properties ----

        /// <summary>
        /// The NetHack window this character was written to.
        /// Returns <see cref="NethackWindow.None"/> when outside any NetHack window context.
        /// </summary>
        public NethackWindow NethackWindow => (NethackWindow)nhw_window;

        /// <summary>
        /// True when this character was written inside a NetHack glyph (tile) span.
        /// </summary>
        public bool HasGlyph => glyph_id >= 0;

        /// <summary>
        /// The NetHack tile/glyph number for this character, or -1 if not in a glyph span.
        /// </summary>
        public int GlyphId => glyph_id;

        /// <summary>
        /// The NetHack mapglyph flags (MG_*) associated with this glyph, or 0 if not in a glyph span.
        /// </summary>
        public GlyphFlags GlyphFlags => (GlyphFlags)glyph_flags;
    }
}
