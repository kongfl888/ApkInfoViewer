/*
 *      Copyright (C) 2026-2027 ApkInfoViewer Team
 *      Copyright (C) 2026-2027 kongfl888
 *
 *  This program is distributed in the hope that it will be useful,
 *  but WITHOUT ANY WARRANTY; without even the implied warranty of
 *  MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 *  GNU General Public License for more details.
 *
 */
﻿using System.Windows.Forms;

namespace ApkInfoViewer
{
    internal partial class DoubleBufferedListView : ListView
    {
        private bool _styleApplied;

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (!DesignMode && !_styleApplied)
            {
                DoubleBuffered = true;
                SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.EnableNotifyMessage,
                    true);
                UpdateStyles();
                _styleApplied = true;
            }
        }

        protected override void OnNotifyMessage(Message m)
        {
            if (m.Msg != 0x14)
                base.OnNotifyMessage(m);
        }
    }
}
